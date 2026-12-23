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
}
