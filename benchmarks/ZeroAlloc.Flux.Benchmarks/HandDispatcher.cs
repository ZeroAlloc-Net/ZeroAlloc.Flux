using System;

namespace ZeroAlloc.Flux.Benchmarks;

/// <summary>Three stores and no container: a dispatcher written by hand.</summary>
internal sealed class HandDispatcher
{
    private static readonly Func<CounterState, CounterState> Reset = static _ => new CounterState(0);
    private static readonly Func<CounterState, CounterState> Increment = static s => new CounterState(s.Count + 1);
    private static readonly Func<TallyState, TallyState> Tally = static s => new TallyState(s.Count + 1);

    public HandStore Counter { get; } = new();

    public HandStore Badge { get; } = new();

    public HandClassStore Tallies { get; } = new();

    public void Dispatch(ResetAction action) => Counter.Update(Reset);

    public void Dispatch(IncrementAction action)
    {
        Counter.Update(Increment);
        Badge.Update(Increment);
    }

    public void Dispatch(TallyAction action) => Tallies.Update(Tally);
}
