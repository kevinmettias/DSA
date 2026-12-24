using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Harmonic;

public sealed partial class ExponentialSumTests
{
    [Theory]
    [InlineData(0, 2, 2, 0)]
    [InlineData(0.25, 2, 0, 2)]
    [InlineData(0.5, 2, -2, 0)]
    [InlineData(-0.25, 2, 0, -2)]
    [InlineData(1.25, 2, 0, 2)]
    public void Of_OneTerm_IsItsWeightTurnedByItsPhase(double turns, double weight, double real, double imaginary) =>
        AssertClose(new(real, imaginary), ExponentialSum.Of([(turns, weight)]));

    [Theory]
    [InlineData(2)]
    [InlineData(5)]
    [InlineData(12)]
    public void Of_EveryRootOfUnity_CancelsAndWithOneMissingLeavesItsNegative(int order)
    {
        (double, double)[] roots = [.. Enumerable.Range(0, order).Select(index => ((double)index / order, 1.0))];

        AssertClose(Complex.Zero, ExponentialSum.Of(roots));
        AssertClose(-Complex.One, ExponentialSum.Of(roots[1..]));
    }

    [Fact]
    public void Of_NoTerms_IsZero() => Assert.Equal(Complex.Zero, ExponentialSum.Of([]));

    private static void AssertClose(Complex expected, Complex actual) => Assert.True((expected - actual).Magnitude < 1e-12, $"{expected} against {actual}");
}
