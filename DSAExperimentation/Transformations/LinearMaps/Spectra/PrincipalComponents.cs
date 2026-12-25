using DSAExperimentation.Domain.Computing.FloatingPoint;

namespace DSAExperimentation.Transformations.LinearMaps.Spectra;

// Measurements of many things at once vary along some directions far more than along others. The
// directions, at right angles and in order of how much of the variation lies along them, are the axes of the
// samples about their mean (Pearson, 1901), and the singular values of the centered samples give them
// without forming the covariances, whose squaring loses the small ones.
/// <summary>The directions along which samples vary most, and how much they vary along each.</summary>
public sealed class PrincipalComponents
{
    private readonly double[][] _directions;

    /// <summary>The mean of the samples.</summary>
    public IReadOnlyList<double> Mean { get; }

    /// <summary>The variance along each direction, the largest first, over one fewer than the samples.</summary>
    public IReadOnlyList<double> Variances { get; }

    private PrincipalComponents(double[] mean, double[] variances, double[][] directions) => (Mean, Variances, _directions) = (mean, variances, directions);

    /// <summary>Finds the directions of a set of samples.</summary>
    /// <param name="samples">At least two samples, each with the same measurements.</param>
    /// <returns>The directions along which the samples vary, no more than there are measurements.</returns>
    /// <exception cref="ArgumentException">There are fewer than two samples, or they differ in length.</exception>
    public static PrincipalComponents Of(IReadOnlyList<double[]> samples)
    {
        ArgumentNullException.ThrowIfNull(samples);

        if (samples.Count < 2 || samples[0].Length == 0 || samples.Any(sample => sample.Length != samples[0].Length))
        {
            throw new ArgumentException("There must be two samples or more, with the same measurements.", nameof(samples));
        }

        double[] mean = [.. Enumerable.Range(0, samples[0].Length).Select(index => samples.Average(sample => sample[index]))];
        var centered = new double[samples.Count, mean.Length];

        for (var row = 0; row < samples.Count; row++)
        {
            for (var column = 0; column < mean.Length; column++)
            {
                centered[row, column] = samples[row][column] - mean[column];
            }
        }

        // The samples are rounded as they are, far from their mean perhaps, and that alone makes them vary by this much.
        var noise = Binary64.MachineEpsilon * samples.Max(sample => sample.Max(Math.Abs)) * Math.Sqrt(centered.Length);
        var singular = SingularValues.Of(centered);
        var kept = Enumerable.Range(0, singular.Rank).TakeWhile(index => singular.Values[index] > noise).ToArray();

        return new(
            mean,
            [.. kept.Select(index => singular.Values[index] * singular.Values[index] / (samples.Count - 1))],
            [.. kept.Select(index => Vectors.ColumnOf(singular.Right, index))]);
    }

    /// <summary>Copies one direction out.</summary>
    /// <param name="index">Which one, in the order of <see cref="Variances"/>.</param>
    /// <returns>The direction, a vector of length 1; its opposite would do as well.</returns>
    public double[] Direction(int index) => [.. _directions[index]];

    /// <summary>Reads how far a sample is from the mean along the first directions.</summary>
    /// <param name="sample">The sample.</param>
    /// <param name="count">How many directions, at most all.</param>
    /// <returns>The sample's coordinates.</returns>
    public double[] Project(double[] sample, int count)
    {
        ArgumentNullException.ThrowIfNull(sample);
        ArgumentOutOfRangeException.ThrowIfNotEqual(sample.Length, Mean.Count, nameof(sample));
        double[] centered = [.. sample.Zip(Mean, (value, mean) => value - mean)];

        return [.. _directions.Take(count).Select(direction => Vectors.Dot(direction, centered))];
    }

    /// <summary>Builds the sample with given coordinates and none along the other directions.</summary>
    /// <param name="coordinates">Coordinates as <see cref="Project"/> gives them.</param>
    /// <returns>Of the samples with only so many directions to vary in, the nearest to the one projected.</returns>
    public double[] Rebuild(IReadOnlyList<double> coordinates)
    {
        ArgumentNullException.ThrowIfNull(coordinates);
        double[] sample = [.. Mean];

        for (var index = 0; index < coordinates.Count; index++)
        {
            Vectors.AddMultiple(sample, coordinates[index], _directions[index]);
        }

        return sample;
    }
}
