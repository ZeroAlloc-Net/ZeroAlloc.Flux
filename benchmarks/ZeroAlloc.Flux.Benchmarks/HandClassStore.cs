using System;
using System.Threading;

namespace ZeroAlloc.Flux.Benchmarks;

/// <summary>A class state swapped with a compare-and-swap loop.</summary>
internal sealed class HandClassStore
{
    private TallyState _state = new();

    public TallyState Value => Volatile.Read(ref _state);

    public void Update(Func<TallyState, TallyState> reducer)
    {
        while (true)
        {
            var old = Volatile.Read(ref _state);
            var next = reducer(old);
            if (ReferenceEquals(Interlocked.CompareExchange(ref _state, next, old), old))
            {
                return;
            }
        }
    }
}
