namespace DSAExperimentation.Products.Sequences.Text;

/// <summary>The optimal line-breaking dynamic program for a paragraph of fixed-width words.</summary>
public static class KnuthPlass
{
    /// <summary>
    /// Breaks words into the lines minimizing the sum of squared slack of every line except the last,
    /// which is free to be short. No hyphenation is attempted.
    /// </summary>
    /// <param name="wordWidths">The width of each word, in order.</param>
    /// <param name="lineWidth">The maximum width of a line.</param>
    /// <param name="spaceWidth">The width of one inter-word space.</param>
    /// <returns>The exclusive end index of each line, ending with the word count.</returns>
    public static int[] Break(IReadOnlyList<double> wordWidths, double lineWidth, double spaceWidth)
    {
        ArgumentNullException.ThrowIfNull(wordWidths);
        var count = wordWidths.Count;

        if (count == 0)
        {
            return [];
        }

        foreach (var width in wordWidths)
        {
            if (width > lineWidth)
            {
                throw new ArgumentException("A word is wider than the line.", nameof(wordWidths));
            }
        }

        var prefix = new double[count + 1];

        for (var index = 0; index < count; index++)
        {
            prefix[index + 1] = prefix[index] + wordWidths[index] + spaceWidth;
        }

        var cost = new double[count + 1];
        var previous = new int[count + 1];
        Array.Fill(cost, double.PositiveInfinity);
        cost[0] = 0.0;

        for (var start = 0; start < count; start++)
        {
            if (double.IsPositiveInfinity(cost[start]))
            {
                continue;
            }

            for (var end = start + 1; end <= count; end++)
            {
                var width = prefix[end] - prefix[start] - spaceWidth;

                if (width > lineWidth + 1e-9)
                {
                    break;
                }

                var slack = lineWidth - width;
                var candidate = cost[start] + (end == count ? 0.0 : slack * slack);

                if (candidate < cost[end])
                {
                    cost[end] = candidate;
                    previous[end] = start;
                }
            }
        }

        var lines = new List<int>();
        var cursor = count;

        while (cursor > 0)
        {
            lines.Add(cursor);
            cursor = previous[cursor];
        }

        lines.Reverse();
        return [.. lines];
    }
}
