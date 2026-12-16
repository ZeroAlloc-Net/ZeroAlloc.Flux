namespace ZeroAlloc.Flux.Benchmarks;

public static partial class TallyReducers
{
    [Reducer]
    public static TallyState On(TallyState state, TallyAction _) => new(state.Count + 1);
}
