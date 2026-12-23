using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Harmonic;

public sealed class FastFourierTransformTests
{
    [Fact]
    public void FastFourierTransform_MatchesNaiveDftAndRoundTrips()
    {
        Complex[] input = [1, 2, 0, -1, 3, 0, 2, 1];
        var transformed = FastFourierTransform.Forward(input);
        var inverse = FastFourierTransform.Inverse(transformed);

        for (var frequency = 0; frequency < input.Length; frequency++)
        {
            var naive = Complex.Zero;
            for (var position = 0; position < input.Length; position++)
            {
                var angle = -2 * Math.PI * frequency * position / input.Length;
                naive += input[position] * Complex.FromPolarCoordinates(1, angle);
            }

            Assert.True(Complex.Abs(transformed[frequency] - naive) < 1e-9);
            Assert.True(Complex.Abs(inverse[frequency] - input[frequency]) < 1e-9);
        }

        var delta = FastFourierTransform.ForwardReal([1, 0, 0, 0]);
        Assert.All(delta, value => Assert.Equal(1, value.Real, 12));
        Assert.Equal([0, 1, 3, 5, 3], FastFourierTransform.Convolve([1, 2, 3], [0, 1, 1]).Select(value => Math.Round(value)).ToArray());
    }
}
