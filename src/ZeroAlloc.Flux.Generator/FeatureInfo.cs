namespace ZeroAlloc.Flux.Generator;

/// <summary>
/// A <c>[Feature]</c>-decorated type found by <see cref="FeatureDiscovery"/>. Value data only, no
/// symbols, so it compares equal across compilations and the pipeline can cache it.
/// </summary>
/// <param name="FullyQualifiedName">
/// Fully-qualified type name including <c>global::</c> prefix, e.g.
/// <c>global::MyNamespace.CounterState</c>.
/// </param>
/// <param name="Name">The bare type name, e.g. <c>CounterState</c>.</param>
/// <param name="IsStruct"><see langword="true"/> when the feature is a record struct.</param>
/// <param name="IsPartial">
/// <see langword="false"/> when none of the type's syntax declarations carry the
/// <c>partial</c> modifier — fires <c>ZFLUX005</c> in that case.
/// </param>
/// <param name="InitialStateFactoryName">
/// The value of <c>[Feature(InitialState = "Name")]</c>, or <see langword="null"/> when
/// the named-arg isn't supplied. Validated by <see cref="InitialStateValidator"/>.
/// </param>
/// <param name="HintName">
/// The hint name of the feature's generated store file, from <see cref="HintNames.ForFeature"/>.
/// </param>
/// <param name="StoreClassName">
/// The name of the feature's generated store class, from
/// <see cref="StoreEmitter.GetStoreClassName"/>.
/// </param>
/// <param name="CanGenerate">
/// <see langword="false"/> when no store can be generated for the feature: its InitialState
/// factory is invalid, <c>ZFLUX004</c>, it is generic or nested in a generic type,
/// <c>ZFLUX006</c>, it is not accessible to the rest of its assembly, <c>ZFLUX007</c>, or it has
/// no InitialState factory and cannot be created with <c>new TState()</c>, <c>ZFLUX009</c>.
/// </param>
/// <param name="AtomicValueType">
/// For a struct feature that is one instance field of a type whose reads are atomic on every
/// supported platform, the C# keyword of the type the store reads it as: <c>bool</c>, <c>byte</c>,
/// <c>sbyte</c>, <c>short</c>, <c>ushort</c>, <c>int</c>, <c>uint</c>, <c>float</c>,
/// <c>nint</c> or <c>nuint</c> (a char reads as <c>ushort</c>, an enum as its underlying type), or <c>object</c> for a
/// reference. <see langword="null"/> for every other state: a class, or a struct with several
/// fields or a field that is wider than a pointer or not a primitive. Those keep the sequence
/// lock, see <see cref="StoreEmitter"/>.
/// </param>
/// <param name="Location">The feature's identifier, where <c>ZFLUX008</c> is reported.</param>
/// <param name="Diagnostics">
/// ZFLUX004 to ZFLUX007 and ZFLUX009 for this feature, found when it was built.
/// </param>
internal sealed record FeatureInfo(
    string FullyQualifiedName,
    string Name,
    bool IsStruct,
    bool IsPartial,
    string? InitialStateFactoryName,
    string HintName,
    string StoreClassName,
    bool CanGenerate,
    string? AtomicValueType,
    LocationInfo? Location,
    EquatableArray<DiagnosticInfo> Diagnostics);
