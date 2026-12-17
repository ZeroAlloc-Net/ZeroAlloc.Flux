using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using ZeroAlloc.Flux;
using ZeroAlloc.Flux.Generated;
using Xunit;

namespace ZeroAlloc.Flux.Tests;

// The struct store reads Value without a sequence lock only for a state that is one field of an
// atomically readable type, and keeps the sequence lock for every other shape. These tests run a
// writer against readers on both kinds of shape. A pair of ints is eight bytes but two fields: it
// can straddle, which is why size alone does not pick the fast path.
public sealed class ValueReadShapeTests
{
    private const int Writers = 2;
    private const int Readers = 4;
    private const int StepsPerWriter = 250_000;

    private static ServiceProvider Build()
    {
        var services = new ServiceCollection();
        services.AddZeroAllocFlux();
        return services.BuildServiceProvider();
    }

    [Fact]
    public async Task AtomicInt_ConcurrentReads_AreMonotonicAndComplete()
    {
        using var sp = Build();
        var dispatcher = sp.GetRequiredService<IDispatcher>();
        var store = sp.GetRequiredService<IStore<AtomicIntState>>();

        var bad = await Run(
            () => dispatcher.DispatchAsync(new AtomicStepAction()),
            () =>
            {
                var last = 0;
                return () =>
                {
                    var n = store.Value.N;
                    var ok = n >= last && n <= Writers * StepsPerWriter;
                    last = n;
                    return ok;
                };
            });

        Assert.Equal(0, bad);
        Assert.Equal(Writers * StepsPerWriter, store.Value.N);
    }

    [Fact]
    public async Task AtomicReference_ConcurrentReads_SeeAFullyBuiltPayload()
    {
        using var sp = Build();
        var dispatcher = sp.GetRequiredService<IDispatcher>();
        var store = sp.GetRequiredService<IStore<AtomicRefState>>();

        var bad = await Run(
            () => dispatcher.DispatchAsync(new RefStepAction()),
            () => () =>
            {
                var p = store.Value.Value;
                return p is null || (p.A == p.B && p.A == p.C && p.A == p.D && p.A >= 1);
            });

        Assert.Equal(0, bad);
        Assert.Equal(Writers * StepsPerWriter, store.Value.Value!.A);
    }

    [Fact]
    public async Task PairOfInts_ConcurrentReads_NeverSeeATornState()
    {
        using var sp = Build();
        var dispatcher = sp.GetRequiredService<IDispatcher>();
        var store = sp.GetRequiredService<IStore<PairState>>();

        var bad = await Run(
            () => dispatcher.DispatchAsync(new PairStepAction()),
            () => () =>
            {
                var s = store.Value;
                return s.A == s.B;
            });

        Assert.Equal(0, bad);
        Assert.Equal(new PairState(Writers * StepsPerWriter, Writers * StepsPerWriter), store.Value);
    }

    [Fact]
    public async Task SingleLong_ConcurrentReads_AreMonotonic()
    {
        using var sp = Build();
        var dispatcher = sp.GetRequiredService<IDispatcher>();
        var store = sp.GetRequiredService<IStore<LongState>>();

        var bad = await Run(
            () => dispatcher.DispatchAsync(new LongStepAction()),
            () =>
            {
                var last = 0L;
                return () =>
                {
                    var n = store.Value.N;
                    var ok = n >= last && n <= Writers * StepsPerWriter;
                    last = n;
                    return ok;
                };
            });

        Assert.Equal(0, bad);
        Assert.Equal(Writers * StepsPerWriter, store.Value.N);
    }

    [Fact]
    public async Task PaddedInt_ConcurrentReads_AreMonotonic()
    {
        using var sp = Build();
        var dispatcher = sp.GetRequiredService<IDispatcher>();
        var store = sp.GetRequiredService<IStore<PaddedIntState>>();

        var bad = await Run(
            () => dispatcher.DispatchAsync(new PaddedStepAction()),
            () =>
            {
                var last = 0;
                return () =>
                {
                    var n = store.Value.N;
                    var ok = n >= last && n <= Writers * StepsPerWriter;
                    last = n;
                    return ok;
                };
            });

        Assert.Equal(0, bad);
        Assert.Equal(Writers * StepsPerWriter, store.Value.N);
    }

    [Fact]
    public async Task Enum_StateRoundTrips()
    {
        using var sp = Build();
        var dispatcher = sp.GetRequiredService<IDispatcher>();
        var store = sp.GetRequiredService<IStore<ModeState>>();

        Assert.Equal(Mode.Off, store.Value.Mode);
        await dispatcher.DispatchAsync(new ToggleModeAction());
        Assert.Equal(Mode.On, store.Value.Mode);
        await dispatcher.DispatchAsync(new ToggleModeAction());
        Assert.Equal(Mode.Off, store.Value.Mode);
    }

    // Runs the writers and readers together. makeCheck builds one reader's check, which returns
    // false for a bad read. Returns how many bad reads there were.
    private static async Task<long> Run(Func<ValueTask> dispatch, Func<Func<bool>> makeCheck)
    {
        using var start = new Barrier(Writers + Readers);
        var writersLeft = Writers;
        var bad = 0L;
        var reads = 0L;

        var writers = Enumerable.Range(0, Writers).Select(_ => StartLongRunning(() =>
        {
            start.SignalAndWait();
            try
            {
                for (var i = 0; i < StepsPerWriter; i++)
                {
                    dispatch().GetAwaiter().GetResult();
                }
            }
            finally
            {
                Interlocked.Decrement(ref writersLeft);
            }
        }));
        var readers = Enumerable.Range(0, Readers).Select(_ => StartLongRunning(() =>
        {
            var check = makeCheck();
            start.SignalAndWait();
            long localBad = 0, localReads = 0;
            while (Volatile.Read(ref writersLeft) > 0)
            {
                if (!check()) localBad++;
                localReads++;
            }
            Interlocked.Add(ref bad, localBad);
            Interlocked.Add(ref reads, localReads);
        }));

        await Task.WhenAll(writers.Concat(readers).ToArray()).ConfigureAwait(true);
        Assert.True(reads > 0, "readers never ran while writers were active");
        return bad;
    }

    private static Task StartLongRunning(Action body)
        => Task.Factory.StartNew(body, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
}
