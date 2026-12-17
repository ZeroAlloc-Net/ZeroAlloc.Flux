using System.Collections.Immutable;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ZeroAlloc.Flux.Generator;

/// <summary>
/// Builds a <see cref="FeatureInfo"/> for each <c>[Feature]</c>-decorated type, with the
/// ZFLUX004 to ZFLUX007 and ZFLUX009 diagnostics that concern it alone.
/// </summary>
internal static class FeatureDiscovery
{
    /// <summary>Metadata name used by <c>ForAttributeWithMetadataName</c>.</summary>
    public const string FeatureAttributeFullName = "ZeroAlloc.Flux.FeatureAttribute";

    /// <summary>
    /// Transform for the <c>ForAttributeWithMetadataName</c> pipeline branch. Returns
    /// <see langword="null"/> if the target symbol isn't an <see cref="INamedTypeSymbol"/>.
    /// </summary>
    /// <remarks>
    /// The symbols are read here and projected into value data, so the model compares equal
    /// across compilations. The InitialState check resolves <see cref="System.IServiceProvider"/>
    /// through the semantic model's compilation, so the pipeline needs no
    /// <c>CompilationProvider</c>.
    /// </remarks>
    public static FeatureInfo? Transform(GeneratorAttributeSyntaxContext ctx, CancellationToken ct)
    {
        if (ctx.TargetSymbol is not INamedTypeSymbol type) return null;
        ct.ThrowIfCancellationRequested();

        string? initialState = null;
        Location? initialStateLocation = null;
        foreach (var attr in ctx.Attributes)
        {
            foreach (var kvp in attr.NamedArguments)
            {
                if (string.Equals(kvp.Key, "InitialState", System.StringComparison.Ordinal)
                    && kvp.Value.Value is string s
                    && !string.IsNullOrEmpty(s))
                {
                    initialState = s;
                    initialStateLocation = NamedArgumentLocation(attr, "InitialState");
                    break;
                }
            }
            if (initialState is not null) break;
        }

        var fqn = type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
        var isStruct = type.TypeKind == TypeKind.Struct;
        var isPartial = IsDeclaredPartial(type);

        var diagnostics = ImmutableArray.CreateBuilder<DiagnosticInfo>();
        if (!isPartial)
        {
            // ZFLUX005 — at the feature type.
            diagnostics.Add(DiagnosticInfo.Create(
                Diagnostics.ZFLUX005_FeatureNotPartial,
                SourceLocations.Of(type),
                fqn));
        }

        var initialStateError = InitialStateValidator.Validate(
            type, initialState, initialStateLocation, ctx.SemanticModel.Compilation);
        // A store is generated only for a closed type that the generated code can name and create.
        // A store whose InitialState factory cannot be called would not compile, so it is not
        // generated either: ZFLUX004 is then the only error.
        var canGenerate = true;
        if (initialStateError is not null)
        {
            canGenerate = false;
            diagnostics.Add(initialStateError);
        }

        if (IsGenericOrInGenericType(type))
        {
            // ZFLUX006 — at the feature type.
            canGenerate = false;
            diagnostics.Add(DiagnosticInfo.Create(
                Diagnostics.ZFLUX006_GenericFeature,
                SourceLocations.Of(type),
                fqn));
        }
        else if (!IsAccessibleToAssembly(type))
        {
            // ZFLUX007 — at the feature type.
            canGenerate = false;
            diagnostics.Add(DiagnosticInfo.Create(
                Diagnostics.ZFLUX007_FeatureNotAccessible,
                SourceLocations.Of(type),
                fqn));
        }
        else if (initialState is null && !HasParameterlessConstructor(type))
        {
            // ZFLUX009 — at the feature type. Without a factory the store creates the initial
            // state with `new TState()`.
            canGenerate = false;
            diagnostics.Add(DiagnosticInfo.Create(
                Diagnostics.ZFLUX009_FeatureHasNoParameterlessConstructor,
                SourceLocations.Of(type),
                fqn));
        }

        return new FeatureInfo(
            fqn,
            type.Name,
            isStruct,
            isPartial,
            initialState,
            HintNames.ForFeature(type),
            StoreEmitter.GetStoreClassName(type),
            canGenerate,
            isStruct ? AtomicValueTypeOf(type) : null,
            LocationInfo.From(SourceLocations.Of(type)),
            new EquatableArray<DiagnosticInfo>(diagnostics.ToImmutable()));
    }

    /// <summary>
    /// The type a struct store can read its state as with one atomic load, or <see langword="null"/>.
    /// The state must be a single instance field, of a primitive no wider than a pointer or of a
    /// reference type. dotnet/runtime docs/design/specs/Memory-model.md guarantees that "memory accesses to
    /// properly aligned data of primitive and Enum types with size up to the platform pointer size
    /// are always atomic", and that "managed references are always aligned to their size on the
    /// given platform and accesses are atomic". A struct of
    /// two ints is as wide as a pointer on a 64-bit platform but is two fields, so it is not one
    /// load. A long, a double or a decimal is not atomic on a 32-bit platform. Any other struct
    /// field, even a struct that wraps one int, is not matched: only the primitives are proven.
    /// A struct with a <c>StructLayout.Pack</c> is not matched, see <see cref="HasPackedLayout"/>.
    /// Static and const fields are not part of the state. The store checks at run time that the
    /// state is as wide as the field, so an explicit layout that pads it falls back too.
    /// </summary>
    private static string? AtomicValueTypeOf(INamedTypeSymbol type)
    {
        if (HasPackedLayout(type)) return null;

        IFieldSymbol? only = null;
        foreach (var member in type.GetMembers())
        {
            if (member is not IFieldSymbol { IsStatic: false, IsConst: false } field) continue;
            if (only is not null) return null;
            only = field;
        }

        if (only is null) return null;

        var fieldType = only.Type;
        if (fieldType is INamedTypeSymbol { TypeKind: TypeKind.Enum, EnumUnderlyingType: { } underlying })
        {
            fieldType = underlying;
        }

        switch (fieldType.SpecialType)
        {
            case SpecialType.System_Boolean: return "bool";
            case SpecialType.System_Byte: return "byte";
            case SpecialType.System_SByte: return "sbyte";
            case SpecialType.System_Int16: return "short";
            case SpecialType.System_UInt16: return "ushort";
            case SpecialType.System_Int32: return "int";
            case SpecialType.System_UInt32: return "uint";
            case SpecialType.System_Char: return "ushort"; // Volatile has no char overload
            case SpecialType.System_Single: return "float";
            case SpecialType.System_IntPtr: return "nint";
            case SpecialType.System_UIntPtr: return "nuint";
        }

        // A reference: class, interface, delegate, array. A type parameter cannot occur, a generic
        // feature gets no store. A Nullable of a struct is a struct, so it is not matched.
        return fieldType.IsReferenceType && fieldType.TypeKind != TypeKind.TypeParameter
            ? "object"
            : null;
    }

    /// <summary>
    /// Whether the struct sets <c>StructLayout.Pack</c>. Packing lowers the struct's alignment
    /// below the width of its field, so the field can sit at an address that is not a multiple
    /// of its width, and a read of it is no longer atomic. Any <c>Pack</c> is treated as packed:
    /// a pack at least as wide as the field is harmless, but nobody sets one for a one-field
    /// state, so the exact comparison is not worth the code.
    /// </summary>
    private static bool HasPackedLayout(INamedTypeSymbol type)
    {
        foreach (var attribute in type.GetAttributes())
        {
            if (!string.Equals(
                    attribute.AttributeClass?.ToDisplayString(),
                    "System.Runtime.InteropServices.StructLayoutAttribute",
                    System.StringComparison.Ordinal))
            {
                continue;
            }

            foreach (var named in attribute.NamedArguments)
            {
                if (string.Equals(named.Key, "Pack", System.StringComparison.Ordinal)
                    && named.Value.Value is int pack
                    && pack != 0)
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>
    /// The generator only sees a generic feature's definition, never the type arguments it is
    /// used with, so it has no closed type to make a store for.
    /// </summary>
    private static bool IsGenericOrInGenericType(INamedTypeSymbol type)
    {
        for (var t = type; t is not null; t = t.ContainingType)
        {
            if (t.Arity > 0) return true;
        }
        return false;
    }

    /// <summary>
    /// Whether the generated store can write <c>new TState()</c>. A struct always can. A class
    /// can when it is not abstract and declares, or is given, a parameterless constructor that is
    /// public, internal or protected internal. A record class with only a primary constructor
    /// has none.
    /// </summary>
    private static bool HasParameterlessConstructor(INamedTypeSymbol type)
    {
        if (type.IsValueType) return true;
        if (type.IsAbstract || type.IsStatic) return false;

        foreach (var constructor in type.InstanceConstructors)
        {
            if (constructor.Parameters.Length == 0
                && constructor.DeclaredAccessibility is Accessibility.Public
                    or Accessibility.Internal
                    or Accessibility.ProtectedOrInternal)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// The generated store, dispatcher and registrations live in their own namespace, so they
    /// can name the feature only if it and every type containing it are public, internal or
    /// protected internal, and it is not a file-local type.
    /// </summary>
    private static bool IsAccessibleToAssembly(INamedTypeSymbol type)
    {
        for (var t = type; t is not null; t = t.ContainingType)
        {
            if (t.IsFileLocal) return false;
            if (t.DeclaredAccessibility is Accessibility.Private
                or Accessibility.Protected
                or Accessibility.ProtectedAndInternal)
            {
                return false;
            }
        }
        return true;
    }

    private static Location? NamedArgumentLocation(AttributeData attribute, string name)
    {
        if (attribute.ApplicationSyntaxReference?.GetSyntax() is not AttributeSyntax syntax
            || syntax.ArgumentList is null)
        {
            return null;
        }

        foreach (var argument in syntax.ArgumentList.Arguments)
        {
            if (argument.NameEquals is { } nameEquals
                && string.Equals(nameEquals.Name.Identifier.ValueText, name, System.StringComparison.Ordinal))
            {
                return argument.GetLocation();
            }
        }

        return null;
    }

    private static bool IsDeclaredPartial(INamedTypeSymbol type)
    {
        foreach (var syntaxRef in type.DeclaringSyntaxReferences)
        {
            if (syntaxRef.GetSyntax() is TypeDeclarationSyntax decl)
            {
                foreach (var modifier in decl.Modifiers)
                {
                    if (modifier.IsKind(Microsoft.CodeAnalysis.CSharp.SyntaxKind.PartialKeyword))
                    {
                        return true;
                    }
                }
            }
        }
        return false;
    }
}
