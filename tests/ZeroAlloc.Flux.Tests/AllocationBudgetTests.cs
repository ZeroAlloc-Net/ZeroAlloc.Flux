using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using ZeroAlloc.Flux;
using ZeroAlloc.Flux.Generated;
using ZeroAlloc.TestHelpers;
using Xunit;

namespace ZeroAlloc.Flux.Tests;

// Allocation budgets for the documented hot paths of the generated Flux runtime. Each
// budgeted test wires the production DI container (services.AddZeroAllocFlux()) and drives
// the generated FluxDispatcher / Store_* directly through the IDispatcher / IStore<>
// interfaces — the way every consumer calls into them.
//
// AllocationGate only ships a Func<ValueTask<T>> overload; the dispatcher returns a plain
// ValueTask, so we drain it inline (the sync-completion check from AssertBudgetValueTask is
// duplicated here in-place). If the ValueTask suspends the test fails — which is exactly the
// budget contract.
public sealed class AllocationBudgetTests
{
    [Fact]
    public void DispatchAsync_SyncPath_ZeroAllocation()
    {
        // Single-feature dispatch with no subscribers. The generator emits a straight-line
        // return store.UpdateAsync(action, static (s, a) => Reducer.On(s, a)); the lambda is
        // non-capturing, so the compiler caches its delegate, and the JIT collapses the
        // interface-level typeof-chain to a direct call for the known TAction. Budget: 0 B.
        var services = new ServiceCollection();
        services.AddZeroAllocFlux();
        using var sp = services.BuildServiceProvider();

        var dispatcher = sp.GetRequiredService<IDispatcher>();
        var action = new ResetAction();

        AllocationGate.AssertBudget(
            budgetBytes: 0,
            iterations: 1000,
            action: () =>
            {
                var t = dispatcher.DispatchAsync(action);
                if (!t.IsCompletedSuccessfully)
                {
                    throw new InvalidOperationException(
                        "AllocationGate: DispatchAsync did not complete synchronously — " +
                        "awaiter machinery would pollute the measurement.");
                }
            },
            label: "DispatchAsync (ResetAction, single feature, no subscribers)");
    }

    [Fact]
    public void DispatchAsync_WithStateChangedSubscribers_ZeroAllocation()
    {
        // The full documented hot path: DispatchAsync fans IncrementAction out to two features,
        // each Store_*.UpdateAsync runs its reducer and raises StateChanged to a subscriber.
        // Subscribing allocates the handler once, outside the measured loop; raising the event
        // must not allocate. Budget: 0 B.
        var services = new ServiceCollection();
        services.AddZeroAllocFlux();
        using var sp = services.BuildServiceProvider();

        var dispatcher = sp.GetRequiredService<IDispatcher>();
        var counter = sp.GetRequiredService<IStore<CounterState>>();
        var badge = sp.GetRequiredService<IStore<BadgeCountState>>();
        var notifications = 0;
        Action<CounterState> onCounter = _ => notifications++;
        Action<BadgeCountState> onBadge = _ => notifications++;
        counter.StateChanged += onCounter;
        badge.StateChanged += onBadge;
        var action = new IncrementAction(1);
        var dispatches = 0;

        AllocationGate.AssertBudget(
            budgetBytes: 0,
            iterations: 1000,
            action: () =>
            {
                dispatches++;
                var t = dispatcher.DispatchAsync(action);
                if (!t.IsCompletedSuccessfully)
                {
                    throw new InvalidOperationException(
                        "AllocationGate: DispatchAsync did not complete synchronously — " +
                        "awaiter machinery would pollute the measurement.");
                }
            },
            label: "DispatchAsync (IncrementAction, two features, StateChanged subscribers)");

        // Every dispatch the gate made, warmup included, notified both subscribers. Counted, not
        // assumed: how many warmup and measured calls the gate makes is up to the gate.
        Assert.Equal(2 * dispatches, notifications);
        counter.StateChanged -= onCounter;
        badge.StateChanged -= onBadge;
    }

    [Fact]
    public void StoreValue_Getter_ZeroAllocation()
    {
        // Library promise: IStore<T>.Value is a lock-free read. With T == record struct, the
        // sequence-locked read copies the value to the caller's stack — zero heap allocation.
        var services = new ServiceCollection();
        services.AddZeroAllocFlux();
        using var sp = services.BuildServiceProvider();

        var counter = sp.GetRequiredService<IStore<CounterState>>();

        AllocationGate.AssertBudget(
            budgetBytes: 0,
            iterations: 1000,
            action: () => { _ = counter.Value; },
            label: "IStore<CounterState>.Value getter");
    }

    [Fact]
    public void DispatchAsync_ClassFeature_AllocatesExactlyTheNewState()
    {
        // A record class feature cannot avoid allocating: every reducer returns a new instance.
        // TallyState(int Count) is an object header (8 B), a method table pointer (8 B) and one
        // int, rounded up to 24 B. That is the whole budget: the dispatcher, the CAS loop and the
        // cached reducer delegate allocate nothing. The gate is at most, so the second assertion
        // proves 24 is exact and not a loose upper bound.
        var services = new ServiceCollection();
        services.AddZeroAllocFlux();
        using var sp = services.BuildServiceProvider();

        var dispatcher = sp.GetRequiredService<IDispatcher>();
        var action = new TallyAction();
        Action dispatch = () => RequireSync(dispatcher.DispatchAsync(action));

        AllocationGate.AssertBudget(24, 1000, dispatch, "DispatchAsync (TallyAction, class feature)");
        Assert.ThrowsAny<Exception>(() => AllocationGate.AssertBudget(
            23, 1000, dispatch, "DispatchAsync (TallyAction, class feature) at 23 B"));
    }

    [Fact]
    public void DispatchAsync_FanOutToClassAndStructFeature_AllocatesExactlyTheNewClassState()
    {
        // MixedAction fans out to CounterState (struct, 0 B) and TallyState (class, 24 B for the
        // new instance, see above). The synchronous fan-out adds nothing to that.
        var services = new ServiceCollection();
        services.AddZeroAllocFlux();
        using var sp = services.BuildServiceProvider();

        var dispatcher = sp.GetRequiredService<IDispatcher>();
        var action = new MixedAction();
        Action dispatch = () => RequireSync(dispatcher.DispatchAsync(action));

        AllocationGate.AssertBudget(24, 1000, dispatch, "DispatchAsync (MixedAction, struct + class feature)");
        Assert.ThrowsAny<Exception>(() => AllocationGate.AssertBudget(
            23, 1000, dispatch, "DispatchAsync (MixedAction, struct + class feature) at 23 B"));
    }

    [Fact]
    public void StoreValue_Getter_AtomicShapes_ZeroAllocation()
    {
        var services = new ServiceCollection();
        services.AddZeroAllocFlux();
        using var sp = services.BuildServiceProvider();
        var ints = sp.GetRequiredService<IStore<AtomicIntState>>();
        var refs = sp.GetRequiredService<IStore<AtomicRefState>>();
        var pairs = sp.GetRequiredService<IStore<PairState>>();

        AllocationGate.AssertBudget(0, 1000, () => { _ = ints.Value; }, "IStore<AtomicIntState>.Value");
        AllocationGate.AssertBudget(0, 1000, () => { _ = refs.Value; }, "IStore<AtomicRefState>.Value");
        AllocationGate.AssertBudget(0, 1000, () => { _ = pairs.Value; }, "IStore<PairState>.Value");
    }

    private static void RequireSync(ValueTask t)
    {
        if (!t.IsCompletedSuccessfully)
        {
            throw new InvalidOperationException(
                "AllocationGate: DispatchAsync did not complete synchronously.");
        }
    }
}
