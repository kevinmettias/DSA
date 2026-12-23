using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class FourierTransformCircuitTests
{
[Fact]
    public void FourierTransform_InvertsAndMapsZeroToUniform()
    {
        Complex[] zero = [Complex.One, Complex.Zero, Complex.Zero, Complex.Zero];
        var uniform = FourierTransformCircuit.Apply(zero);
        Assert.All(uniform, value => Assert.Equal(0.5, value.Magnitude, 12));

        Complex[] signal = [new(1, 0), new(2, 1), new(0, 0), new(3, -1)];
        var restored = FourierTransformCircuit.Inverse(FourierTransformCircuit.Apply(signal));
        for (var index = 0; index < signal.Length; index++)
        {
            Assert.Equal(signal[index].Real, restored[index].Real, 10);
            Assert.Equal(signal[index].Imaginary, restored[index].Imaginary, 10);
        }
    }
}
