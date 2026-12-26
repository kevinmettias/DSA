using System.Numerics;
using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Tests.Operations.Semirings;

public sealed class ConvolutionTests
{
    private static readonly int[][] Lists = [[1], [0, 1], [2, -3], [-1, 0, 4], [5, 5, 5, 1]];

    // The value at a point turns the convolution into a product, whatever adds up and joins the entries.
    [Fact]
    public void Of_IsTheProductOfWhatTheListsStandFor()
    {
        AssertKeepsValues<PlusTimes<int>>([-2, 0, 1, 3]);
        AssertKeepsValues<MinPlus<int>>([-2, 0, 1, 3]);
        AssertKeepsValues<CheckedMinPlus<int>>([-2, 0, 1, 3]);
    }

    [Fact]
    public void Of_OverWholeNumbers_AddsUpEveryPairWithTheSameTotal()
    {
        Assert.Equal([3, 10, 8], Convolution.Of<PlusTimes<int>, int>([1, 2], [3, 4]));
        Assert.Equal([1, 2, 3, 4, 5, 6, 5, 4, 3, 2, 1], Convolution.Of<PlusTimes<int>, int>([1, 1, 1, 1, 1, 1], [1, 1, 1, 1, 1, 1]));
        Assert.Equal([0.25, 0.5, 0.25], Convolution.Of<FloatingPlusTimes<double>, double>([0.5, 0.5], [0.5, 0.5]));
    }

    // Two legs of a journey with a cost for each number of stops: the cheapest way for each number in all.
    [Fact]
    public void Of_OverCosts_KeepsTheCheapestPair() =>
        Assert.Equal([9, 5, 6, 4], Convolution.Of<MinPlus<int>, int>([7, 3], [2, 3, 1]));

    [Fact]
    public void Of_AListWithoutEntries_GivesNone()
    {
        Assert.Empty(Convolution.Of<PlusTimes<int>, int>([], [1, 2]));
        Assert.Empty(Convolution.Of<PlusTimes<int>, int>([1, 2], []));
    }

    [Fact]
    public void Lists_FormAMonoid()
    {
        Assert.All(Lists, list =>
        {
            Assert.Equal(list, ConvolutionMonoid<PlusTimes<int>, int>.Combine(list, ConvolutionMonoid<PlusTimes<int>, int>.Identity));
            Assert.Equal(list, ConvolutionMonoid<PlusTimes<int>, int>.Combine(ConvolutionMonoid<PlusTimes<int>, int>.Identity, list));
        });
        Assert.All(from first in Lists from second in Lists from third in Lists select (first, second, third), lists => Assert.Equal(
            ConvolutionMonoid<PlusTimes<int>, int>.Combine(ConvolutionMonoid<PlusTimes<int>, int>.Combine(lists.first, lists.second), lists.third),
            ConvolutionMonoid<PlusTimes<int>, int>.Combine(lists.first, ConvolutionMonoid<PlusTimes<int>, int>.Combine(lists.second, lists.third))));

        // Choosing k of 40 things, one thing after the other.
        var choices = RepeatedCombination.Of<ConvolutionMonoid<PlusTimes<BigInteger>, BigInteger>, BigInteger[]>([1, 1], 40);
        Assert.Equal((41, new BigInteger(137_846_528_820)), (choices.Length, choices[20]));
    }

    private static void AssertKeepsValues<TSemiring>(int[] points)
        where TSemiring : struct, ISemiring<int> =>
        Assert.All(from left in Lists from right in Lists from point in points select (left, right, point), given => Assert.Equal(
            TSemiring.Multiply(HornerRule.Evaluate<TSemiring, int>(given.left, given.point), HornerRule.Evaluate<TSemiring, int>(given.right, given.point)),
            HornerRule.Evaluate<TSemiring, int>(Convolution.Of<TSemiring, int>(given.left, given.right), given.point)));
}
