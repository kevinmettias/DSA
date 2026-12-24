namespace DSAExperimentation.Algorithms.Sequences.Alignment;

/// <summary>What one column of an alignment is worth.</summary>
/// <param name="Match">Two equal characters.</param>
/// <param name="Mismatch">Two different characters.</param>
/// <param name="Gap">A character with nothing opposite it, which must be worth less than nothing.</param>
public readonly record struct AlignmentScores(int Match, int Mismatch, int Gap)
{
    /// <summary>One for a match and minus one for anything else.</summary>
    public static AlignmentScores Unit => new(1, -1, -1);

    /// <summary>Nothing for a match and minus one for each edit, so that the score is minus the number of edits.</summary>
    public static AlignmentScores Edits => new(0, -1, -1);
}

/// <summary>An alignment score and its two gapped aligned strings.</summary>
/// <param name="Score">The optimal alignment score.</param>
/// <param name="First">The gapped first string.</param>
/// <param name="Second">The gapped second string.</param>
public readonly record struct AlignmentResult(int Score, string First, string Second);

// Everything here is one recurrence: the best alignment of two prefixes ends in a pair of characters, a character of the first
// string over a gap, or a gap over a character of the second. Over whole strings its last entry is the score of Needleman and
// Wunsch, and with the scores of single edits it is the edit distance. If an alignment may also start anew at every entry, the
// largest entry is the score of Smith and Waterman, for the best pair of substrings.
//
// The scores need one row at a time. Hirschberg found the alignment itself without keeping more: it passes the middle of the
// first string at some place of the second, which is where the scores from the front and from the back add up to the most, and
// on either side of it the problem is the same again.
/// <summary>Global and local alignment, edit distance and matrix-chain dynamic programs.</summary>
public static class SequenceAlignment
{
    /// <summary>The score of the best alignment of two whole strings.</summary>
    /// <param name="first">The first string.</param>
    /// <param name="second">The second string.</param>
    /// <param name="scores">What each column is worth; left out, <see cref="AlignmentScores.Unit"/>.</param>
    /// <returns>The optimal alignment score.</returns>
    public static int NeedlemanWunsch(string first, string second, AlignmentScores? scores = null) =>
        Rows(first, second, scores ?? AlignmentScores.Unit, false).Last()[^1];

    /// <summary>The best alignment of two whole strings, found in space for a few rows.</summary>
    /// <param name="first">The first string.</param>
    /// <param name="second">The second string.</param>
    /// <param name="scores">What each column is worth; left out, <see cref="AlignmentScores.Unit"/>.</param>
    /// <returns>The optimal score and the two gapped aligned strings.</returns>
    public static AlignmentResult HirschbergAlignment(string first, string second, AlignmentScores? scores = null)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        var worth = scores ?? AlignmentScores.Unit;

        if (first.Length <= 1 || second.Length == 0)
        {
            return AlignAtMostOne(first, second, worth);
        }

        var middle = first.Length / 2;
        var (left, right) = (first[..middle], first[middle..]);
        var forward = Rows(left, second, worth, false).Last();
        var backward = Rows(Reversed(right), Reversed(second), worth, false).Last();
        var split = Enumerable.Range(0, second.Length + 1).MaxBy(column => forward[column] + backward[second.Length - column]);
        var before = HirschbergAlignment(left, second[..split], worth);
        var after = HirschbergAlignment(right, second[split..], worth);
        return new(before.Score + after.Score, before.First + after.First, before.Second + after.Second);
    }

    /// <summary>The score of the best alignment of any two substrings.</summary>
    /// <param name="first">The first string.</param>
    /// <param name="second">The second string.</param>
    /// <param name="scores">What each column is worth; left out, <see cref="AlignmentScores.Unit"/>.</param>
    /// <returns>The best local alignment score, at least zero.</returns>
    public static int SmithWaterman(string first, string second, AlignmentScores? scores = null) =>
        Rows(first, second, scores ?? AlignmentScores.Unit, true).Max(row => row.Max());

    // The largest entry tells where the two substrings end. Read backwards from there, the first entry of the global scores that
    // is as large tells where they start, and between the two the alignment is a global one.
    /// <summary>The best alignment of any two substrings, found in space for a few rows.</summary>
    /// <param name="first">The first string.</param>
    /// <param name="second">The second string.</param>
    /// <param name="scores">What each column is worth; left out, <see cref="AlignmentScores.Unit"/>.</param>
    /// <returns>The alignment, and where its substrings start in the two strings. Without a common character it is empty.</returns>
    public static (AlignmentResult Alignment, int FirstStart, int SecondStart) SmithWatermanAlignment(
        string first, string second, AlignmentScores? scores = null)
    {
        var worth = scores ?? AlignmentScores.Unit;
        var (best, firstEnd, secondEnd) = FirstLargest(Rows(first, second, worth, true));
        var (head, other) = (first[..firstEnd], second[..secondEnd]);
        var (_, firstLength, secondLength) = FirstLargest(Rows(Reversed(head), Reversed(other), worth, false).Select(row => row.Select(score => Math.Min(score, best)).ToArray()));
        var (firstStart, secondStart) = (firstEnd - firstLength, secondEnd - secondLength);
        return (HirschbergAlignment(head[firstStart..], other[secondStart..], worth), firstStart, secondStart);
    }

    /// <summary>Unit-cost Levenshtein edit distance with insert, delete and substitute.</summary>
    /// <param name="first">The first string.</param>
    /// <param name="second">The second string.</param>
    /// <returns>The minimum edit count.</returns>
    public static int UnitCostEditDistance(string first, string second) => -NeedlemanWunsch(first, second, AlignmentScores.Edits);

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

    // One row for each prefix of the first string, the empty one included. An entry belongs to a prefix of the second string.
    private static IEnumerable<int[]> Rows(string first, string second, AlignmentScores scores, bool canStartAnywhere)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(scores.Gap, 0);
        return All();

        IEnumerable<int[]> All()
        {
            int[] row = [.. Enumerable.Range(0, second.Length + 1).Select(column => canStartAnywhere ? 0 : column * scores.Gap)];
            yield return row;

            foreach (var character in first)
            {
                var next = new int[row.Length];
                next[0] = canStartAnywhere ? 0 : row[0] + scores.Gap;

                for (var column = 1; column < next.Length; column++)
                {
                    var pair = row[column - 1] + (character == second[column - 1] ? scores.Match : scores.Mismatch);
                    var best = Math.Max(pair, Math.Max(row[column], next[column - 1]) + scores.Gap);
                    next[column] = canStartAnywhere ? Math.Max(0, best) : best;
                }

                row = next;
                yield return row;
            }
        }
    }

    private static (int Score, int Row, int Column) FirstLargest(IEnumerable<int[]> rows) => rows
        .Select((row, place) => (Score: row.Max(), Row: place, Column: Array.IndexOf(row, row.Max())))
        .Aggregate((best, next) => next.Score > best.Score ? next : best);

    // The one character stands opposite one of the others, or everything stands opposite gaps.
    private static AlignmentResult AlignAtMostOne(string first, string second, AlignmentScores scores)
    {
        var apart = new AlignmentResult(
            (first.Length + second.Length) * scores.Gap, first + new string('-', second.Length), new string('-', first.Length) + second);

        if (first.Length != 1 || second.Length == 0)
        {
            return apart;
        }

        var place = Math.Max(0, second.IndexOf(first[0], StringComparison.Ordinal));
        var score = (first[0] == second[place] ? scores.Match : scores.Mismatch) + ((second.Length - 1) * scores.Gap);
        return score < apart.Score ? apart : new(score, new string('-', place) + first + new string('-', second.Length - place - 1), second);
    }

    private static string Reversed(string value)
    {
        var characters = value.ToCharArray();
        Array.Reverse(characters);
        return new(characters);
    }
}
