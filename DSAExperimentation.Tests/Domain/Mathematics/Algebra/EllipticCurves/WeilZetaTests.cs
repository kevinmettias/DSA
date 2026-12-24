using System.Numerics;

using DSAExperimentation.Domain.Mathematics.Algebra.EllipticCurves;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.EllipticCurves;

// For E: y² = x³ - x over F_5, #E(F_5)=8, so the Frobenius trace is 5+1-8 = -2 and the Hasse
// bound holds. The Weil recurrence gives #E(F_25)=32 and #E(F_125)=104, with power sums
// s_0=2, s_1=-2, s_2=-6, s_3=22.
public sealed class WeilZetaTests
{
    private static readonly EllipticCurve Curve = new(5, -1, 0);

    [Fact]
    public void FrobeniusTrace_AndHasseBound_MatchKnownCurve()
    {
        Assert.Equal(8, Curve.Order());
        Assert.Equal(-2, EllipticCurveZeta.FrobeniusTrace(Curve));
        Assert.True(EllipticCurveZeta.SatisfiesHasseBound(Curve));
    }

    [Fact]
    public void ExtensionPointCounts_FollowWeilRecurrence()
    {
        Assert.Equal(8, (int)EllipticCurveZeta.PointCountOverExtension(Curve, 1));
        Assert.Equal(32, (int)EllipticCurveZeta.PointCountOverExtension(Curve, 2));
        Assert.Equal(104, (int)EllipticCurveZeta.PointCountOverExtension(Curve, 3));
        Assert.Equal(
            [2, -2, -6, 22],
            EllipticCurveZeta.FrobeniusPowerSums(Curve, 3).Select(value => (int)value));
    }

    // The power sums pass 2^63 near degree 54. The expected values come from the trace of a power of the
    // matrix [t, -p; 1, 0], worked out apart from this code.
    [Theory]
    [InlineData(40, "9094947017729100370214054400")]
    [InlineData(64, "542101086242752217003734355842576753157898240")]
    [InlineData(100, "7888609052210118054117285652827862425595358170808079943878402856336000")]
    public void ExtensionPointCounts_StayExactAtLargeDegrees(int degree, string expected) =>
        Assert.Equal(BigInteger.Parse(expected), EllipticCurveZeta.PointCountOverExtension(Curve, degree));
}
