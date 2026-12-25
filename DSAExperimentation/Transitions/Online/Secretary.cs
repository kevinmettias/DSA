namespace DSAExperimentation.Transitions.Online;

/// <summary>Secretary threshold selection against the offline maximum.</summary>
public static class Secretary
{
    /// <summary>The offline best candidate value.</summary>
    /// <param name="values">The candidate values in arrival order.</param>
    /// <returns>The maximum value.</returns>
    public static int OfflineOptimal(IReadOnlyList<int> values) => values.Max();

    /// <summary>Sample-then-pick threshold strategy.</summary>
    /// <param name="values">The candidate values in arrival order.</param>
    /// <param name="sampleSize">How many candidates are only looked at.</param>
    /// <returns>The first later value above the whole sample, or the last value, with which the rule is left if there is none.</returns>
    public static int ThresholdStrategy(IReadOnlyList<int> values, int sampleSize)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentOutOfRangeException.ThrowIfNegative(sampleSize);

        if (values.Count == 0)
        {
            throw new ArgumentException("There is no candidate to select.", nameof(values));
        }

        if (sampleSize >= values.Count)
        {
            return values[^1];
        }

        var threshold = values.Take(sampleSize).DefaultIfEmpty(int.MinValue).Max();

        for (var index = sampleSize; index < values.Count; index++)
        {
            if (values[index] > threshold)
            {
                return values[index];
            }
        }

        return values[^1];
    }
}
