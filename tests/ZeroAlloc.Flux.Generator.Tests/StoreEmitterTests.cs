using System;
using System.Linq;
using Xunit;

using ZeroAlloc.TestHelpers;

namespace ZeroAlloc.Flux.Generator.Tests;

/// <summary>
/// Snapshot tests for <see cref="StoreEmitter"/>. Each test compiles a fixture source,
/// runs the generator pipeline through <see cref="Discovery"/>, then verifies the emitted
/// store source against a <c>.verified.txt</c> snapshot under <c>Snapshots/</c>.
/// </summary>
public sealed class StoreEmitterTests
{
    [Fact]
    public void StructFeature_DefaultInit_SnapshotMatches()
    {
        const string source = """
            using ZeroAlloc.Flux;
            namespace Sample;

            [Feature]
            public readonly partial record struct CounterState(int Count);
            """;

        VerifyEmit(source);
    }

    [Fact]
    public void ClassFeature_DefaultInit_SnapshotMatches()
    {
        const string source = """
            using ZeroAlloc.Flux;
            namespace Sample;

            [Feature]
            public sealed partial record CounterState(int Count)
            {
                public CounterState() : this(0) { }
            }
            """;

        VerifyEmit(source);
    }

    [Fact]
    public void StructFeature_InitialStateFactory_SnapshotMatches()
    {
        const string source = """
            using System;
            using ZeroAlloc.Flux;
            namespace Sample;

            [Feature(InitialState = nameof(Init))]
            public partial record struct ConfiguredState(int Count)
            {
                public static ConfiguredState Init(IServiceProvider sp) => new(0);
            }
            """;

        VerifyEmit(source);
    }

    [Fact]
    public void StructFeature_TwoIntFields_SequenceLock_SnapshotMatches()
    {
        // Eight bytes, but two fields: it can straddle, so it keeps the sequence lock.
        const string source = """
            using ZeroAlloc.Flux;
            namespace Sample;

            [Feature]
            public readonly partial record struct PairState(int A, int B);
            """;

        VerifyEmit(source);
    }

    [Fact]
    public void StructFeature_SingleReferenceField_AtomicValue_SnapshotMatches()
    {
        const string source = """
            using ZeroAlloc.Flux;
            namespace Sample;

            public sealed record Payload(int A);

            [Feature]
            public readonly partial record struct HolderState(Payload? Payload);
            """;

        VerifyEmit(source);
    }

    // Which states may skip the sequence lock. Only one field of a type whose reads are atomic on
    // every supported platform, or one reference. A size at most a pointer is not enough: two ints
    // are eight bytes but can straddle. A long or a double is not atomic on a 32-bit platform.
    [Theory]
    [InlineData("int", "int")]
    [InlineData("uint", "uint")]
    [InlineData("short", "short")]
    [InlineData("ushort", "ushort")]
    [InlineData("byte", "byte")]
    [InlineData("sbyte", "sbyte")]
    [InlineData("bool", "bool")]
    [InlineData("char", "ushort")]
    [InlineData("float", "float")]
    [InlineData("nint", "nint")]
    [InlineData("nuint", "nuint")]
    [InlineData("string", "object")]
    [InlineData("object", "object")]
    [InlineData("int[]", "object")]
    [InlineData("System.Action", "object")]
    [InlineData("System.IDisposable", "object")]
    [InlineData("Sample.Mode", "byte")]
    [InlineData("Sample.Wide", "int")]
    [InlineData("long", null)]
    [InlineData("ulong", null)]
    [InlineData("double", null)]
    [InlineData("decimal", null)]
    [InlineData("int?", null)]
    [InlineData("System.DateTime", null)]
    [InlineData("System.Guid", null)]
    [InlineData("Sample.Inner", null)]
    public void StructFeature_SingleField_AtomicValueType(string fieldType, string? expected)
    {
        var source = $$"""
            using ZeroAlloc.Flux;
            namespace Sample;

            public enum Mode : byte { A }
            public enum Wide : int { A }
            public readonly record struct Inner(int X);

            [Feature]
            public readonly partial record struct S({{fieldType}} Field);
            """;

        var (features, _, _) = Discovery.Run(source);

        Assert.Equal(expected, features.Single().AtomicValueType, StringComparer.Ordinal);
    }

    [Theory]
    [InlineData("int A, int B")]
    [InlineData("object A, object B")]
    [InlineData("int A, object B")]
    [InlineData("long A, long B, long C, long D")]
    public void StructFeature_SeveralFields_KeepSequenceLock(string parameters)
    {
        var source = $$"""
            using ZeroAlloc.Flux;
            namespace Sample;

            [Feature]
            public readonly partial record struct S({{parameters}});
            """;

        var (features, _, _) = Discovery.Run(source);

        Assert.Null(features.Single().AtomicValueType);
    }

    [Fact]
    public void StructFeature_ExtraFieldInAnotherPartDeclaration_KeepSequenceLock()
    {
        const string source = """
            using ZeroAlloc.Flux;
            namespace Sample;

            [Feature]
            public partial record struct S(int A);

            public partial record struct S
            {
                private int _extra;
            }
            """;

        var (features, _, _) = Discovery.Run(source);

        Assert.Null(features.Single().AtomicValueType);
    }

    // A packed struct has a smaller alignment than its field, so the field can sit at an address
    // that is not a multiple of its width, and a read of it is then not atomic.
    [Theory]
    [InlineData("Pack = 1", "int")]
    [InlineData("Pack = 2", "nint")]
    [InlineData("Pack = 1", "object")]
    [InlineData("Pack = 8", "int")]
    public void StructFeature_Packed_KeepsSequenceLock(string pack, string fieldType)
    {
        var source = $$"""
            using System.Runtime.InteropServices;
            using ZeroAlloc.Flux;
            namespace Sample;

            [Feature]
            [StructLayout(LayoutKind.Sequential, {{pack}})]
            public readonly partial record struct S({{fieldType}} Field);
            """;

        var (features, _, _) = Discovery.Run(source);

        Assert.Null(features.Single().AtomicValueType);
    }

    [Fact]
    public void StructFeature_SequentialLayoutWithoutPack_KeepsTheFastPath()
    {
        const string source = """
            using System.Runtime.InteropServices;
            using ZeroAlloc.Flux;
            namespace Sample;

            [Feature]
            [StructLayout(LayoutKind.Sequential)]
            public readonly partial record struct S(int Field);
            """;

        var (features, _, _) = Discovery.Run(source);

        Assert.Equal("int", features.Single().AtomicValueType, StringComparer.Ordinal);
    }

    [Fact]
    public void StructFeature_StaticFields_AreIgnored()
    {
        const string source = """
            using ZeroAlloc.Flux;
            namespace Sample;

            [Feature]
            public partial record struct S(int A)
            {
                private static long _cache;
                public const int Max = 3;
            }
            """;

        var (features, _, _) = Discovery.Run(source);

        Assert.Equal("int", features.Single().AtomicValueType, StringComparer.Ordinal);
    }

    [Fact]
    public void ClassFeature_HasNoAtomicValueType()
    {
        const string source = """
            using ZeroAlloc.Flux;
            namespace Sample;

            [Feature]
            public sealed partial record C(int A)
            {
                public C() : this(0) { }
            }
            """;

        var (features, _, _) = Discovery.Run(source);

        Assert.Null(features.Single().AtomicValueType);
    }

    private static void VerifyEmit(string source)
    {
        var (features, _, _) = Discovery.Run(source);
        var feature = features[0];
        var emitted = StoreEmitter.Emit(feature);
        GeneratorSnapshot.VerifyText(emitted, "txt");
    }
}
