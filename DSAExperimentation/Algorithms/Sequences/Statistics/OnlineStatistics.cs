namespace DSAExperimentation.Algorithms.Sequences.Statistics;

/// <summary>Boyer-Moore majority vote, Welford variance and quickselect over plain sequences.</summary>
public static class OnlineStatistics
{
    /// <summary>Returns the strict majority element, or null when none exists.</summary>
    /// <param name="values">The sequence.</param>
    /// <returns>The majority value, or null.</returns>
    public static int? Majority(IReadOnlyList<int> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        var candidate = 0;
        var balance = 0;

        foreach (var value in values)
        {
            if (balance == 0)
            {
                candidate = value;
                balance = 1;
            }
            else if (value == candidate)
            {
                balance++;
            }
            else
            {
                balance--;
            }
        }

        if (values.Count == 0)
        {
            return null;
        }

        var count = values.Count(value => value == candidate);
        return count * 2 > values.Count ? candidate : null;
    }

    /// <summary>Computes the population mean and variance by Welford's one-pass recurrence.</summary>
    /// <param name="values">The sequence, nonempty.</param>
    /// <returns>The mean and population variance.</returns>
    public static (double Mean, double Variance) Welford(IReadOnlyList<double> values)
    {
        ArgumentNullException.ThrowIfNull(values);

        if (values.Count == 0)
        {
            throw new ArgumentException("Welford's recurrence needs at least one value.", nameof(values));
        }

        var mean = 0.0;
        var sumSquares = 0.0;

        for (var index = 0; index < values.Count; index++)
        {
            var delta = values[index] - mean;
            mean += delta / (index + 1);
            sumSquares += delta * (values[index] - mean);
        }

        return (mean, sumSquares / values.Count);
    }

    /// <summary>Selects the k-th (zero-based) order statistic in place using deterministic quickselect.</summary>
    /// <param name="values">The values to reorder.</param>
    /// <param name="k">The zero-based rank.</param>
    /// <returns>The k-th smallest value.</returns>
    public static int QuickSelect(int[] values, int k)
    {
        ArgumentNullException.ThrowIfNull(values);

        if (k < 0 || k >= values.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(k));
        }

        var left = 0;
        var right = values.Length - 1;

        while (left <= right)
        {
            var pivot = values[(left + right) / 2];
            var low = left;
            var high = right;

            while (low <= high)
            {
                while (values[low] < pivot)
                {
                    low++;
                }

                while (values[high] > pivot)
                {
                    high--;
                }

                if (low <= high)
                {
                    (values[low], values[high]) = (values[high], values[low]);
                    low++;
                    high--;
                }
            }

            if (k <= high)
            {
                right = high;
            }
            else if (k >= low)
            {
                left = low;
            }
            else
            {
                return values[k];
            }
        }

        return values[k];
    }
}
