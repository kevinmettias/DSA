using DSAExperimentation.Algorithms.Sequences.Sorting;
using DSAExperimentation.DataStructures.Sequences;

namespace DSAExperimentation.Tests.DataStructures.Sequences;

// The mutable random-access laws (IMutableRandomAccessSequence; program S), held by every implementation - the array,
// the dynamic array, the BCL list and the segments - over seeded values long enough to cross several segments: Length
// and Get read the values, a Set is seen by the next Get, a copy of the sequence sees its writes, and merge sort over
// the sequence sorts the values. What a read outside the sequence throws is each representation's own.
public abstract class MutableSequenceContractTests<TSequence>
    where TSequence : struct, IMutableRandomAccessSequence<int>
{
    private const int Seed = 4242;
    private const int Length = 3_000;
    private const int Writes = 500;

    [Fact]
    public void Get_EveryIndex_IsItsValue()
    {
        var values = SeededValues();
        var sequence = Create(values);

        Assert.Equal(Length, sequence.Length);
        Assert.Equal(values, Enumerable.Range(0, Length).Select(sequence.Get));
    }

    [Fact]
    public void Set_SeededWrites_AreSeenByGet()
    {
        var random = new Random(Seed);
        var model = SeededValues();
        var sequence = Create(model);

        for (var write = 0; write < Writes; write++)
        {
            var (index, value) = (random.Next(Length), random.Next());
            sequence.Set(index, value);
            model[index] = value;
        }

        Assert.Equal(model, Enumerable.Range(0, Length).Select(sequence.Get));
    }

    [Fact]
    public void Set_ThroughACopy_IsSeenByTheOriginal()
    {
        var sequence = Create(SeededValues());
        var copy = sequence;
        copy.Set(0, -1);

        Assert.Equal(-1, sequence.Get(0));
    }

    [Fact]
    public void MergeSort_OverTheSequence_SortsTheValues()
    {
        var values = SeededValues();
        var sequence = Create(values);
        MergeSort.Sort<int, TSequence>(sequence);

        Assert.Equal(values.Order(), Enumerable.Range(0, Length).Select(sequence.Get));
    }

    // The implementation under test, holding the values in order.
    protected abstract TSequence Create(int[] values);

    private static int[] SeededValues()
    {
        var random = new Random(Seed);

        return [.. Enumerable.Range(0, Length).Select(_ => random.Next())];
    }
}
