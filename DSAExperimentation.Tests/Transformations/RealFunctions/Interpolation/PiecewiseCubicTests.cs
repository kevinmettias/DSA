using DSAExperimentation.Transformations.RealFunctions.Interpolation;

namespace DSAExperimentation.Tests.Transformations.RealFunctions.Interpolation;

public sealed class PiecewiseCubicTests
{
    private static readonly double[] Places = [1, 2, 3];
    private static readonly double[] Values = [2, 3, 5];

    // Burden and Faires, Numerical Analysis, section 3.5: the natural spline through (1, 2), (2, 3), (3, 5), and the one
    // clamped to the slopes 2 and 1.
    [Theory]
    [InlineData(1.5)]
    [InlineData(1.9)]
    [InlineData(2.0)]
    [InlineData(2.25)]
    public void Through_GivesTheTextbooksSplines(double at)
    {
        var (first, second) = (at - 1, at - 2);
        var natural = at <= 2 ? 2 + (0.75 * first) + (0.25 * Math.Pow(first, 3)) : 3 + (1.5 * second) + (0.75 * second * second) - (0.25 * Math.Pow(second, 3));
        var clamped = at <= 2
            ? 2 + (2 * first) - (2.5 * first * first) + (1.5 * Math.Pow(first, 3))
            : 3 + (1.5 * second) + (2 * second * second) - (1.5 * Math.Pow(second, 3));

        Assert.Equal(natural, PiecewiseCubic.Through(Places, Values, default(NaturalSlopes)).Evaluate(at), 13);
        Assert.Equal(clamped, PiecewiseCubic.Through(Places, Values, new ClampedSlopes(2, 1)).Evaluate(at), 13);
    }

    // Halving the spacing divides the error by 16 when the slopes at the ends are the function's own. Where the ends are
    // left free but the function bends there, by 4 only.
    [Fact]
    public void Evaluate_ConvergesAsTheEndsAllow()
    {
        static double ErrorOf<TSlopes>(TSlopes slopes, int pieces)
            where TSlopes : struct, ISlopeRule
        {
            double[] places = [.. Enumerable.Range(0, pieces + 1).Select(index => (double)index / pieces)];
            var curve = PiecewiseCubic.Through(places, [.. places.Select(Math.Exp)], slopes);
            return Enumerable.Range(0, 1001).Select(index => index / 1000.0).Max(at => Math.Abs(Math.Exp(at) - curve.Evaluate(at)));
        }

        Assert.InRange(ErrorOf(new ClampedSlopes(1, Math.E), 20) / ErrorOf(new ClampedSlopes(1, Math.E), 40), 14.5, 17.5);
        Assert.InRange(ErrorOf(default(NaturalSlopes), 20) / ErrorOf(default(NaturalSlopes), 40), 3.5, 4.5);
    }

    // A step: the spline swings past it on both sides, the monotone curve never.
    [Fact]
    public void Through_MonotoneSlopesNeverPassesTheValues()
    {
        double[] places = [0, 1, 2, 3, 4.5, 5, 7];
        double[] values = [0, 0, 0.1, 5, 5.2, 5.2, 5.2];
        var monotone = PiecewiseCubic.Through(places, values, default(MonotoneSlopes));
        var spline = PiecewiseCubic.Through(places, values, default(NaturalSlopes));
        var seen = Enumerable.Range(0, 701).Select(index => index / 100.0).ToArray();

        Assert.All(seen.Zip(seen.Skip(1)), pair => Assert.True(monotone.Evaluate(pair.Second) >= monotone.Evaluate(pair.First) - 1e-12));
        Assert.Contains(seen, at => spline.Evaluate(at) is < -0.05 or > 5.25);
        Assert.All(places.Zip(values), point => Assert.Equal(point.Second, monotone.Evaluate(point.First), 12));
    }

    // By hand: chords 1, 1/2 and -2 over widths 1, 2, 1. Inside, the harmonic mean with weights 5 and 4 gives 9/13, and 0
    // where the values turn; the parabola through the first three points starts with 7/6.
    [Fact]
    public void Choose_MonotoneSlopesWorkedByHand()
    {
        var slopes = default(MonotoneSlopes).Choose([0, 1, 3, 4], [0, 1, 2, 0]);

        Assert.Equal(7.0 / 6, slopes[0], 13);
        Assert.Equal(9.0 / 13, slopes[1], 13);
        Assert.Equal(0, slopes[2]);
        Assert.Equal(-17.0 / 6, slopes[3], 13);
        Assert.Equal([2.0, 2.0], default(MonotoneSlopes).Choose([0, 1], [0, 2]));
    }

    [Fact]
    public void Integral_AndSlopeAreThoseOfTheCubic()
    {
        // The curve is one cubic, x³ - x, cut in three.
        double[] places = [-1, 0, 0.5, 2];
        var curve = new PiecewiseCubic(places, [.. places.Select(at => (at * at * at) - at)], [.. places.Select(at => (3 * at * at) - 1)]);

        Assert.Equal((-1, 2), (curve.Low, curve.High));
        Assert.Equal(2.25, curve.Integral(-1, 2), 13);
        Assert.Equal(-2.25, curve.Integral(2, -1), 13);
        Assert.Equal((0.0081 / 4) - (0.09 / 2) - ((0.0016 / 4) - (0.04 / 2)), curve.Integral(0.2, 0.3), 13);
        Assert.Equal((3 * 0.49) - 1, curve.Slope(0.7), 13);
        Assert.Equal(24, curve.Evaluate(3), 12);
        Assert.Equal(-6, curve.Evaluate(-2), 12);
    }

    [Fact]
    public void Through_RefusesPlacesOutOfOrder()
    {
        Assert.Throws<ArgumentException>(() => PiecewiseCubic.Through([1, 1], [2, 3], default(NaturalSlopes)));
        Assert.Throws<ArgumentException>(() => PiecewiseCubic.Through([1], [2], default(NaturalSlopes)));
        Assert.Throws<ArgumentException>(() => PiecewiseCubic.Through([1, 2], [2], default(NaturalSlopes)));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PiecewiseCubic([1, 2], [2, 3], [1]));
    }
}
