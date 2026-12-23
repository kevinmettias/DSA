using DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Harmonic;

// The orthonormal DCT-II/DCT-III pair: constant input, energy preservation and round-trip inversion.
public sealed class DiscreteCosineTransformTests
{
    [Fact]
    public void ConstantSignal_HasOnlyTheDcCoefficient()
    {
        double[] signal = [1.0, 1.0, 1.0, 1.0];
        var coefficients = DiscreteCosineTransform.Forward(signal);

        Assert.Equal(2.0, coefficients[0], 12);
        Assert.All(coefficients.Skip(1), value => Assert.Equal(0.0, value, 12));
    }

    [Fact]
    public void Transform_PreservesEnergyAndInvertsOnASequence()
    {
        double[] signal = [1.0, -2.0, 3.0, 0.5, 4.0];
        var coefficients = DiscreteCosineTransform.Forward(signal);
        var restored = DiscreteCosineTransform.Inverse(coefficients);

        Assert.Equal(signal.Sum(value => value * value), coefficients.Sum(value => value * value), 10);

        for (var index = 0; index < signal.Length; index++)
        {
            Assert.Equal(signal[index], restored[index], 10);
        }
    }
}
