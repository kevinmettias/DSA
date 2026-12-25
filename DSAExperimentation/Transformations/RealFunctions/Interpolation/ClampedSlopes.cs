namespace DSAExperimentation.Transformations.RealFunctions.Interpolation;

/// <summary>The spline with a given slope at either end. With the function's own, its error is of the fourth power of the spacing.</summary>
/// <param name="first">The slope at the first point.</param>
/// <param name="last">The slope at the last point.</param>
public readonly struct ClampedSlopes(double first, double last) : ISlopeRule
{
    /// <inheritdoc/>
    public double[] Choose(ReadOnlySpan<double> places, ReadOnlySpan<double> values) =>
        SplineSlopes.Solve(places, values, (1, 0, first), (1, 0, last));
}
