using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class EuclideanInnerProductTests
{
    [Fact]
    public void EuclideanInnerProduct_HoldsCauchySchwarz()
    {
        double[] x = [1, 2, 3];
        double[] y = [4, -1, 2];
        Assert.Equal(8, EuclideanInnerProduct.InnerProduct(x, y), 12);
        Assert.Equal(Math.Sqrt(14), EuclideanInnerProduct.L2Norm(x), 12);
        Assert.True(EuclideanInnerProduct.SatisfiesCauchySchwarz(x, y));
        Assert.False(EuclideanInnerProduct.SatisfiesCauchySchwarz([2, 0], [3, 0], tolerance: -0.5));
    }

    // For parallel vectors the two sides are equal, and rounding grows with them.
    [Fact]
    public void CauchySchwarz_HoldsForLongParallelVectors()
    {
        for (var scale = 1; scale <= 200; scale++)
        {
            double[] vector = [.. Enumerable.Range(1, 5).Select(index => scale * 1e7 / (index + 0.3))];
            Assert.True(EuclideanInnerProduct.SatisfiesCauchySchwarz(vector, [.. vector.Select(value => value * 1.7)]));
        }
    }
}
