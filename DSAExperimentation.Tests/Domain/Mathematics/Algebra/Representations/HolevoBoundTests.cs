using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class HolevoBoundTests
{
    private static readonly double Root = 1 / Math.Sqrt(2);

    [Fact]
    public void HolevoBound_IsOneBitForOrthogonalMixAndZeroForIdentical()
    {
        Complex[][] zero = DensityMatrixOperations.PureZero;
        Complex[][] one =
        [
            [Complex.Zero, Complex.Zero],
            [Complex.Zero, Complex.One],
        ];

        Assert.Equal(1.0, HolevoBound.Of([0.5, 0.5], [zero, one]), 12);
        Assert.Equal(0.0, HolevoBound.Of([0.5, 0.5], [zero, zero]), 12);
    }

    // Two pure states with overlap c, equally likely, mix to the eigenvalues (1 ± c)/2. For |0⟩ and |+⟩ that is 0.6009 bits.
    [Fact]
    public void TwoStatesAtFortyFiveDegrees_CarryLessThanABit() =>
        Assert.Equal(0.600876, HolevoBound.Of([0.5, 0.5], [DensityMatrix.FromPure([1, 0]), DensityMatrix.FromPure([Root, Root])]), 6);

    // One qubit of a shared pair, turned in one of four ways, tells two bits; without its partner it tells nothing.
    [Fact]
    public void TheFourBellStates_CarryTwoBitsTogetherAndNoneInEitherHalf()
    {
        Complex[][] states = [[Root, 0, 0, Root], [Root, 0, 0, -Root], [0, Root, Root, 0], [0, Root, -Root, 0]];
        Complex[][][] pairs = [.. states.Select(DensityMatrix.FromPure)];
        double[] equal = [0.25, 0.25, 0.25, 0.25];

        Assert.Equal(2, HolevoBound.Of(equal, pairs), 12);
        Assert.Equal(0, HolevoBound.Of(equal, [.. pairs.Select(pair => DensityMatrix.PartialTrace(pair, [2, 2], [0]))]), 12);
    }

    [Fact]
    public void ProbabilitiesThatDoNotAddUp_AndStatesOfTwoSystems_AreRefused()
    {
        var zero = DensityMatrixOperations.PureZero;

        Assert.Throws<ArgumentException>(() => HolevoBound.Of([0.5, 0.4], [zero, zero]));
        Assert.Throws<ArgumentException>(() => HolevoBound.Of([1.5, -0.5], [zero, zero]));
        Assert.Throws<ArgumentException>(() => HolevoBound.Of([0.5, 0.5], [zero, DensityMatrix.FromPure([1, 0, 0])]));
    }
}
