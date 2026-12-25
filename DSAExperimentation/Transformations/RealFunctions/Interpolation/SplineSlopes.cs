using DSAExperimentation.Transformations.LinearMaps.Factorizations;

namespace DSAExperimentation.Transformations.RealFunctions.Interpolation;

// A spline is the shape a thin strip takes when held at the points: the slopes that let the bend, the second
// derivative, change without a jump. Each slope then meets only its two neighbors, so finding them all costs as
// many steps as there are points. What is asked at the two ends is up to the caller.
internal static class SplineSlopes
{
    // Fills in the equations of the inner points; those of the ends are the first and the last row.
    public static double[] Solve(
        ReadOnlySpan<double> places, ReadOnlySpan<double> values,
        (double Own, double Beside, double Right) first, (double Own, double Beside, double Right) last)
    {
        var count = places.Length;
        var (lower, diagonal, upper, right) = (new double[count - 1], new double[count], new double[count - 1], new double[count]);
        (diagonal[0], upper[0], right[0]) = first;
        (diagonal[^1], lower[^1], right[^1]) = last;

        for (var index = 1; index < count - 1; index++)
        {
            var (before, after) = (places[index] - places[index - 1], places[index + 1] - places[index]);
            (lower[index - 1], diagonal[index], upper[index]) = (after, 2 * (before + after), before);
            right[index] = 3 * ((after * Chord(places, values, index - 1)) + (before * Chord(places, values, index)));
        }

        new TridiagonalFactorization(lower, diagonal, upper).Solve(right, right);

        return right;
    }

    public static double Chord(ReadOnlySpan<double> places, ReadOnlySpan<double> values, int piece) =>
        (values[piece + 1] - values[piece]) / (places[piece + 1] - places[piece]);
}
