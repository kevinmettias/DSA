using System.Reflection;
using System.Runtime.CompilerServices;

namespace DSAExperimentation.Benchmarks.Tests;

// RetainedSize's reading: a field that alone holds an array frees the array, a field that shares its array with another
// frees nothing, and a struct field frees what the struct points to. Each owner is made in a method of its own, so no
// test frame still holds the array the reading expects to be freed.
[Collection(HeapReadingCollection.Name)]
public sealed partial class RetainedSizeTests
{
    // Small enough to stay off the large-object heap, which the reading compacts only on request.
    private const int Length = 1 << 13;
    private const long ArrayBytes = Length * sizeof(long);

    // An array's header and length, and what the test host's runner, still reporting the parallel tests, allocates
    // mid-reading; the exact check is RetainedSizeLinesTests' climb.
    private const long Slack = 16 * 1_024;

    // More readings than the verb takes: the test host's own threads allocate while these run.
    private const int TestReadings = 9;

    [Fact]
    public void ExclusiveBytes_AnArrayOneFieldHolds_IsTheArraysSize() =>
        Assert.InRange(RetainedSize.ExclusiveBytes(OwnerOfOneArray, Holder.FirstField, TestReadings), ArrayBytes - Slack, ArrayBytes + Slack);

    [Fact]
    public void ExclusiveBytes_AnArrayTwoFieldsShare_IsNothing() =>
        Assert.InRange(RetainedSize.ExclusiveBytes(OwnerOfASharedArray, Holder.FirstField, TestReadings), -Slack, Slack);

    [Fact]
    public void ExclusiveBytes_AStructFieldHoldingAnArray_IsTheArraysSize() =>
        Assert.InRange(RetainedSize.ExclusiveBytes(OwnerOfAStruct, StructHolder.HeldField, TestReadings), ArrayBytes - Slack, ArrayBytes + Slack);

    [Fact]
    public void ExclusiveBytes_NoReading_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => RetainedSize.ExclusiveBytes(OwnerOfOneArray, Holder.FirstField, readings: 0));

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Holder OwnerOfOneArray() => new(new long[Length], []);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Holder OwnerOfASharedArray()
    {
        var shared = new long[Length];

        return new(shared, shared);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static StructHolder OwnerOfAStruct() => new(new ArrayView(new long[Length]));

    // A fixture's own private field, by the name nameof gave it; a missing one is a broken fixture, not a reading.
    private static FieldInfo FieldNamed(Type fixture, string name) =>
        fixture.GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException($"{fixture.Name} has no field {name}.");

    private sealed class Holder(long[] first, long[] second)
    {
        private readonly long[] _first = first;
        private readonly long[] _second = second;

        public static FieldInfo FirstField { get; } = FieldNamed(typeof(Holder), nameof(_first));

        public int Count => _first.Length + _second.Length;
    }

    private readonly record struct ArrayView(long[] Values);

    private sealed class StructHolder(ArrayView held)
    {
        private readonly ArrayView _held = held;

        public static FieldInfo HeldField { get; } = FieldNamed(typeof(StructHolder), nameof(_held));

        public int Count => _held.Values.Length;
    }
}
