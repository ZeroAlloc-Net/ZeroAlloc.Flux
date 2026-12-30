using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using ZeroAlloc.Flux;
using ZeroAlloc.Flux.Generated;
using Xunit;

namespace ZeroAlloc.Flux.Tests;

// What a caller observes when a reducer throws in the multi-feature fan-out: a faulted (or
// canceled) ValueTask, never a synchronous throw, and the features after the throwing one are not
// updated. The fan-out used to be an async method, so this pins that behaviour across the move to
// a synchronous body. The single-feature path throws synchronously, and still does.
public sealed class FanOutBehaviourTests
{
    private static ServiceProvider Build()
    {
        var services = new ServiceCollection();
        services.AddZeroAllocFlux();
        return services.BuildServiceProvider();
    }

    [Fact]
    public async Task FanOut_AllSucceed_UpdatesEveryFeatureAndCompletesSynchronously()
    {
        using var sp = Build();
        var dispatcher = sp.GetRequiredService<IDispatcher>();

        var task = dispatcher.DispatchAsync(new FaultAction(0, FirstThrows: true));

        Assert.True(task.IsCompletedSuccessfully);
        await task;
        Assert.Equal(1, sp.GetRequiredService<IStore<FanFirstState>>().Value.Count);
        Assert.Equal(1, sp.GetRequiredService<IStore<FanSecondState>>().Value.Count);
    }

    [Fact]
    public async Task FanOut_FirstReducerThrows_ReturnsFaultedTask_AndSkipsTheRest()
    {
        using var sp = Build();
        var dispatcher = sp.GetRequiredService<IDispatcher>();

        var task = dispatcher.DispatchAsync(new FaultAction(1, FirstThrows: true));

        Assert.True(task.IsFaulted);
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(async () => await task.ConfigureAwait(false));
        Assert.Equal("first", ex.Message);
        Assert.Equal(0, sp.GetRequiredService<IStore<FanFirstState>>().Value.Count);
        Assert.Equal(0, sp.GetRequiredService<IStore<FanSecondState>>().Value.Count);
    }

    [Fact]
    public async Task FanOut_SecondReducerThrows_ReturnsFaultedTask_AfterTheFirstWasApplied()
    {
        using var sp = Build();
        var dispatcher = sp.GetRequiredService<IDispatcher>();

        var task = dispatcher.DispatchAsync(new FaultAction(1, FirstThrows: false));

        Assert.True(task.IsFaulted);
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(async () => await task.ConfigureAwait(false));
        Assert.Equal("second", ex.Message);
        Assert.Equal(1, sp.GetRequiredService<IStore<FanFirstState>>().Value.Count);
        Assert.Equal(0, sp.GetRequiredService<IStore<FanSecondState>>().Value.Count);
    }

    [Fact]
    public async Task FanOut_ReducerThrowsOperationCanceled_ReturnsCanceledTask()
    {
        using var sp = Build();
        var dispatcher = sp.GetRequiredService<IDispatcher>();

        var task = dispatcher.DispatchAsync(new FaultAction(2, FirstThrows: true));

        Assert.True(task.IsCanceled);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await task.ConfigureAwait(false));
    }

    [Fact]
    public async Task FanOut_StateChangedSubscriberThrows_ReturnsFaultedTask()
    {
        using var sp = Build();
        var dispatcher = sp.GetRequiredService<IDispatcher>();
        sp.GetRequiredService<IStore<FanSecondState>>().StateChanged += _ => throw new InvalidOperationException("subscriber");

        var task = dispatcher.DispatchAsync(new FaultAction(0, FirstThrows: true));

        Assert.True(task.IsFaulted);
        await Assert.ThrowsAsync<InvalidOperationException>(async () => await task.ConfigureAwait(false));
        Assert.Equal(1, sp.GetRequiredService<IStore<FanFirstState>>().Value.Count);
    }

    [Fact]
    public void FanOut_ThrownExceptionKeepsItsOriginalStackFrames()
    {
        using var sp = Build();
        var dispatcher = sp.GetRequiredService<IDispatcher>();

        var task = dispatcher.DispatchAsync(new FaultAction(1, FirstThrows: true));

        var ex = Assert.Throws<InvalidOperationException>(() => task.GetAwaiter().GetResult());
        Assert.Contains("ThrowFor", ex.StackTrace, StringComparison.Ordinal);
    }

    [Fact]
    public void SingleFeature_ReducerThrows_ThrowsSynchronously()
    {
        // TallyAction has one feature. Not changed by the fan-out work, pinned so it stays so.
        using var sp = Build();
        var dispatcher = sp.GetRequiredService<IDispatcher>();
        sp.GetRequiredService<IStore<TallyState>>().StateChanged += _ => throw new InvalidOperationException("subscriber");

        Assert.Throws<InvalidOperationException>(() => dispatcher.DispatchAsync(new TallyAction()));
    }
}
