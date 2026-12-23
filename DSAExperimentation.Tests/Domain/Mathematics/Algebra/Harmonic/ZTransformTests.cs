using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Harmonic;

public sealed class ZTransformTests
{
    [Fact]
    public void ZTransform_EvaluatesSequencesAndUnitCircleResponse()
    {
        var value = ZTransform.Evaluate([1, 0.5], new Complex(2, 0));
        Assert.Equal(1.25, value.Real, 12);
        Assert.Equal(0, value.Imaginary, 12);

        var dc = ZTransform.FrequencyResponse([1], [1, -0.5], 0);
        Assert.Equal(2, dc.Real, 12);
        var nyquist = ZTransform.FrequencyResponse([1], [1, -0.5], Math.PI);
        Assert.Equal(2.0 / 3.0, nyquist.Real, 12);
    }
}
