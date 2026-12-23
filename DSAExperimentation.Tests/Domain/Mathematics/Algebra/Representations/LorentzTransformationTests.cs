using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class LorentzTransformationTests
{
    [Fact]
    public void LorentzTransformation_LorentzTransformsAndIntervalAreConsistent()
    {
        Assert.Equal(1.25, LorentzTransformation.LorentzFactor(0.6, 1.0), 12);
        Assert.Equal(1.25, LorentzTransformation.DilatedTime(1.0, 0.6, 1.0), 12);
        Assert.Equal(0.8, LorentzTransformation.ContractedLength(1.0, 0.6, 1.0), 12);

        var time = LorentzTransformation.TransformTime(2.0, 1.0, 0.6, 1.0);
        var position = LorentzTransformation.TransformPosition(1.0, 2.0, 0.6, 1.0);
        Assert.Equal(1.75, time, 12);
        Assert.Equal(-0.25, position, 12);
        Assert.Equal(LorentzTransformation.IntervalSquared(2.0, 1.0, 1.0), (time * time) - (position * position), 12);
        Assert.InRange(LorentzTransformation.AddVelocities(0.9, 0.9, 1.0), 0.99, 1.0);
        Assert.Equal(9.0e16, LorentzTransformation.RestEnergy(1.0, 3.0e8), 2);
    }
}
