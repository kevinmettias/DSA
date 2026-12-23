using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.LinearCode;

public sealed class OfdmTests
{
    [Fact]
    public void Ofdm_RoundTripsSubcarriersThroughFft()
    {
        Complex[] subcarriers = [1, 2 + 1 * Complex.ImaginaryOne, -1, 0.5];
        var samples = Ofdm.Modulate(subcarriers);
        var recovered = Ofdm.Demodulate(samples);

        for (var index = 0; index < subcarriers.Length; index++)
        {
            Assert.True(Complex.Abs(recovered[index] - subcarriers[index]) < 1e-9);
        }
    }
}
