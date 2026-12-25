namespace DSAExperimentation.Transformations.RealFunctions.Interpolation;

// Of all curves through the points it bends least, measured by the integral of the squared second derivative
// (Holladay, 1957). At the ends it does not bend at all, which a function that does bend there pays for with an
// error of the square of the spacing instead of the fourth power.
/// <summary>The spline whose ends are free, and so straight.</summary>
public readonly struct NaturalSlopes : ISlopeRule
{
    /// <inheritdoc/>
    public double[] Choose(ReadOnlySpan<double> places, ReadOnlySpan<double> values) =>
        SplineSlopes.Solve(
            places, values, (2, 1, 3 * SplineSlopes.Chord(places, values, 0)), (2, 1, 3 * SplineSlopes.Chord(places, values, places.Length - 2)));
}
