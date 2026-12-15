using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using ZeroAlloc.Flux;
using ZeroAlloc.Flux.Generated;
using Xunit;

namespace ZeroAlloc.Flux.Tests;

public sealed class CancellationTests
{
    [Fact]
    public async Task ACancelledToken_RunsNoReducer_AndCancelsTheDispatch()
    {
        using var sp = BuildProvider();
        var dispatcher = sp.GetRequiredService<IDispatcher>();
        var counter = sp.GetRequiredService<IStore<CounterState>>();
        var badge = sp.GetRequiredService<IStore<BadgeCountState>>();

        var dispatch = dispatcher.DispatchAsync(new IncrementAction(3), new CancellationToken(canceled: true));

        Assert.True(dispatch.IsCanceled);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await dispatch.ConfigureAwait(false));
        Assert.Equal(0, counter.Value.Count);
        Assert.Equal(0, badge.Value.Count);
    }

    [Fact]
    public async Task ATokenThatIsNotCancelled_AppliesEveryMatchingReducer()
    {
        using var sp = BuildProvider();
        using var cts = new CancellationTokenSource();
        var dispatcher = sp.GetRequiredService<IDispatcher>();
        var counter = sp.GetRequiredService<IStore<CounterState>>();
        var badge = sp.GetRequiredService<IStore<BadgeCountState>>();

        await dispatcher.DispatchAsync(new IncrementAction(3), cts.Token);

        Assert.Equal(3, counter.Value.Count);
        Assert.Equal(3, badge.Value.Count);
    }

    [Fact]
    public async Task AnUnknownAction_WithACancelledToken_IsCancelled()
    {
        using var sp = BuildProvider();
        var dispatcher = sp.GetRequiredService<IDispatcher>();

        var dispatch = dispatcher.DispatchAsync(new UnknownAction(), new CancellationToken(canceled: true));

        Assert.True(dispatch.IsCanceled);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await dispatch.ConfigureAwait(false));
    }

    [Fact]
    public async Task TheOverloadWithoutAToken_StillDispatches()
    {
        using var sp = BuildProvider();
        IDispatcher dispatcher = sp.GetRequiredService<IDispatcher>();
        var counter = sp.GetRequiredService<IStore<CounterState>>();

        await dispatcher.DispatchAsync(new IncrementAction(2));

        Assert.Equal(2, counter.Value.Count);
    }

    [Fact]
    public async Task TheInterfaceDefault_PassesNoneToTheTokenOverload()
    {
        IDispatcher dispatcher = new RecordingDispatcher();

        await dispatcher.DispatchAsync(new IncrementAction(1));

        Assert.Equal(CancellationToken.None, ((RecordingDispatcher)dispatcher).Token);
    }

    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        services.AddZeroAllocFlux();
        return services.BuildServiceProvider();
    }

    private readonly record struct UnknownAction;

    /// <summary>Implements only the token overload, as a hand-written dispatcher now must.</summary>
    private sealed class RecordingDispatcher : IDispatcher
    {
        public CancellationToken? Token { get; private set; }

        public ValueTask DispatchAsync<TAction>(TAction action, CancellationToken cancellationToken)
        {
            Token = cancellationToken;
            return ValueTask.CompletedTask;
        }
    }
}
