---
id: performance
title: Performance
sidebar_label: Performance
sidebar_position: 5
---

# Performance

ZeroAlloc.Flux aims for a dispatch path that allocates nothing. This page lists what is measured,
what the numbers hold for, and what still allocates.

## Allocation budgets

Each row is an exact budget asserted by a test with `AllocationGate` from ZeroAlloc.TestHelpers.
The test runs the call 1,000 times and fails if it allocates more than the budget. CI runs these
tests on every pull request.

| Hot path | Budget | Test |
|---|---|---|
| `DispatchAsync` to one record struct feature, no `StateChanged` subscribers | 0 B | `AllocationBudgetTests.DispatchAsync_SyncPath_ZeroAllocation` |
| `DispatchAsync` fanned out to two record struct features, each raising `StateChanged` to a subscriber | 0 B | `AllocationBudgetTests.DispatchAsync_WithStateChangedSubscribers_ZeroAllocation` |
| `IStore<TState>.Value` read of a record struct feature | 0 B | `AllocationBudgetTests.StoreValue_Getter_ZeroAllocation` |
| `DispatchAsync` to one record (class) feature, the new state instance | 24 B | `AllocationBudgetTests.DispatchAsync_ClassFeature_AllocatesExactlyTheNewState` |
| `DispatchAsync` fanned out to a record struct and a record (class) feature, the new state instance | 24 B | `AllocationBudgetTests.DispatchAsync_FanOutToClassAndStructFeature_AllocatesExactlyTheNewClassState` |
| `DispatchAsync` to a store a `FluxComponent` subscribes to, through the component's handler | 0 B | `FluxComponentTests.Dispatch_ToSubscribedComponent_ZeroAllocation` |

The first five are in `tests/ZeroAlloc.Flux.Tests`, the last in `tests/ZeroAlloc.Flux.Blazor.Tests`.
Each test resolves `IDispatcher` and `IStore<TState>` from a container built with
`AddZeroAllocFlux()`, the way an application calls them.

## Speed against hand-written stores

Same-run ratios from `benchmarks/ZeroAlloc.Flux.Benchmarks`, each against a hand-written store doing the same work, with the lowest and highest of three launches in brackets. A ratio above 1 is slower than the hand-written code. Allocations are exact and match the budgets above.

| Scenario | Ratio | Allocated |
|---|---:|---:|
| `DispatchAsync` to one record struct feature, no subscribers | 1.17 (1.17–1.18) | 0 B |
| `DispatchAsync` fanned out to two features, with `StateChanged` subscribers | 1.56 (1.55–1.56) | 0 B |
| `DispatchAsync` to one record class feature | 0.92 (0.78–0.99) | 24 B, same as hand-written |

The record class row is noisy: two launches sit at 0.98 to 0.99 and one at 0.78, so read it as parity.

`IStore<TState>.Value` reads in about 0.45 ns and the plain field read it is compared with in under 0.05 ns. Both are below the timer's resolution, so no ratio is published for the read. There was no run of the code before the change, so these rows show the current cost and not a before and after.

Machine: dedicated laptop, Intel Core i9-12900HK, Windows 11 10.0.26300, .NET SDK 11.0.101 running .NET 10.0.16, BenchmarkDotNet 0.15.8, on AC power in the high performance plan, three launches, not pinned to cores. Command: `dotnet run -c Release --project benchmarks/ZeroAlloc.Flux.Benchmarks -- --filter '*' --launchCount 3`.

## Why dispatch does not allocate

- **The dispatcher is generated.** `DispatchAsync<TAction>` is a chain of `typeof(TAction) == ...`
  checks that the JIT reduces to one direct call. There is no dictionary lookup, no reflection and
  no boxing of the action; `Unsafe.As` passes it on by reference.
- **Reducers are called through cached delegates.** The generated code passes each reducer as a
  `static` lambda, which the compiler creates once and reuses.
- **The store completes synchronously.** The update returns a completed `ValueTask`, so there is no
  async state machine to allocate. When an action fans out to several features, the generated
  dispatcher updates each store in turn in a plain method body and returns a completed task.
- **A record struct feature lives in the store.** The new state is copied into the store's field,
  not boxed or wrapped.

## What still allocates

The budgets above hold for the library's own work. These allocate, and are yours to control:

- **A record class feature** allocates the new state object your reducer returns, on every update.
  Use a `readonly record struct` if updates are frequent.
- **Your reducers and handlers.** A reducer that builds a string or a collection, or a
  `StateChanged` handler that captures variables or does work, allocates as much as that code does.
- **Subscribing.** Adding a `StateChanged` handler, or calling `FluxComponent.Subscribe`, allocates
  once when you subscribe, not per change.
- **Resolving services.** The dispatcher resolves each store from the container the first time it
  needs it and keeps it, so a Scoped or Singleton dispatcher does one lookup per store. A Transient
  registration gives a new store per resolve, so a Transient dispatcher resolves on every dispatch.
  The budgets above use the default Microsoft.Extensions.DependencyInjection container. With a
  different container, measure it.
- **Rendering.** In Blazor, the render that follows a change is the framework's own work.

## Thread safety at no allocation

The stores are safe for concurrent dispatch and reads without allocating:

- A record struct feature is written under a lock. A state that is a single field of a primitive no
  wider than a pointer (`int`, `byte`, `bool`, `char`, `float`, `nint` and so on, or an enum of
  one) or of a reference type is read with one volatile load, which cannot tear. Every other state
  is read through a sequence lock: a read that races a write retries until it copies a whole state.
  Size alone does not qualify a state: two `int` fields are as wide as a pointer, but the runtime
  may copy them as two loads. A single `long`, `ulong`, `double` or `decimal` is not atomic on a
  32-bit platform, so it keeps the sequence lock on every platform. So does a state that sets
  `StructLayout.Pack`, and one whose size differs from its field, for example through
  `StructLayout.Size`.
- A record class feature is swapped with a compare-and-swap, and read as a single reference.

`ConcurrencyTests` in `tests/ZeroAlloc.Flux.Tests` dispatches from eight threads at once and checks
that no update is lost and no read sees a torn state.

## Native AOT

Both packages set `IsAotCompatible`. The generated code uses no reflection and no dynamic code. CI
publishes `samples/ZeroAlloc.Flux.AotSmoke` with `PublishAot=true` and runs the binary, and builds
the Blazor WebAssembly sample, on every build.

## Benchmarks

`benchmarks/ZeroAlloc.Flux.Benchmarks` measures the core hot paths above, and a record (class)
feature, with BenchmarkDotNet and `[MemoryDiagnoser]`. Each category has a hand-written baseline, a
store of a field, a lock and an `Action<T>`, so the ratio column shows the overhead of the library. To run it on your own machine:

```bash
dotnet run -c Release --project benchmarks/ZeroAlloc.Flux.Benchmarks -- --filter '*'
```

Timings depend on the machine, so this page does not quote them. The allocation column is the part
the budgets above guarantee.
