using System;
using System.Threading;

namespace ZeroAlloc.Flux.Benchmarks;

// The hand-written equivalents the generated code is measured against: what a developer writes
// without Flux. A store is a field, a lock and an Action<T>, and a dispatcher holds the stores
// directly. The difference to the generated rows is the library overhead: the container lookup,
// the store's sequence lock, the reducer delegate and the ValueTask.

/// <summary>A struct state guarded by a lock, read with a plain field read.</summary>
internal sealed class HandStore
{
    private readonly Lock _lock = new();
    private CounterState _state;
    private Action<CounterState>? _stateChanged;

    /// <summary>A plain read: not torn for a one-int state, and not synchronised.</summary>
    public CounterState Value => _state;

    /// <summary>Adds a subscriber, as <c>StateChanged +=</c> does on the generated store.</summary>
    public void Subscribe(Action<CounterState> handler) => _stateChanged += handler;

    public void Update(Func<CounterState, CounterState> reducer)
    {
        CounterState next;
        lock (_lock)
        {
            next = reducer(_state);
            _state = next;
        }
        _stateChanged?.Invoke(next);
    }
}
