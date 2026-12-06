using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.DataStructures.Capabilities.RangeQueries;
using DSAExperimentation.DataStructures.Sequences.Aggregates;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Aggregates;

// The review's range-query family, the sparse table: power-of-two blocks and an idempotent monoid.
// The brute-force scan decides every random range, and the table answers through the family's
// shared query contract.
public sealed partial class SparseTableTests
{
    [Fact]
    public void Query_RandomRanges_MatchTheBruteForceMinimum()
    {
        var random = new Random(20261205);
        var values = Enumerable.Range(0, 64).Select(_ => random.Next(-50, 50)).ToArray();
        IRangeQuery<int> table = new SparseTable<int, Minimum<int>>(values);

        for (var sample = 0; sample < 200; sample++)
        {
            var left = random.Next(values.Length);
            var right = random.Next(left, values.Length);
            var expected = int.MaxValue;

            for (var index = left; index <= right; index++)
            {
                expected = Math.Min(expected, values[index]);
            }

            Assert.Equal(expected, table.Query(left, right));
        }
    }

    [Fact]
    public void Query_RandomRanges_MatchTheBruteForceMaximum()
    {
        var random = new Random(7);
        var values = Enumerable.Range(0, 50).Select(_ => random.Next(0, 1_000)).ToArray();
        var table = new SparseTable<int, Maximum<int>>(values);

        for (var sample = 0; sample < 200; sample++)
        {
            var left = random.Next(values.Length);
            var right = random.Next(left, values.Length);
            var expected = int.MinValue;

            for (var index = left; index <= right; index++)
            {
                expected = Math.Max(expected, values[index]);
            }

            Assert.Equal(expected, table.Query(left, right));
        }
    }

    [Fact]
    public void Query_SingleElementAndWholeSequence_Answer()
    {
        var table = new SparseTable<int, Minimum<int>>([4, 9, 2, 7]);

        Assert.Equal(9, table.Query(1, 1));
        Assert.Equal(2, table.Query(0, 3));
        Assert.Equal(4, table.Count);
    }

    [Fact]
    public void Query_OutOfRange_Throws()
    {
        var table = new SparseTable<int, Minimum<int>>([1, 2, 3]);

        Assert.Throws<ArgumentOutOfRangeException>(() => table.Query(2, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => table.Query(0, 3));
    }

    [Fact]
    public void EmptyTable_HasNoElements()
    {
        var table = new SparseTable<int, Minimum<int>>([]);

        Assert.Equal(0, table.Count);
    }
}
