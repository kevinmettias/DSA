namespace DSAExperimentation.Algorithms.Sequences.Statistics;

/// <summary>The value below which a given share of a sample lies.</summary>
public static class SampleQuantile
{
    /// <summary>Reads the value, on a straight line between the two samples nearest the place.</summary>
    /// <param name="samples">The samples, in any order.</param>
    /// <param name="share">The share, from 0 for the least to 1 for the greatest; a half gives the median.</param>
    /// <returns>The value.</returns>
    public static double Of(IEnumerable<double> samples, double share)
    {
        ArgumentNullException.ThrowIfNull(samples);
        double[] ordered = [.. samples.Order()];

        return OfOrdered(ordered, share);
    }

    /// <summary>Reads the value from samples already in order.</summary>
    /// <param name="ordered">The samples, the least first.</param>
    /// <param name="share">The share, from 0 to 1.</param>
    /// <returns>The value.</returns>
    /// <exception cref="ArgumentException">There are no samples.</exception>
    public static double OfOrdered(IReadOnlyList<double> ordered, double share)
    {
        ArgumentNullException.ThrowIfNull(ordered);

        if (ordered.Count == 0 || !(share >= 0 && share <= 1))
        {
            throw new ArgumentException("There must be a sample, and the share lie from 0 to 1.", nameof(ordered));
        }

        var place = share * (ordered.Count - 1);
        var before = (int)place;
        var after = Math.Min(before + 1, ordered.Count - 1);

        return ordered[before] + ((place - before) * (ordered[after] - ordered[before]));
    }
}
