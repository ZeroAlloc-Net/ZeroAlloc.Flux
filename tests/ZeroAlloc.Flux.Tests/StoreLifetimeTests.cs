using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using ZeroAlloc.Flux;
using ZeroAlloc.Flux.Generated;
using Xunit;

namespace ZeroAlloc.Flux.Tests;

// The dispatcher resolves its stores lazily and may keep them. That is only equivalent to
// resolving per dispatch when the container hands out the same store every time: Scoped within a
// scope and Singleton always. For Transient every resolve is a new store, so it must stay a
// per-dispatch resolve. A counting factory registered after AddZeroAllocFlux as Transient makes
// every resolve of the store visible: one creation per resolve.
public sealed class StoreLifetimeTests
{
    private static IServiceCollection Services(ServiceLifetime lifetime, Counter counter, ServiceLifetime? storeLifetime = null)
    {
        IServiceCollection services = new ServiceCollection();
        services.AddZeroAllocFlux(lifetime);
        services.Add(new ServiceDescriptor(
            typeof(IStore<CounterState>),
            _ =>
            {
                counter.Created++;
                return new Store_ZeroAlloc_Flux_Tests_CounterState();
            },
            storeLifetime ?? lifetime));
        return services;
    }

    private static void Sync(ValueTask task)
    {
        Assert.True(task.IsCompletedSuccessfully);
    }

    private sealed class Counter
    {
        public int Created;
    }

    [Fact]
    public void Scoped_ResolvesTheStoreOncePerScope_NotPerDispatch()
    {
        var counter = new Counter();
        using var root = Services(ServiceLifetime.Scoped, counter, ServiceLifetime.Transient).BuildServiceProvider();
        using var scope = root.CreateScope();
        var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

        for (var i = 0; i < 5; i++)
        {
            Sync(dispatcher.DispatchAsync(new ResetAction()));
        }

        Assert.Equal(1, counter.Created);
    }

    [Fact]
    public void Scoped_EachScopeUpdatesItsOwnStore()
    {
        var counter = new Counter();
        using var root = Services(ServiceLifetime.Scoped, counter).BuildServiceProvider(validateScopes: true);
        using var a = root.CreateScope();
        using var b = root.CreateScope();

        Sync(a.ServiceProvider.GetRequiredService<IDispatcher>().DispatchAsync(new IncrementAction(5)));
        Sync(a.ServiceProvider.GetRequiredService<IDispatcher>().DispatchAsync(new IncrementAction(5)));
        Sync(b.ServiceProvider.GetRequiredService<IDispatcher>().DispatchAsync(new IncrementAction(1)));

        Assert.Equal(10, a.ServiceProvider.GetRequiredService<IStore<CounterState>>().Value.Count);
        Assert.Equal(1, b.ServiceProvider.GetRequiredService<IStore<CounterState>>().Value.Count);
        Assert.Equal(2, counter.Created);
    }

    [Fact]
    public void Singleton_ResolvesTheStoreOnce()
    {
        var counter = new Counter();
        using var root = Services(ServiceLifetime.Singleton, counter, ServiceLifetime.Transient).BuildServiceProvider();
        var dispatcher = root.GetRequiredService<IDispatcher>();

        for (var i = 0; i < 5; i++)
        {
            Sync(dispatcher.DispatchAsync(new ResetAction()));
        }

        Assert.Equal(1, counter.Created);
    }

    [Fact]
    public void Transient_StillResolvesPerDispatch()
    {
        var counter = new Counter();
        using var root = Services(ServiceLifetime.Transient, counter).BuildServiceProvider();
        var dispatcher = root.GetRequiredService<IDispatcher>();

        for (var i = 0; i < 5; i++)
        {
            Sync(dispatcher.DispatchAsync(new ResetAction()));
        }

        Assert.Equal(5, counter.Created);
    }

    [Fact]
    public void Singleton_FanOut_ResolvesEachStoreOnce()
    {
        var counter = new Counter();
        using var root = Services(ServiceLifetime.Singleton, counter, ServiceLifetime.Transient).BuildServiceProvider();
        var dispatcher = root.GetRequiredService<IDispatcher>();

        for (var i = 0; i < 5; i++)
        {
            Sync(dispatcher.DispatchAsync(new IncrementAction(1)));
        }

        Assert.Equal(1, counter.Created);
        Assert.Equal(5, root.GetRequiredService<IStore<BadgeCountState>>().Value.Count);
    }

    [Theory]
    [InlineData(ServiceLifetime.Scoped)]
    [InlineData(ServiceLifetime.Singleton)]
    [InlineData(ServiceLifetime.Transient)]
    public void DispatcherDescriptor_IsATypeRegistration_ForEveryLifetime(ServiceLifetime lifetime)
    {
        // Consumers inspect and decorate descriptors: ImplementationType must stay set.
        var services = new ServiceCollection();
        services.AddZeroAllocFlux(lifetime);

        var descriptor = Assert.Single(services, d => d.ServiceType == typeof(IDispatcher));

        Assert.NotNull(descriptor.ImplementationType);
        Assert.Null(descriptor.ImplementationFactory);
        Assert.Equal(lifetime, descriptor.Lifetime);
    }
}
