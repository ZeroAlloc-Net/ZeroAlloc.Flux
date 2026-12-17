namespace ZeroAlloc.Flux.Benchmarks;

/// <summary>A class (<c>record</c>) feature: every dispatch allocates the new state instance.</summary>
[Feature]
public sealed partial record TallyState(int Count)
{
    public TallyState() : this(0) { }
}
