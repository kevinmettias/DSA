using DSAExperimentation.DataStructures.Sequences;

namespace DSAExperimentation.Tests.DataStructures.Sequences;

// The review's 7.1 refinement: a mutable random-access sequence is a read-only one plus Set. An
// indexed sequence is therefore reachable through the shared read contract, and an algorithm
// written against that half consumes it unchanged.
public sealed partial class MutableRandomAccessSequenceTests
{
    [Fact]
    public void IndexedSequence_ReachesTheSharedReadContract_AndWritesThrough()
    {
        int[] items = [1, 2, 3];
        IMutableRandomAccessSequence<int> sequence = new ArrayIndexedSequence<int>(items);

        Assert.Equal(3, sequence.Length);
        Assert.Equal(2, sequence.Get(1));

        sequence.Set(1, 20);
        Assert.Equal(20, items[1]);
    }

    [Fact]
    public void ReadOnlyAlgorithm_WrittenAgainstTheReadContract_ReadsAMutableWitness()
    {
        IMutableRandomAccessSequence<int> sequence = new ArrayIndexedSequence<int>([1, 2, 3]);

        Assert.Equal(6, Sum(sequence));
    }

    private static int Sum(IRandomAccessSequence<int> sequence)
    {
        var sum = 0;
        for (var index = 0; index < sequence.Length; index++)
        {
            sum += sequence.Get(index);
        }

        return sum;
    }
}
