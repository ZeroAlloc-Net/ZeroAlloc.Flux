using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace ZeroAlloc.Flux.Generator.Tests;

/// <summary>
/// The generated sources compile together with the consumer's code. Each fixture is a valid
/// Flux program, so any compiler error comes from what the generator emitted.
/// </summary>
public sealed class GeneratedCodeCompilesTests
{
    [Fact]
    public void FanOut_ToFeaturesWithTheSameName_InDifferentNamespaces_Compiles()
    {
        GeneratorAssert.Compiles("""
            using ZeroAlloc.Flux;

            namespace Shared
            {
                public readonly record struct PingAction;
            }

            namespace Left
            {
                [Feature]
                public readonly partial record struct CounterState(int Count);

                public static class Reducers
                {
                    [Reducer]
                    public static CounterState On(CounterState s, Shared.PingAction a) => s with { Count = s.Count + 1 };
                }
            }

            namespace Right
            {
                [Feature]
                public readonly partial record struct CounterState(int Count);

                public static class Reducers
                {
                    [Reducer]
                    public static CounterState On(CounterState s, Shared.PingAction a) => s with { Count = s.Count + 1 };
                }
            }
            """);
    }

    [Fact]
    public void FanOut_ToOneFeature_FromTwoReducerClasses_Compiles()
    {
        // ZFLUX002 only forbids two reducers for one (state, action) within one owning type.
        GeneratorAssert.Compiles("""
            using ZeroAlloc.Flux;
            namespace Sample;

            [Feature]
            public readonly partial record struct CounterState(int Count);

            public readonly record struct PingAction;

            public static class CountReducers
            {
                [Reducer]
                public static CounterState On(CounterState s, PingAction a) => s with { Count = s.Count + 1 };
            }

            public static class DoubleReducers
            {
                [Reducer]
                public static CounterState On(CounterState s, PingAction a) => s with { Count = s.Count * 2 };
            }
            """);
    }

    [Fact]
    public void AtomicValueShapes_NestedGlobalAndSameStateType_Compile()
    {
        // Every atomic shape, a feature nested in a type, one in the global namespace, and two
        // features with the same field type: the emitted Unsafe.As reinterpretations must compile
        // for each. A nint, a char and an enum read as their own primitive.
        GeneratorAssert.Compiles("""
            using ZeroAlloc.Flux;

            public enum Level : short { Low, High }
            public sealed record Box(string Name);
            public readonly record struct StepAction;

            [Feature]
            public readonly partial record struct GlobalState(Level Level);

            namespace App
            {
                public static class Outer
                {
                    [Feature]
                    public readonly partial record struct NestedState(nint Handle);
                }

                [Feature]
                public readonly partial record struct CharState(char C);

                [Feature]
                public readonly partial record struct BoxState(Box? Box);

                [Feature]
                public readonly partial record struct OtherBoxState(Box? Box);

                public static class Reducers
                {
                    [Reducer] public static GlobalState On(GlobalState s, StepAction a) => s;
                    [Reducer] public static Outer.NestedState On(Outer.NestedState s, StepAction a) => s;
                    [Reducer] public static CharState On(CharState s, StepAction a) => s;
                    [Reducer] public static BoxState On(BoxState s, StepAction a) => s;
                    [Reducer] public static OtherBoxState On(OtherBoxState s, StepAction a) => s;
                }
            }
            """);
    }
}
