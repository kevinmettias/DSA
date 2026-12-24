using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class GaugeSpineTests
{
    [Fact]
    public void GaugeSpine_CurvatureIsGaugeInvariant()
    {
        var connection = U1FieldStrength.UniformMagnetic(2.0);
        Assert.Equal(2.0, GaugeSpine.Curvature(connection, 0.2, 0.3), 6);
        Assert.True(GaugeSpine.GaugeShiftPreservesCurvature(
            connection, (_, y) => y, (x, _) => x, 0.2, 0.3));
    }

    // The shift is the gradient of (xy)², whose components are thousands of times the field; the second is no gradient.
    [Fact]
    public void ALargeGaugeShift_PreservesCurvatureOnlyWhenItIsAGradient()
    {
        var connection = U1FieldStrength.UniformMagnetic(1.0);

        Assert.True(GaugeSpine.GaugeShiftPreservesCurvature(
            connection, (x, y) => 2 * x * y * y, (x, y) => 2 * x * x * y, 10, 10));
        Assert.False(GaugeSpine.GaugeShiftPreservesCurvature(
            connection, (x, y) => 2 * x * y * y, (x, y) => 2.001 * x * x * y, 10, 10));
    }
}
