using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

// Special relativity, general-relativity models and standard-model content.
public sealed class ModernPhysicsTests
{
    [Fact]
    public void SpecialRelativity_LorentzTransformsAndIntervalAreConsistent()
    {
        Assert.Equal(1.25, SpecialRelativity.LorentzFactor(0.6, 1.0), 12);
        Assert.Equal(1.25, SpecialRelativity.DilatedTime(1.0, 0.6, 1.0), 12);
        Assert.Equal(0.8, SpecialRelativity.ContractedLength(1.0, 0.6, 1.0), 12);

        var time = SpecialRelativity.TransformTime(2.0, 1.0, 0.6, 1.0);
        var position = SpecialRelativity.TransformPosition(1.0, 2.0, 0.6, 1.0);
        Assert.Equal(1.75, time, 12);
        Assert.Equal(-0.25, position, 12);
        Assert.Equal(SpecialRelativity.IntervalSquared(2.0, 1.0, 1.0), (time * time) - (position * position), 12);
        Assert.InRange(SpecialRelativity.AddVelocities(0.9, 0.9, 1.0), 0.99, 1.0);
        Assert.Equal(9.0e16, SpecialRelativity.RestEnergy(1.0, 3.0e8), 2);
    }

    [Fact]
    public void GeneralRelativity_SchwarzschildAndDilation()
    {
        Assert.InRange(GeneralRelativityModels.SchwarzschildRadius(5.972e24), 0.0088, 0.0089);
        Assert.Equal(Math.Sqrt(0.5), GeneralRelativityModels.GravitationalTimeDilationFactor(2.0, 1.0), 12);
        Assert.Equal(1.0 / Math.Sqrt(0.5), GeneralRelativityModels.GravitationalRedshift(2.0, 1.0), 12);
        Assert.Throws<ArgumentOutOfRangeException>(() => GeneralRelativityModels.GravitationalTimeDilationFactor(1.0, 1.0));
    }

    [Fact]
    public void StandardModel_ContentHasAnomalyFreeChargeSum()
    {
        Assert.Equal(0.0, StandardModelContent.FirstGenerationChargeSum(), 12);
        Assert.True(StandardModelContent.GaugeGroupHasFundamentalDimensions());
        Assert.Contains(StandardModelContent.Particles, particle => particle.Name == "up quark" && Math.Abs(particle.ElectricCharge - (2.0 / 3.0)) < 1e-12);
        Assert.Contains(StandardModelContent.Particles, particle => particle.Name == "electron" && particle.ElectricCharge == -1.0);
    }
}
