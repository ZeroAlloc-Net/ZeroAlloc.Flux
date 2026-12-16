using System;
using System.Runtime.InteropServices;
using ZeroAlloc.Flux;

// MA0048 — TestFixtures.cs intentionally holds multiple feature/action/reducer types
// so each runtime test can refer to a single coherent fixture set. Suppress file-wide.
#pragma warning disable MA0048

namespace ZeroAlloc.Flux.Tests;

[Feature]
public readonly partial record struct CounterState(int Count);

public readonly record struct IncrementAction(int Amount);
public readonly record struct ResetAction;

public static partial class CounterReducers
{
    [Reducer]
    public static CounterState On(CounterState state, IncrementAction action)
        => state with { Count = state.Count + action.Amount };

    [Reducer]
    public static CounterState On(CounterState state, ResetAction _) => new(0);
}

[Feature]
public readonly partial record struct BadgeCountState(int Count);

public static partial class BadgeReducers
{
    [Reducer]
    public static BadgeCountState On(BadgeCountState state, IncrementAction action)
        => state with { Count = state.Count + action.Amount };
}

[Feature]
public sealed partial record SettingsState(string Theme)
{
    public SettingsState() : this("default") { }
}

public readonly record struct UpdateThemeAction(string NewTheme);

public static partial class SettingsReducers
{
    [Reducer]
    public static SettingsState On(SettingsState state, UpdateThemeAction action)
        => state with { Theme = action.NewTheme };
}

// Record-class feature with a counting reducer, for the concurrent-dispatch tests of the CAS path.
[Feature]
public sealed partial record TallyState(int Count)
{
    public TallyState() : this(0) { }
}

public readonly record struct TallyAction;

public static partial class TallyReducers
{
    [Reducer]
    public static TallyState On(TallyState state, TallyAction _) => new(state.Count + 1);
}

// Struct feature wider than a pointer whose fields always agree, for the torn-read test. The
// runtime copies a struct this size field by field, so an unguarded read can mix two states.
[Feature]
[StructLayout(LayoutKind.Sequential)]
public readonly partial record struct WideState(long A, long B, long C, long D);

public readonly record struct WideStepAction;

public static partial class WideReducers
{
    [Reducer]
    public static WideState On(WideState state, WideStepAction _)
        => new(state.A + 1, state.B + 1, state.C + 1, state.D + 1);
}

// Fast-path shapes of the struct store's Value read: a state that is a single field of a type
// whose reads are atomic, so the generator skips the sequence lock. See StoreEmitter.
[Feature]
public readonly partial record struct AtomicIntState(int N);

public readonly record struct AtomicStepAction;

public static partial class AtomicReducers
{
    [Reducer]
    public static AtomicIntState On(AtomicIntState state, AtomicStepAction _) => new(state.N + 1);
}

public sealed record Payload(long A, long B, long C, long D);

[Feature]
public readonly partial record struct AtomicRefState(Payload? Value);

public readonly record struct RefStepAction;

public static partial class AtomicRefReducers
{
    [Reducer]
    public static AtomicRefState On(AtomicRefState state, RefStepAction _)
        => new(state.Value is { } p ? new Payload(p.A + 1, p.B + 1, p.C + 1, p.D + 1) : new Payload(1, 1, 1, 1));
}

public enum Mode : byte { Off, On }

[Feature]
public readonly partial record struct ModeState(Mode Mode);

public readonly record struct ToggleModeAction;

public static partial class ModeReducers
{
    [Reducer]
    public static ModeState On(ModeState state, ToggleModeAction _)
        => new(state.Mode == Mode.Off ? Mode.On : Mode.Off);
}

// Fallback shapes: eight bytes but two fields, so an eight byte copy can straddle; and a single
// long, which is not atomic on every platform.
[Feature]
[StructLayout(LayoutKind.Sequential)]
public readonly partial record struct PairState(int A, int B);

public readonly record struct PairStepAction;

public static partial class PairReducers
{
    [Reducer]
    public static PairState On(PairState state, PairStepAction _) => new(state.A + 1, state.B + 1);
}

[Feature]
[StructLayout(LayoutKind.Sequential)]
public readonly partial record struct LongState(long N);

public readonly record struct LongStepAction;

public static partial class LongReducers
{
    [Reducer]
    public static LongState On(LongState state, LongStepAction _) => new(state.N + 1);
}

// A single int field, but the struct is larger than the field: the runtime size guard must send
// it down the sequence lock.
[Feature]
[StructLayout(LayoutKind.Sequential, Size = 16)]
public readonly partial record struct PaddedIntState(int N);

public readonly record struct PaddedStepAction;

public static partial class PaddedReducers
{
    [Reducer]
    public static PaddedIntState On(PaddedIntState state, PaddedStepAction _) => new(state.N + 1);
}

// Two features that both handle FaultAction, for the exception behaviour of the fan-out path.
[Feature]
public readonly partial record struct FanFirstState(int Count);

[Feature]
public readonly partial record struct FanSecondState(int Count);

// Mode 0 succeeds, 1 throws InvalidOperationException, 2 throws OperationCanceledException.
// FirstThrows picks which of the two features throws.
public readonly record struct FaultAction(int Mode, bool FirstThrows);

public static partial class FanReducers
{
    [Reducer]
    public static FanFirstState On(FanFirstState state, FaultAction action)
    {
        if (action.FirstThrows) ThrowFor(action.Mode, "first");
        return new(state.Count + 1);
    }

    [Reducer]
    public static FanSecondState On(FanSecondState state, FaultAction action)
    {
        if (!action.FirstThrows) ThrowFor(action.Mode, "second");
        return new(state.Count + 1);
    }

    private static void ThrowFor(int mode, string who)
    {
        if (mode == 1) throw new InvalidOperationException(who);
        if (mode == 2) throw new OperationCanceledException(who);
    }
}

// A class feature and a struct feature that handle the same action, for the mixed fan-out gate.
public readonly record struct MixedAction;

public static partial class MixedCounterReducers
{
    [Reducer]
    public static CounterState On(CounterState state, MixedAction _) => new(state.Count + 1);
}

public static partial class MixedTallyReducers
{
    [Reducer]
    public static TallyState On(TallyState state, MixedAction _) => new(state.Count + 1);
}
