using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class SchwarzschildGeometryTests
{
    [Fact]
    public void SpacetimeLaws_SchwarzschildAndDilation()
    {
        Assert.InRange(SchwarzschildGeometry.SchwarzschildRadius(5.972e24), 0.0088, 0.0089);
        Assert.Equal(Math.Sqrt(0.5), SchwarzschildGeometry.GravitationalTimeDilationFactor(2.0, 1.0), 12);
        Assert.Equal(1.0 / Math.Sqrt(0.5), SchwarzschildGeometry.GravitationalRedshift(2.0, 1.0), 12);
        Assert.Throws<ArgumentOutOfRangeException>(() => SchwarzschildGeometry.GravitationalTimeDilationFactor(1.0, 1.0));
    }
}
