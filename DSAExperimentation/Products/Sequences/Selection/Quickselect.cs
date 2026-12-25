namespace DSAExperimentation.Products.Sequences.Selection;

/// <summary>The value at one rank, found by splitting around a pivot and keeping only the side that holds the rank (Hoare, 1961).</summary>
public static class Quickselect
{
    /// <summary>Selects the k-th (zero-based) order statistic in place with the middle value as the pivot.</summary>
    /// <param name="values">The values to reorder.</param>
    /// <param name="k">The zero-based rank.</param>
    /// <returns>The k-th smallest value.</returns>
    public static int Select(int[] values, int k)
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
