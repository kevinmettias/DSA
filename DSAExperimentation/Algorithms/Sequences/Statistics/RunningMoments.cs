namespace DSAExperimentation.Algorithms.Sequences.Statistics;

// The sums of the powers of the distances to the mean, kept up to date as the mean moves (Welford, 1962, for the
// square; Pébay, 2008, for the rest). Two halves of a sequence, taken by two hands, add up to the same as the whole.
/// <summary>The shape of a sequence of numbers seen once: its mean, its spread, how lopsided it is and how heavy its ends.</summary>
public readonly record struct RunningMoments
{
    private readonly double _squares;
    private readonly double _cubes;
    private readonly double _fourths;

    /// <summary>How many numbers were seen.</summary>
    public long Count { get; }

    /// <summary>Their mean, 0 for none.</summary>
    public double Mean { get; }

    /// <summary>The variance of what they were drawn from, over one fewer than their number; not a number for fewer than two.</summary>
    public double SampleVariance => Count > 1 ? _squares / (Count - 1) : double.NaN;

    /// <summary>The mean of the squared distances to the mean; not a number for none.</summary>
    public double Variance => _squares / Count;

    /// <summary>How lopsided they are: 0 when even, above it with a long end upwards; not a number when all are the same.</summary>
    public double Skewness => Math.Sqrt(Count) * _cubes / Math.Pow(_squares, 1.5);

    /// <summary>How heavy the ends are beside a bell curve's, whose is 0; not a number when all are the same.</summary>
    public double ExcessKurtosis => (Count * _fourths / (_squares * _squares)) - 3;

    private RunningMoments(long count, double mean, double squares, double cubes, double fourths) =>
        (Count, Mean, _squares, _cubes, _fourths) = (count, mean, squares, cubes, fourths);

    /// <summary>Sees a number.</summary>
    /// <param name="value">The number.</param>
    /// <returns>The moments with it.</returns>
    public RunningMoments With(double value) => With(new RunningMoments(1, value, 0, 0, 0));

    /// <summary>Sees all that another has seen.</summary>
    /// <param name="other">The other.</param>
    /// <returns>The moments of both together.</returns>
    public RunningMoments With(in RunningMoments other)
    {
        if (Count == 0 || other.Count == 0)
        {
            return Count == 0 ? other : this;
        }

        double count = Count + other.Count;
        var (share, otherShare) = (Count / count, other.Count / count);
        var apart = other.Mean - Mean;
        var square = apart * apart * Count * otherShare;
        var cubes = _cubes + other._cubes + (square * apart * (share - otherShare))
            + (3 * apart * ((share * other._squares) - (otherShare * _squares)));
        var fourths = _fourths + other._fourths
            + (square * apart * apart * ((share * share) - (share * otherShare) + (otherShare * otherShare)))
            + (6 * apart * apart * ((share * share * other._squares) + (otherShare * otherShare * _squares)))
            + (4 * apart * ((share * other._cubes) - (otherShare * _cubes)));

        return new(Count + other.Count, Mean + (apart * otherShare), _squares + other._squares + square, cubes, fourths);
    }
}
