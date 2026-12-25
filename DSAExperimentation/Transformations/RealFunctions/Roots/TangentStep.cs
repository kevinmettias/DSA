namespace DSAExperimentation.Transformations.RealFunctions.Roots;

// Newton's method kept between two points. Near a simple root a tangent doubles the digits; far from it it may
// point anywhere, so the middle is taken when it points outside, or when the last step did not halve the value.
/// <summary>Where the tangent at the better end crosses 0, and the middle when that does not help.</summary>
/// <param name="slope">The function's derivative.</param>
public readonly struct TangentStep(Func<double, double> slope) : IBracketStep
{
    /// <inheritdoc/>
    public double Choose(in RootBracket bracket)
    {
        var (point, value) = bracket.IsLatestNearer ? (bracket.Latest, bracket.LatestValue) : (bracket.Opposite, bracket.OppositeValue);
        var crossing = point - (value / slope(point));
        var hasGained = bracket.Steps == 0 || Math.Abs(bracket.LatestValue) <= Math.Abs(bracket.ReplacedValue) / 2;

        return hasGained && double.IsFinite(crossing) ? crossing : bracket.Middle;
    }
}
