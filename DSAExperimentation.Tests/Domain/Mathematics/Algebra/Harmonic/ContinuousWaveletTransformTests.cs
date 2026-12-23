using DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Harmonic;

public sealed class ContinuousWaveletTransformTests
{
    [Fact]
    public void ContinuousWaveletTransform_PeaksAtAnImpulseCenter()
    {
        double[] signal = [0, 0, 0, 0, 1, 0, 0, 0, 0];
        var center = ContinuousWaveletTransform.MexicanHat(signal, 4, 1);
        var offset = ContinuousWaveletTransform.MexicanHat(signal, 6, 1);

        Assert.True(center > 0.99);
        Assert.True(center > offset);
        Assert.True(ContinuousWaveletTransform.MexicanHat(signal, 4, 2) < center);
    }
}
