using System.Threading;
using System.Threading.Tasks;

namespace ZeroAlloc.Flux;

/// <summary>
/// Dispatches an action to all features whose reducers match the action type. The generator
/// emits a single implementation that fans out to each matching feature's <see cref="IStore{TState}"/>
/// in declaration order, awaiting each <see cref="IStore{TState}.StateChanged"/> handler.
/// </summary>
public interface IDispatcher
{
    /// <summary>
    /// Routes <paramref name="action"/> to every <see cref="FeatureAttribute"/>-decorated feature
    /// whose <see cref="ReducerAttribute"/>-decorated method signature matches
    /// <typeparamref name="TAction"/>. Same as <see cref="DispatchAsync{TAction}(TAction, CancellationToken)"/>
    /// with <see cref="CancellationToken.None"/>.
    /// </summary>
    /// <typeparam name="TAction">The action type. Plain record struct / record class — no marker
    /// interface required. The generator discovers it from reducer signatures.</typeparam>
    /// <param name="action">The action instance. Passed to each matching reducer.</param>
    /// <returns>
    /// A <see cref="ValueTask"/> completing when every store's <see cref="IStore{TState}.StateChanged"/>
    /// handler chain has finished. Completes synchronously when no handler suspends — zero allocation
    /// on the hot path.
    /// </returns>
    ValueTask DispatchAsync<TAction>(TAction action) => DispatchAsync(action, CancellationToken.None);

    /// <summary>
    /// Routes <paramref name="action"/> to every <see cref="FeatureAttribute"/>-decorated feature
    /// whose <see cref="ReducerAttribute"/>-decorated method signature matches
    /// <typeparamref name="TAction"/>, unless <paramref name="cancellationToken"/> is already cancelled.
    /// </summary>
    /// <typeparam name="TAction">The action type. Plain record struct / record class — no marker
    /// interface required. The generator discovers it from reducer signatures.</typeparam>
    /// <param name="action">The action instance. Passed to each matching reducer.</param>
    /// <param name="cancellationToken">
    /// Checked once, before any reducer runs. When it is already cancelled, no reducer runs and the
    /// returned <see cref="ValueTask"/> is cancelled. Cancellation does not interrupt a dispatch that
    /// has started: after the check, every matching reducer runs. A <see cref="IStore{TState}.StateChanged"/>
    /// subscriber that throws still stops the dispatch, with the stores before it already updated.
    /// </param>
    /// <returns>
    /// A <see cref="ValueTask"/> completing when every store's <see cref="IStore{TState}.StateChanged"/>
    /// handler chain has finished. Completes synchronously when no handler suspends — zero allocation
    /// on the hot path.
    /// </returns>
    ValueTask DispatchAsync<TAction>(TAction action, CancellationToken cancellationToken);
}
