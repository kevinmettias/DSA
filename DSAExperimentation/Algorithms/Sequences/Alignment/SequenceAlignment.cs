namespace DSAExperimentation.Algorithms.Sequences.Alignment;

// Needleman-Wunsch global alignment (match +1, mismatch -1, gap -1) and Hirschberg's linear-space
// divide-and-conquer reconstruction that returns the same score; matrix-chain multiplication DP.
/// <summary>An alignment score and its two gapped aligned strings.</summary>
/// <param name="Score">The optimal alignment score.</param>
/// <param name="First">The gapped first string.</param>
/// <param name="Second">The gapped second string.</param>
public readonly record struct AlignmentResult(int Score, string First, string Second);

/// <summary>Needleman-Wunsch, Hirschberg and matrix-chain dynamic programs.</summary>
public static class SequenceAlignment
{
    /// <summary>Needleman-Wunsch alignment score with match +1, mismatch -1 and gap -1.</summary>
    /// <param name="first">The first string.</param>
    /// <param name="second">The second string.</param>
    /// <returns>The optimal alignment score.</returns>
    public static int NeedlemanWunsch(string first, string second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        var previous = new int[second.Length + 1];

        for (var column = 0; column <= second.Length; column++)
        {
            previous[column] = -column;
        }

        for (var row = 1; row <= first.Length; row++)
        {
            var current = new int[second.Length + 1];
            current[0] = -row;

            for (var column = 1; column <= second.Length; column++)
            {
                var diagonal = previous[column - 1] + (first[row - 1] == second[column - 1] ? 1 : -1);
                current[column] = Math.Max(diagonal, Math.Max(previous[column] - 1, current[column - 1] - 1));
            }

            previous = current;
        }

        return previous[second.Length];
    }

    /// <summary>Hirschberg linear-space alignment score equivalent to Needleman-Wunsch.</summary>
    /// <param name="first">The first string.</param>
    /// <param name="second">The second string.</param>
    /// <returns>The optimal alignment score.</returns>
    public static int Hirschberg(string first, string second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);

        if (first.Length == 0)
        {
            return -second.Length;
        }

        if (second.Length == 0)
        {
            return -first.Length;
        }

        if (first.Length == 1)
        {
            return SingleCharacterScore(first[0], second);
        }

        var middle = first.Length / 2;
        var left = first[..middle];
        var right = first[middle..];
        var forward = PrefixScores(left, second);
        var backward = PrefixScores(Reverse(right), Reverse(second));
        var best = int.MinValue;
        var split = 0;

        for (var column = 0; column <= second.Length; column++)
        {
            var score = forward[column] + backward[second.Length - column];

            if (score > best)
            {
                best = score;
                split = column;
            }
        }

        return Hirschberg(left, second[..split]) + Hirschberg(right, second[split..]);
    }

    /// <summary>Hirschberg linear-space global alignment reconstruction.</summary>
    /// <param name="first">The first string.</param>
    /// <param name="second">The second string.</param>
    /// <returns>The optimal score and the two gapped aligned strings.</returns>
    public static AlignmentResult HirschbergAlignment(string first, string second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        if (first.Length == 0)
        {
            return new AlignmentResult(
                -second.Length,
                new string('-', second.Length),
                second);
        }

        if (second.Length == 0)
        {
            return new AlignmentResult(
                -first.Length,
                first,
                new string('-', first.Length));
        }

        if (first.Length == 1)
        {
            return AlignSingleCharacter(first[0], second);
        }

        var middle = first.Length / 2;
        var left = first[..middle];
        var right = first[middle..];
        var forward = PrefixScores(left, second);
        var backward = PrefixScores(Reverse(right), Reverse(second));
        var best = int.MinValue;
        var split = 0;
        for (var column = 0; column <= second.Length; column++)
        {
            var score = forward[column] + backward[second.Length - column];
            if (score > best)
            {
                best = score;
                split = column;
            }
        }

        var leftAlignment = HirschbergAlignment(left, second[..split]);
        var rightAlignment = HirschbergAlignment(right, second[split..]);
        return new AlignmentResult(
            leftAlignment.Score + rightAlignment.Score,
            leftAlignment.First + rightAlignment.First,
            leftAlignment.Second + rightAlignment.Second);
    }

    /// <summary>Smith-Waterman local alignment score with match +1, mismatch -1 and gap -1.</summary>
    /// <param name="first">The first string.</param>
    /// <param name="second">The second string.</param>
    /// <returns>The best local alignment score, at least zero.</returns>
    public static int SmithWaterman(string first, string second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        var previous = new int[second.Length + 1];
        var best = 0;
        for (var row = 1; row <= first.Length; row++)
        {
            var current = new int[second.Length + 1];
            for (var column = 1; column <= second.Length; column++)
            {
                var diagonal = previous[column - 1] + (first[row - 1] == second[column - 1] ? 1 : -1);
                current[column] = Math.Max(0, Math.Max(diagonal, Math.Max(previous[column] - 1, current[column - 1] - 1)));
                best = Math.Max(best, current[column]);
            }

            previous = current;
        }

        return best;
    }

    /// <summary>Unit-cost Levenshtein edit distance with insert, delete and substitute.</summary>
    /// <param name="first">The first string.</param>
    /// <param name="second">The second string.</param>
    /// <returns>The minimum edit count.</returns>
    public static int UnitCostEditDistance(string first, string second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        var previous = new int[second.Length + 1];
        for (var column = 0; column <= second.Length; column++)
        {
            previous[column] = column;
        }

        for (var row = 1; row <= first.Length; row++)
        {
            var current = new int[second.Length + 1];
            current[0] = row;
            for (var column = 1; column <= second.Length; column++)
            {
                var substitution = previous[column - 1] + (first[row - 1] == second[column - 1] ? 0 : 1);
                current[column] = Math.Min(substitution, Math.Min(previous[column] + 1, current[column - 1] + 1));
            }

            previous = current;
        }

        return previous[second.Length];
    }

    /// <summary>Matrix-chain minimum scalar multiplications by interval DP.</summary>
    /// <param name="dimensions">Chain dimensions p_0..p_n.</param>
    /// <returns>The minimum multiplication count.</returns>
    public static long MatrixChain(int[] dimensions)
    {
        ArgumentNullException.ThrowIfNull(dimensions);
        var n = dimensions.Length - 1;

        if (n <= 0)
        {
            return 0;
        }

        var dp = new long[n, n];

        for (var length = 2; length <= n; length++)
        {
            for (var start = 0; start + length <= n; start++)
            {
                var end = start + length - 1;
                dp[start, end] = long.MaxValue;

                for (var split = start; split < end; split++)
                {
                    var cost = dp[start, split] + dp[split + 1, end]
                        + (long)dimensions[start] * dimensions[split + 1] * dimensions[end + 1];
                    dp[start, end] = Math.Min(dp[start, end], cost);
                }
            }
        }

        return dp[0, n - 1];
    }

    private static AlignmentResult AlignSingleCharacter(char character, string second)
    {
        var bestScore = -1 - second.Length;
        var bestColumn = -1;
        for (var column = 0; column < second.Length; column++)
        {
            var candidate = -column + (second[column] == character ? 1 : -1) - (second.Length - column - 1);
            if (candidate > bestScore)
            {
                bestScore = candidate;
                bestColumn = column;
            }
        }

        if (bestColumn < 0)
        {
            return new AlignmentResult(
                bestScore,
                character + new string('-', second.Length),
                "-" + second);
        }

        return new AlignmentResult(
            bestScore,
            new string('-', bestColumn) + character + new string('-', second.Length - bestColumn - 1),
            second);
    }

    private static int SingleCharacterScore(char character, string second)
    {
        var score = -second.Length;
        var best = int.MinValue;

        for (var column = 0; column < second.Length; column++)
        {
            var candidate = -column + (second[column] == character ? 1 : -1) - (second.Length - column - 1);
            best = Math.Max(best, candidate);
        }

        return Math.Max(score, best);
    }

    private static int[] PrefixScores(string first, string second)
    {
        var previous = new int[second.Length + 1];

        for (var column = 0; column <= second.Length; column++)
        {
            previous[column] = -column;
        }

        for (var row = 1; row <= first.Length; row++)
        {
            var current = new int[second.Length + 1];
            current[0] = -row;

            for (var column = 1; column <= second.Length; column++)
            {
                var diagonal = previous[column - 1] + (first[row - 1] == second[column - 1] ? 1 : -1);
                current[column] = Math.Max(diagonal, Math.Max(previous[column] - 1, current[column - 1] - 1));
            }

            previous = current;
        }

        return previous;
    }

    private static string Reverse(string value)
    {
        var characters = value.ToCharArray();
        Array.Reverse(characters);
        return new string(characters);
    }
}
