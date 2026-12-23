using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class StandardModelContentTests
{
    [Fact]
    public void StandardModel_ContentHasAnomalyFreeChargeSum()
    {
        Assert.Equal(0.0, StandardModelContent.FirstGenerationChargeSum(), 12);
        Assert.True(StandardModelContent.GaugeGroupHasFundamentalDimensions());
        Assert.Contains(StandardModelContent.Particles, particle => particle.Name == "up quark" && Math.Abs(particle.ElectricCharge - (2.0 / 3.0)) < 1e-12);
        Assert.Contains(StandardModelContent.Particles, particle => particle.Name == "electron" && particle.ElectricCharge == -1.0);
    }
}
