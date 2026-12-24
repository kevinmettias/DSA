using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class FourierTransformCircuitTests
{
    // Entry (y, x) of the matrix is exp(2 pi i x y / N) / sqrt(N), and the inverse turns the other way. The sizes that are
    // powers of two take the fast transform.
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(6)]
    [InlineData(8)]
    [InlineData(32)]
    public void EachBasisState_GoesToItsColumnOfTheMatrix(int size)
    {
        for (var column = 0; column < size; column++)
        {
            var basis = Enumerable.Range(0, size).Select(index => index == column ? Complex.One : Complex.Zero).ToArray();
            var (forward, inverse) = (FourierTransformCircuit.Apply(basis), FourierTransformCircuit.Inverse(basis));

            for (var row = 0; row < size; row++)
            {
                var angle = 2 * Math.PI * column * row / size;
                Assert.Equal(Math.Cos(angle) / Math.Sqrt(size), forward[row].Real, 12);
                Assert.Equal(Math.Sin(angle) / Math.Sqrt(size), forward[row].Imaginary, 12);
                Assert.Equal(Math.Cos(angle) / Math.Sqrt(size), inverse[row].Real, 12);
                Assert.Equal(-Math.Sin(angle) / Math.Sqrt(size), inverse[row].Imaginary, 12);
            }
        }
    }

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
