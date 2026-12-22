using DSAExperimentation.Domain.Mathematics.Convexity;

namespace DSAExperimentation.Tests.Domain.Mathematics.Convexity;

// Convexity laws on finite samples: absolute value is convex while negative square is concave, the
// interval set is midpoint-closed, and the finite Legendre-Fenchel conjugate of x^2 at slope 2
// reaches maximum 1 at x=1.
public sealed class ConvexityLawTests
{
    private static readonly double[] Grid = [-2, -1, -0.5, 0, 0.5, 1, 2];

    [Fact]
    public void AbsoluteValue_IsConvexAndNegativeSquareIsNot()
    {
        Assert.True(ConvexityLaw.IsConvex(new AbsoluteValue(), Grid));
        Assert.False(ConvexityLaw.IsConvex(new NegativeSquare(), Grid));
    }

    [Fact]
    public void ClosedInterval_IsMidpointConvex()
    {
        var interval = new ClosedInterval(-2, 2);
        Assert.True(ConvexityLaw.IsConvexSet(interval, Grid));
        Assert.False(interval.Contains(3));
    }

    [Fact]
    public void FenchelConjugate_OfSquareAtSlopeTwo_IsOne()
    {
        var conjugate = ConvexityLaw.FenchelConjugate(new Square(), 2, Grid);
        Assert.Equal(1.0, conjugate, 12);
    }

    private readonly struct AbsoluteValue : IConvexFunction<double>
    {
        public double Evaluate(double point) => Math.Abs(point);
    }

    private readonly struct NegativeSquare : IConvexFunction<double>
    {
        public double Evaluate(double point) => -point * point;
    }

    private readonly struct Square : IConvexFunction<double>
    {
        public double Evaluate(double point) => point * point;
    }

    private readonly struct ClosedInterval(double low, double high) : IConvexSet<double>
    {
        public bool Contains(double point) => point >= low && point <= high;

        public double Midpoint(double left, double right) => (left + right) / 2;
    }
}
