using System.Globalization;
using System.Text;
using Microsoft.CodeAnalysis;

namespace ZeroAlloc.Flux.Generator;

/// <summary>
/// Emits the per-feature <c>Store_&lt;QualifiedName&gt;</c> class that implements
/// <c>IStore&lt;TFeature&gt;</c>. Two code paths:
/// <list type="bullet">
///   <item><b>Struct features</b> — writers are guarded by a private <c>object _lock</c>; the
///         reducer runs, and its result is written, under the monitor. Reads are lock-free
///         through a sequence lock: the writer makes an <c>int _version</c> odd before it writes
///         the state and even again after, and the reader retries until it sees the same even
///         version on both sides of its copy. A struct wider than a pointer is copied field by
///         field, so without this a reader racing a writer could return a torn state, see #134.
///         The sequence lock costs a full memory barrier per read, so a state that cannot tear
///         skips it, see <see cref="FeatureInfo.AtomicValueType"/>: a struct that is one field
///         of a primitive, or of a reference type, is read and written with a single volatile
///         access of that type.</item>
///   <item><b>Class features</b> — CAS retry loop via <see cref="System.Threading.Interlocked"/>
///         on the reference field: read, reduce, and swap only if the field still holds the
///         instance that was read, else retry. The reducer can run more than once per dispatch,
///         so it must be pure. No monitor needed. Reads are a single reference load, which is
///         atomic, so they need no sequence lock.</item>
/// </list>
/// The emitted class lives in the synthetic <c>ZeroAlloc.Flux.Generated</c> namespace so the
/// mangled type name never collides with consumer code.
/// </summary>
internal static class StoreEmitter
{
    /// <summary>Namespace every generated Flux artefact lives in.</summary>
    public const string GeneratedNamespace = "ZeroAlloc.Flux.Generated";

    /// <summary>
    /// Class name for the store implementation of <paramref name="feature"/>, unique in the
    /// compilation. It is qualified by the same parts as the store's hint name, see
    /// <see cref="HintNames.ForFeature"/>, written as one identifier: <c>Store_</c>, then the
    /// namespace, containing types and feature, where a namespace dot is written as <c>_</c>, a
    /// nesting <c>+</c> as <c>_2</c>, an arity <c>`n</c> as <c>_3n</c>, and a <c>_</c> in a name as
    /// <c>_1</c>. For example <c>App.CounterState</c> is <c>Store_App_CounterState</c>,
    /// <c>App_X.CounterState</c> is <c>Store_App_1X_CounterState</c>, and <c>App.Outer.CounterState</c>,
    /// nested in <c>Outer</c>, is <c>Store_App_Outer_2CounterState</c>.
    /// </summary>
    /// <remarks>
    /// Every <c>_</c> in the result starts a two-character token whose second character says
    /// what it is: <c>1</c>, <c>2</c> or <c>3</c> for the tokens above, anything else for a dot
    /// followed by the next name, which cannot start with a digit. So the name can be read back
    /// and two features never share one, while the common case keeps the name it had before
    /// #142. The old name replaced every dot with <c>_</c> and kept the <c>_</c> in names, so
    /// <c>App_X.CounterState</c> and <c>App.X_CounterState</c> shared it. No store is generated for
    /// a generic feature, see ZFLUX006, but its name is still well defined.
    /// </remarks>
    public static string GetStoreClassName(INamedTypeSymbol feature)
    {
        var sb = new StringBuilder("Store");
        AppendNamespace(sb, feature.ContainingNamespace);
        AppendTypeChain(sb, feature);
        return sb.ToString();
    }

    private static void AppendNamespace(StringBuilder sb, INamespaceSymbol? ns)
    {
        if (ns is null || ns.IsGlobalNamespace) return;
        AppendNamespace(sb, ns.ContainingNamespace);
        sb.Append('_');
        AppendEscaped(sb, ns.Name);
    }

    private static void AppendTypeChain(StringBuilder sb, INamedTypeSymbol type)
    {
        if (type.ContainingType is { } outer)
        {
            AppendTypeChain(sb, outer);
            sb.Append("_2");
        }
        else
        {
            sb.Append('_');
        }

        AppendEscaped(sb, type.Name);
        if (type.Arity > 0) sb.Append("_3").Append(type.Arity.ToString(CultureInfo.InvariantCulture));
    }

    private static void AppendEscaped(StringBuilder sb, string name)
    {
        foreach (var c in name)
        {
            if (c == '_') sb.Append("_1");
            else sb.Append(c);
        }
    }

    /// <summary>
    /// Renders the full <c>.cs</c> file source for a single feature's store.
    /// </summary>
    public static string Emit(FeatureInfo feature)
    {
        var className = feature.StoreClassName;
        var stateType = feature.FullyQualifiedName;
        var atomic = feature.IsStruct ? feature.AtomicValueType : null;
        var sb = new StringBuilder();

        sb.AppendLine("// <auto-generated/>");
        sb.AppendLine("#nullable enable");
        sb.AppendLine("using System;");
        sb.AppendLine("using System.Threading.Tasks;");
        sb.AppendLine("using ZeroAlloc.Flux;");
        sb.AppendLine();
        sb.Append("namespace ").Append(GeneratedNamespace).AppendLine(";");
        sb.AppendLine();
        sb.Append("internal sealed class ").Append(className)
          .Append(" : IStore<").Append(stateType).AppendLine(">");
        sb.AppendLine("{");

        if (feature.IsStruct)
        {
            sb.AppendLine("    private readonly object _lock = new();");
            sb.AppendLine("    // Sequence lock for Value: odd while a writer is replacing _state, even otherwise.");
            sb.AppendLine("    private int _version;");
        }
        sb.Append("    private ").Append(stateType).AppendLine(" _state;");
        sb.AppendLine();

        // Constructor
        if (feature.InitialStateFactoryName is { } factory)
        {
            sb.Append("    public ").Append(className).AppendLine("(System.IServiceProvider sp)");
            sb.AppendLine("    {");
            sb.Append("        _state = ").Append(stateType).Append('.').Append(factory).AppendLine("(sp);");
            sb.AppendLine("    }");
        }
        else
        {
            sb.Append("    public ").Append(className).AppendLine("()");
            sb.AppendLine("    {");
            sb.Append("        _state = new ").Append(stateType).AppendLine("();");
            sb.AppendLine("    }");
        }
        sb.AppendLine();

        if (feature.IsStruct)
        {
            EmitStructValue(sb, stateType, atomic);
        }
        else
        {
            sb.Append("    public ").Append(stateType).AppendLine(" Value => _state;");
        }
        sb.AppendLine();
        sb.Append("    public event Action<").Append(stateType).AppendLine(">? StateChanged;");
        sb.AppendLine();

        // The reducer runs inside the atomic section, on the state it replaces. Computing the new
        // state outside it and writing it afterwards loses concurrent updates, see #131.
        //
        // Update does the work and returns nothing: the store never suspends, so UpdateAsync is
        // Update plus a completed task. The dispatcher fan-out calls Update, which spares it an
        // async state machine per dispatch.
        sb.AppendLine("    internal ValueTask UpdateAsync<TAction>(");
        sb.AppendLine("        TAction action,");
        sb.Append("        Func<").Append(stateType).Append(", TAction, ").Append(stateType).AppendLine("> reducer)");
        sb.AppendLine("    {");
        sb.AppendLine("        Update(action, reducer);");
        sb.AppendLine("        return ValueTask.CompletedTask;");
        sb.AppendLine("    }");
        sb.AppendLine();
        sb.AppendLine("    internal void Update<TAction>(");
        sb.AppendLine("        TAction action,");
        sb.Append("        Func<").Append(stateType).Append(", TAction, ").Append(stateType).AppendLine("> reducer)");
        sb.AppendLine("    {");
        sb.Append("        ").Append(stateType).AppendLine(" newState;");
        if (feature.IsStruct)
        {
            sb.AppendLine("        lock (_lock)");
            sb.AppendLine("        {");
            sb.AppendLine("            newState = reducer(_state, action);");
            if (atomic is not null)
            {
                AppendAtomicGuard(sb, "            ", stateType, atomic);
                sb.AppendLine("            {");
                sb.AppendLine("                // One aligned store of the whole state: a reader sees the old or the new");
                sb.AppendLine("                // state. The release makes the reducer's writes visible before the state.");
                sb.Append("                System.Threading.Volatile.Write(ref System.Runtime.CompilerServices.Unsafe.As<")
                  .Append(stateType).Append(", ").Append(atomic).AppendLine(">(ref _state),");
                sb.Append("                    System.Runtime.CompilerServices.Unsafe.As<")
                  .Append(stateType).Append(", ").Append(atomic).AppendLine(">(ref newState));");
                sb.AppendLine("            }");
                sb.AppendLine("            else");
                sb.AppendLine("            {");
                AppendSequenceWrite(sb, "                ");
                sb.AppendLine("            }");
            }
            else
            {
                AppendSequenceWrite(sb, "            ");
            }
            sb.AppendLine("        }");
        }
        else
        {
            // ReferenceEquals, not the record's value equality: the swap succeeded only when
            // the field still holds the very instance the reducer ran on.
            sb.AppendLine("        while (true)");
            sb.AppendLine("        {");
            sb.AppendLine("            var oldState = System.Threading.Volatile.Read(ref _state);");
            sb.AppendLine("            newState = reducer(oldState, action);");
            sb.AppendLine("            if (object.ReferenceEquals(");
            sb.AppendLine("                System.Threading.Interlocked.CompareExchange(ref _state, newState, oldState),");
            sb.AppendLine("                oldState))");
            sb.AppendLine("            {");
            sb.AppendLine("                break;");
            sb.AppendLine("            }");
            sb.AppendLine("        }");
        }
        sb.AppendLine("        StateChanged?.Invoke(newState);");
        sb.AppendLine("    }");
        sb.AppendLine("}");

        return sb.ToString();
    }

    /// <summary>
    /// The guard of the atomic paths: true when the state is exactly as wide as the field it is
    /// read as, which the JIT folds to a constant. It is false only for a layout that pads the
    /// struct, and that state takes the sequence lock, so the field type is a proven shape and not
    /// a guess about layout.
    /// </summary>
    private static void AppendAtomicGuard(StringBuilder sb, string indent, string stateType, string atomic)
    {
        sb.Append(indent).Append("if (System.Runtime.CompilerServices.Unsafe.SizeOf<").Append(stateType)
          .Append(">() == System.Runtime.CompilerServices.Unsafe.SizeOf<").Append(atomic).AppendLine(">())");
    }

    private static void AppendSequenceWrite(StringBuilder sb, string indent)
    {
        sb.Append(indent).AppendLine("// Only writers change _version, and they hold _lock, so the plain read of it is");
        sb.Append(indent).AppendLine("// current. Interlocked.Increment is a full fence: the state stores below cannot");
        sb.Append(indent).AppendLine("// move above the odd version. Volatile.Write is a release: they cannot move below");
        sb.Append(indent).AppendLine("// the even version either. A reader therefore never sees an even version around a");
        sb.Append(indent).AppendLine("// partly written state.");
        sb.Append(indent).AppendLine("System.Threading.Interlocked.Increment(ref _version);");
        sb.Append(indent).AppendLine("_state = newState;");
        sb.Append(indent).AppendLine("System.Threading.Volatile.Write(ref _version, _version + 1);");
    }

    /// <summary>
    /// Emits the lock-free, allocation-free <c>Value</c> getter of a struct store, the reader side
    /// of <c>UpdateAsync</c>. Two shapes:
    /// <list type="bullet">
    ///   <item>When <paramref name="atomic"/> is set, the state is one field of a primitive or of
    ///         a reference type, and one acquire load of it returns a whole state: no sequence
    ///         lock, no barrier. The load is a <c>Volatile.Read</c> of the state reinterpreted as
    ///         that field type. A <c>Unsafe.SizeOf</c> check, folded by the JIT, confirms the
    ///         state is as wide as the field, else the sequence lock below runs.</item>
    ///   <item>Every other state keeps the sequence lock.</item>
    /// </list>
    /// </summary>
    private static void EmitStructValue(StringBuilder sb, string stateType, string? atomic)
    {
        sb.Append("    public ").Append(stateType).AppendLine(" Value");
        sb.AppendLine("    {");
        sb.AppendLine("        get");
        sb.AppendLine("        {");
        if (atomic is not null)
        {
            sb.AppendLine("            // This state is a single field of a primitive no wider than a pointer, or of a");
            sb.AppendLine("            // reference type. dotnet/runtime docs/design/specs/Memory-model.md, Atomic memory");
            sb.AppendLine("            // accesses: \"Memory accesses to properly aligned data of primitive and Enum types");
            sb.AppendLine("            // with size up to the platform pointer size are always atomic\" and \"Managed");
            sb.AppendLine("            // references are always aligned to their size on the given platform and accesses");
            sb.AppendLine("            // are atomic.\" So it cannot tear, and Volatile.Read is an acquire, so it");
            sb.AppendLine("            // also sees what the writer did before it published the state. Size alone does");
            sb.AppendLine("            // not make a state safe: two ints are eight bytes but two fields, which the");
            sb.AppendLine("            // runtime may copy as two loads, so only this shape skips the sequence lock below.");
            AppendAtomicGuard(sb, "            ", stateType, atomic);
            sb.AppendLine("            {");
            sb.Append("                var raw = System.Threading.Volatile.Read(ref System.Runtime.CompilerServices.Unsafe.As<")
              .Append(stateType).Append(", ").Append(atomic).AppendLine(">(ref _state));");
            sb.Append("                return System.Runtime.CompilerServices.Unsafe.As<").Append(atomic).Append(", ")
              .Append(stateType).AppendLine(">(ref raw);");
            sb.AppendLine("            }");
            sb.AppendLine();
        }
        sb.AppendLine("            // A struct wider than a pointer is copied field by field, so a copy that races a");
        sb.AppendLine("            // writer can mix two states. Retry until the same even version is seen on both");
        sb.AppendLine("            // sides of the copy: then no writer ran during it. Ordering: the first");
        sb.AppendLine("            // Volatile.Read is an acquire, so the state loads cannot move above it. An");
        sb.AppendLine("            // acquire does not stop earlier loads from moving below it, so volatile reads");
        sb.AppendLine("            // alone could let the copy slip past the second version read.");
        sb.AppendLine("            // Interlocked.MemoryBarrier is a full fence that keeps the copy above it.");
        sb.AppendLine("            var spinner = default(System.Threading.SpinWait);");
        sb.AppendLine("            while (true)");
        sb.AppendLine("            {");
        sb.AppendLine("                var before = System.Threading.Volatile.Read(ref _version);");
        sb.AppendLine("                if ((before & 1) == 0)");
        sb.AppendLine("                {");
        sb.AppendLine("                    var state = _state;");
        sb.AppendLine("                    System.Threading.Interlocked.MemoryBarrier();");
        sb.AppendLine("                    if (System.Threading.Volatile.Read(ref _version) == before)");
        sb.AppendLine("                    {");
        sb.AppendLine("                        return state;");
        sb.AppendLine("                    }");
        sb.AppendLine("                }");
        sb.AppendLine("                spinner.SpinOnce();");
        sb.AppendLine("            }");
        sb.AppendLine("        }");
        sb.AppendLine("    }");
    }
}
