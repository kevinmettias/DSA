using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed partial class SpinDecompositionTests
{
    [Fact]
    public void Weights_RunFromMinusTheSpinToTheSpin()
    {
        Assert.Equal([0], SpinDecomposition.Weights(0));
        Assert.Equal([-1, 1], SpinDecomposition.Weights(1));
        Assert.Equal([-4, -2, 0, 2, 4], SpinDecomposition.Weights(4));
        Assert.Throws<ArgumentOutOfRangeException>(() => SpinDecomposition.Weights(-1));
    }

    // The triangle rule: from the difference of the spins to their sum, in whole steps, each once.
    [Fact]
    public void OfProduct_FollowsTheTriangleRule() =>
        Assert.All(Enumerable.Range(0, 8), first => Assert.All(Enumerable.Range(0, 8), second =>
            Assert.Equal(
                Enumerable.Range(0, Math.Min(first, second) + 1).Select(step => Math.Abs(first - second) + (2 * step)),
                SpinDecomposition.OfProduct(first, second))));

    // Three electron spins make one spin 3/2 and two of spin 1/2; whole and half spins may also stand side by side.
    [Fact]
    public void Of_RepeatedAndMixedParts()
    {
        Assert.Empty(SpinDecomposition.Of([]));
        Assert.Equal([1, 1, 3], SpinDecomposition.Of([3, 1, 1, 1, -1, -1, -1, -3]));
        Assert.Equal([0, 0, 1, 2], SpinDecomposition.Of([0, 0, 0, 1, -1, 2, -2]));
    }

    // Not symmetric; a gap below the highest weight; a middle weight rarer than the one above it.
    [Fact]
    public void Of_WeightsOfNoRepresentation_Throws()
    {
        Assert.Throws<ArgumentException>(() => SpinDecomposition.Of([1]));
        Assert.Throws<ArgumentException>(() => SpinDecomposition.Of([2, -2]));
        Assert.Throws<ArgumentException>(() => SpinDecomposition.Of([2, 2, 0, -2, -2]));
    }
}
