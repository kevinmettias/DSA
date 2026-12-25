using DSAExperimentation.Transformations.RealFunctions.Roots;

namespace DSAExperimentation.Tests.Transformations.RealFunctions.Roots;

public sealed class RootBracketTests
{
    private static readonly RootBracket Bracket = new(5, -0.5, 1, 2, 9, -4, FirstWidth: 8, Resolution: 0.1, Steps: 1);

    [Fact]
    public void Holds_IsTrueBetweenTheEndsOnly()
    {
        Assert.True(Bracket.Holds(3));
        Assert.False(Bracket.Holds(5));
        Assert.False(Bracket.Holds(1));
        Assert.False(Bracket.Holds(9));
        Assert.Equal((4, 3, true), (Bracket.Width, Bracket.Middle, Bracket.IsLatestNearer));
    }

    // The three points lie on x = 3 + y + y²/10, so where y is 0, x is 3.
    [Fact]
    public void Choose_ByTheParabolaIsExactForAnInverseParabola()
    {
        static double PlaceOf(double value) => 3 + value + (0.1 * value * value);

        var bracket = new RootBracket(PlaceOf(-0.5), -0.5, PlaceOf(1), 1, PlaceOf(-1), -1, 2, 0.01, 1);

        Assert.Equal(3, default(InverseQuadraticStep).Choose(bracket), 12);
        Assert.Equal(bracket.Middle, default(MiddleStep).Choose(bracket));
    }
}
