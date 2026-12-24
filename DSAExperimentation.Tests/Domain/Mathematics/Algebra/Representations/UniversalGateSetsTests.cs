using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class UniversalGateSetsTests
{
    private static readonly double Root = 1 / Math.Sqrt(2);

    private static readonly ComplexMatrix2 H = new(new(Root, 0), new(Root, 0), new(Root, 0), new(-Root, 0));
    private static readonly ComplexMatrix2 S = new(Complex.One, Complex.Zero, Complex.Zero, new(0, 1));
    private static readonly ComplexMatrix2 T = new(Complex.One, Complex.Zero, Complex.Zero, new(Root, Root));

    // The rotations of a cube are 24, and the Clifford gates are these. S alone turns by quarters.
    [Fact]
    public void CliffordGates_ReachTwentyFourRotations()
    {
        Assert.Equal(4, UniversalGateSets.ReachableRotations([S], 20));
        Assert.Equal(24, UniversalGateSets.ReachableRotations([H, S], 8));
        Assert.Equal(24, UniversalGateSets.ReachableRotations([H, S], 20));
        Assert.Equal(["H", "S", "T", "CNOT"], UniversalGateSets.CliffordT);
    }

    [Fact]
    public void AddingT_KeepsReachingNewRotations()
    {
        int[] counts = [.. new[] { 4, 8, 12, 14 }.Select(length => UniversalGateSets.ReachableRotations([H, T], length))];

        Assert.Equal(counts.Order(), counts);
        Assert.Equal(counts.Length, counts.Distinct().Count());
        Assert.True(counts[^1] > 4 * 24);
    }

    // A turn by 0.3 about the z axis is no product of H and T. Longer words come closer to it.
    [Fact]
    public void LongerWords_ApproximateATargetBetter()
    {
        Complex[][] target =
        [
            [new(Math.Cos(0.15), -Math.Sin(0.15)), Complex.Zero],
            [Complex.Zero, new(Math.Cos(0.15), Math.Sin(0.15))],
        ];
        double[] errors =
            [.. new[] { 0, 8, 13 }.Select(length => SingleQubitSynthesis.ApproximateCliffordT(target, length).Distance)];

        Assert.Equal(1 - Math.Cos(0.15), errors[0], 12);
        Assert.True(errors[2] < errors[0]);
        Assert.True(errors[1] >= errors[2]);
        Assert.True(errors[2] > 0);
    }

    // Ten turns by a small angle and none are eleven rotations.
    [Theory]
    [InlineData(1e-2)]
    [InlineData(1e-5)]
    [InlineData(1e-7)]
    public void SmallTurns_AreDifferentRotations(double angle)
    {
        var turn = new ComplexMatrix2(
            new(Math.Cos(angle / 2), -Math.Sin(angle / 2)),
            Complex.Zero,
            Complex.Zero,
            new(Math.Cos(angle / 2), Math.Sin(angle / 2)));

        Assert.Equal(11, UniversalGateSets.ReachableRotations([turn], 10));
    }
}
