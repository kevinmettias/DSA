namespace DSAExperimentation.Algorithms.Sequences.Text;

/// <summary>Byte-pair encoding: iterative most-frequent adjacent token merge training and application.</summary>
public static class BytePairEncoding
{
    /// <summary>Learns the most frequent adjacent token merges over the tokenized corpus.</summary>
    /// <param name="words">The tokenized sequences.</param>
    /// <param name="mergeCount">The number of merges to learn.</param>
    /// <returns>The learned merge pairs in order.</returns>
    public static IReadOnlyList<(string First, string Second)> Train(
        IReadOnlyList<IReadOnlyList<string>> words, int mergeCount)
    {
        ArgumentNullException.ThrowIfNull(words);
        ArgumentOutOfRangeException.ThrowIfNegative(mergeCount);
        var sequences = words.Select(word => word.ToList()).ToList();
        var merges = new List<(string First, string Second)>();

        for (var step = 0; step < mergeCount; step++)
        {
            var counts = new Dictionary<(string, string), int>();
            foreach (var sequence in sequences)
            {
                for (var index = 0; index + 1 < sequence.Count; index++)
                {
                    var pair = (sequence[index], sequence[index + 1]);
                    counts[pair] = counts.GetValueOrDefault(pair) + 1;
                }
            }

            if (counts.Count == 0)
            {
                break;
            }

            var best = counts.OrderByDescending(pair => pair.Value)
                .ThenBy(pair => pair.Key.Item1, StringComparer.Ordinal)
                .ThenBy(pair => pair.Key.Item2, StringComparer.Ordinal)
                .First().Key;
            merges.Add(best);
            sequences = [.. sequences.Select(sequence => ApplyMerge(sequence, best))];
        }

        return merges;
    }

    /// <summary>Applies a learnt merge list to a token sequence.</summary>
    /// <param name="tokens">The input tokens.</param>
    /// <param name="merges">The learned merge pairs.</param>
    /// <returns>The merged tokens.</returns>
    public static IReadOnlyList<string> Encode(
        IReadOnlyList<string> tokens, IReadOnlyList<(string First, string Second)> merges)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        ArgumentNullException.ThrowIfNull(merges);
        var current = tokens.ToList();
        foreach (var merge in merges)
        {
            current = ApplyMerge(current, merge);
        }

        return current;
    }

    private static List<string> ApplyMerge(List<string> tokens, (string First, string Second) merge)
    {
        var result = new List<string>();
        for (var index = 0; index < tokens.Count; index++)
        {
            if (index + 1 < tokens.Count && tokens[index] == merge.First && tokens[index + 1] == merge.Second)
            {
                result.Add(merge.First + merge.Second);
                index++;
            }
            else
            {
                result.Add(tokens[index]);
            }
        }

        return result;
    }
}
