using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class HermitianSpectrumTests
{
    // The matrix with i above and -i below the diagonal of a ring of n sites has the eigenvalues 2 sin(2πk/n).
    [Theory]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(7)]
    public void ACurrentRoundARing_HasTheSinesAsItsSpectrum(int sites)
    {
        Complex[][] ring = [.. Enumerable.Range(0, sites).Select(row => Enumerable.Range(0, sites).Select(column =>
            column == (row + 1) % sites ? Complex.ImaginaryOne : row == (column + 1) % sites ? -Complex.ImaginaryOne : Complex.Zero).ToArray())];
        double[] expected = [.. Enumerable.Range(0, sites).Select(turn => 2 * Math.Sin(2 * Math.PI * turn / sites)).Order()];

        Assert.All(HermitianSpectrum.Of(ring).Zip(expected), pair => Assert.Equal(pair.Second, pair.First, 12));
        Assert.Equal(sites, HermitianSpectrum.Of(ring).Length);
    }

    [Fact]
    public void WhatIsNotHermitian_IsRefused()
    {
        Assert.Throws<ArgumentException>(() => HermitianSpectrum.Of([[Complex.One, Complex.ImaginaryOne], [Complex.ImaginaryOne, Complex.One]]));
        Assert.Throws<ArgumentException>(() => HermitianSpectrum.Of([[Complex.ImaginaryOne]]));
        Assert.Throws<ArgumentException>(() => HermitianSpectrum.Of([[Complex.One, Complex.Zero]]));
    }
}
