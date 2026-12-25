using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Rings;

public sealed partial class GcdOperationTests
{
    private const int First = 12;
    private const int Second = 18;
    private const int Third = 8;
    private const int ExpectedGcd = 6;
    private const int ExpectedGcdOfAllThree = 2;
    private const int Seed = 2026;
    private const int Trials = 40;
    private const int LongestSequence = 24;

    private static readonly int[] Factors = [1, 2, 3, 4, 6, 12, 5, 10];

    [Fact]
    public void Identity_IsZero() => Assert.Equal(0, GcdOperation<int>.Identity);

    [Fact]
    public void Combine_IsTheGreatestCommonDivisor() =>
        Assert.Equal(ExpectedGcd, GcdOperation<int>.Combine(First, Second));

    // The identity law a segment tree's "no overlap" branch relies on: folding the identity in
    // changes nothing.
    [Fact]
    public void Combine_WithIdentity_ReturnsTheOtherValue() =>
        Assert.Equal(First, GcdOperation<int>.Combine(GcdOperation<int>.Identity, First));

    // The associativity a segment tree's arbitrary split points rely on.
    [Fact]
    public void Combine_IsAssociative() =>
        Assert.Equal(
            GcdOperation<long>.Combine(GcdOperation<long>.Combine(First, Second), Third),
            GcdOperation<long>.Combine(First, GcdOperation<long>.Combine(Second, Third)));

    [Fact]
    public void Combine_OfThree_IsTheirCommonDivisor() =>
        Assert.Equal(ExpectedGcdOfAllThree, GcdOperation<int>.Combine(GcdOperation<int>.Combine(First, Second), Third));

    // The idempotence the gcd now declares (program S, S8) admits it to the sparse table, whose two
    // overlapping halves count the middle twice: on every range of random non-negative sequences, multiples
    // of small factors so the gcds vary, it answers what the segment tree and a left-to-right fold answer.
    [Fact]
    public void EveryRange_SparseTable_AnswersTheSegmentTreesAndTheFoldsGcd()
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < Trials; trial++)
        {
            var values = Enumerable.Range(0, random.Next(1, LongestSequence + 1))
                .Select(_ => Factors[random.Next(Factors.Length)] * random.Next(0, 4))
                .ToArray();
            var sparse = new SparseTable<int, GcdOperation<int>>(values);
            var segment = new SegmentTree<int, GcdOperation<int>>(values);

            for (var left = 0; left < values.Length; left++)
            {
                for (var right = left; right < values.Length; right++)
                {
                    var folded = values[left..(right + 1)].Aggregate(GcdOperation<int>.Identity, GcdOperation<int>.Combine);

                    Assert.Equal(folded, sparse.Query(left, right));
                    Assert.Equal(folded, segment.Query(left, right));
                }
            }
        }
    }
}
