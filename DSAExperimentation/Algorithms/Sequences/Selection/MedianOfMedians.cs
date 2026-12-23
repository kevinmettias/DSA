namespace DSAExperimentation.Algorithms.Sequences.Selection;

/// <summary>Deterministic median-of-medians linear-time order-statistic selection.</summary>
public static class MedianOfMedians
{
    /// <summary>Selects the k-th smallest value (zero-based).</summary>
    /// <param name="values">The input values.</param>
    /// <param name="k">The zero-based rank.</param>
    /// <returns>The k-th smallest value.</returns>
    public static int Select(int[] values, int k)
    {
        ArgumentNullException.ThrowIfNull(values);
        if (k < 0 || k >= values.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(k));
        }

        var copy = (int[])values.Clone();
        return SelectRange(copy, 0, copy.Length - 1, k);
    }

    private static int SelectRange(int[] values, int left, int right, int k)
    {
        while (true)
        {
            if (left == right)
            {
                return values[left];
            }

            var pivot = Pivot(values, left, right);
            var low = left;
            var equal = left;
            var high = right;

            while (equal <= high)
            {
                if (values[equal] < pivot)
                {
                    (values[low], values[equal]) = (values[equal], values[low]);
                    low++;
                    equal++;
                }
                else if (values[equal] > pivot)
                {
                    (values[equal], values[high]) = (values[high], values[equal]);
                    high--;
                }
                else
                {
                    equal++;
                }
            }

            if (k < low)
            {
                right = low - 1;
            }
            else if (k > high)
            {
                left = high + 1;
            }
            else
            {
                return pivot;
            }
        }
    }

    private static int Pivot(int[] values, int left, int right)
    {
        var count = right - left + 1;
        if (count <= 5)
        {
            SortSmall(values, left, right);
            return values[left + (count / 2)];
        }

        var medians = new List<int>();
        for (var start = left; start <= right; start += 5)
        {
            var end = Math.Min(start + 4, right);
            SortSmall(values, start, end);
            medians.Add(values[start + ((end - start) / 2)]);
        }

        return SelectRange([.. medians], 0, medians.Count - 1, medians.Count / 2);
    }

    private static void SortSmall(int[] values, int left, int right)
    {
        for (var index = left + 1; index <= right; index++)
        {
            var current = values[index];
            var cursor = index - 1;
            while (cursor >= left && values[cursor] > current)
            {
                values[cursor + 1] = values[cursor];
                cursor--;
            }

            values[cursor + 1] = current;
        }
    }
}
