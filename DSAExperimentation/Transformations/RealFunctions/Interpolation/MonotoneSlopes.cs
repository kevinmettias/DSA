namespace DSAExperimentation.Transformations.RealFunctions.Interpolation;

// Fritsch and Butland (1984). A spline swings past the points where they turn or jump; this curve never does:
// it is flat at a point where the values turn, and elsewhere no more than three times as steep as either chord,
// which keeps each cubic between its two values. It gives up the smooth bend for that.
/// <summary>Slopes that keep the curve rising where the values rise and falling where they fall.</summary>
public readonly struct MonotoneSlopes : ISlopeRule
{
    private const double SteepestAtAnEnd = 3;

    /// <inheritdoc/>
    public double[] Choose(ReadOnlySpan<double> places, ReadOnlySpan<double> values)
    {
        var count = places.Length;
        var slopes = new double[count];

        if (count == 2)
        {
            slopes[0] = slopes[1] = SplineSlopes.Chord(places, values, 0);
            return slopes;
        }

        for (var index = 1; index < count - 1; index++)
        {
            var (before, after) = (places[index] - places[index - 1], places[index + 1] - places[index]);
            slopes[index] = Between(before, after, SplineSlopes.Chord(places, values, index - 1), SplineSlopes.Chord(places, values, index));
        }

        slopes[0] = AtAnEnd(places[1] - places[0], places[2] - places[1], SplineSlopes.Chord(places, values, 0), SplineSlopes.Chord(places, values, 1));
        slopes[^1] = AtAnEnd(
            places[^1] - places[^2], places[^2] - places[^3], SplineSlopes.Chord(places, values, count - 2), SplineSlopes.Chord(places, values, count - 3));

        return slopes;
    }

    // The harmonic mean of the chords, the one of the narrower piece counting for more.
    private static double Between(double before, double after, double chordBefore, double chordAfter)
    {
        if (!(chordBefore * chordAfter > 0))
        {
            return 0;
        }

        var (weightBefore, weightAfter) = ((2 * after) + before, after + (2 * before));

        return (weightBefore + weightAfter) / ((weightBefore / chordBefore) + (weightAfter / chordAfter));
    }

    // The slope of the parabola through the three points at that end, as far as the curve stays monotonic.
    private static double AtAnEnd(double width, double nextWidth, double chord, double nextChord)
    {
        var slope = ((((2 * width) + nextWidth) * chord) - (width * nextChord)) / (width + nextWidth);

        return slope * chord <= 0 ? 0 : Math.Abs(slope) > SteepestAtAnEnd * Math.Abs(chord) ? SteepestAtAnEnd * chord : slope;
    }
}
