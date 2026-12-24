using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.EllipticCurves;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.EllipticCurves;

// E: y² = x³ - x over F_5 has 8 points including infinity; all sums stay on the curve and are
// associative; doubling (2,1) gives the order-2 point (0,0), so 4*(2,1) = infinity.
public sealed class EllipticCurveTests
{
    private static readonly EllipticCurve Curve = new(5, -1, 0);

    [Fact]
    public void CurveOverF5_HasEightPoints()
    {
        var points = Curve.Points();

        Assert.Equal(8, points.Count);
        Assert.Contains(EllipticPoint.Infinity, points);
        Assert.Contains(EllipticPoint.Finite(2, 1), points);
        Assert.Contains(EllipticPoint.Finite(3, 2), points);
        Assert.DoesNotContain(EllipticPoint.Finite(0, 1), points);
        Assert.All(points, point => Assert.True(Curve.IsOnCurve(point)));
    }

    [Fact]
    public void GroupLaw_IsClosedAndAssociativeOnSmallCurve()
    {
        var points = Curve.Points();

        foreach (var first in points)
        {
            foreach (var second in points)
            {
                var sum = Curve.Add(first, second);
                Assert.True(Curve.IsOnCurve(sum));
                Assert.Equal(Curve.Add(first, second), Curve.Add(second, first));
                Assert.Equal(first, Curve.Add(Curve.Add(first, Curve.Negate(second)), second));

                foreach (var third in points)
                {
                    Assert.Equal(
                        Curve.Add(Curve.Add(first, second), third),
                        Curve.Add(first, Curve.Add(second, third)));
                }
            }
        }
    }

    [Fact]
    public void DoublingAndScalarMultiplication_MatchKnownOrders()
    {
        var point = EllipticPoint.Finite(2, 1);

        Assert.Equal(EllipticPoint.Finite(0, 0), Curve.Add(point, point));
        Assert.Equal(EllipticPoint.Infinity, Curve.Multiply(point, 4));
        Assert.Equal(EllipticPoint.Infinity, Curve.Multiply(EllipticPoint.Finite(0, 0), 2));
    }

    // Expected values by exact integer arithmetic: a curve over the largest prime an int holds, through a chosen point.
    [Fact]
    public void GroupLaw_OverAPrimeNearAnIntsLimit_StaysOnTheCurve()
    {
        const int Prime = int.MaxValue;
        const int X = 2_000_000_000;
        const int Y = 1_999_999_999;
        const int A = 2_100_000_000;
        var b = (int)(BigInteger.Remainder((BigInteger)Y * Y - (BigInteger)X * X * X - (BigInteger)A * X, Prime) + Prime);
        var curve = new EllipticCurve(Prime, A, b % Prime);
        var point = EllipticPoint.Finite(X, Y);
        var twice = curve.Add(point, point);

        Assert.True(curve.IsOnCurve(point));
        Assert.True(IsOnCurveExactly(twice));
        Assert.True(IsOnCurveExactly(curve.Add(twice, point)));
        Assert.Equal(curve.Add(twice, twice), curve.Add(curve.Add(twice, point), point));
        Assert.Equal(EllipticPoint.Infinity, curve.Add(point, curve.Negate(point)));

        bool IsOnCurveExactly(EllipticPoint candidate)
            => ((BigInteger)candidate.Y * candidate.Y - (BigInteger)candidate.X * candidate.X * candidate.X - (BigInteger)A * candidate.X - b) % Prime == 0;
    }

    [Fact]
    public void Curve_OverACompositeModulus_IsRefused()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new EllipticCurve(15, 1, 1));

    [Fact]
    public void Curve_ThatWasNeverMade_SaysSo()
    {
        var curve = default(EllipticCurve);

        Assert.Contains("no curve", Assert.Throws<InvalidOperationException>(() => curve.Order()).Message, StringComparison.Ordinal);
        Assert.Throws<InvalidOperationException>(() => curve.IsOnCurve(EllipticPoint.Finite(0, 0)));
        Assert.Throws<InvalidOperationException>(() => curve.Add(EllipticPoint.Finite(0, 0), EllipticPoint.Finite(1, 1)));
    }
}
