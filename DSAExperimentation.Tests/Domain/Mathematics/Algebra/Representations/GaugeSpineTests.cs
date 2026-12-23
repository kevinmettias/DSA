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
}
