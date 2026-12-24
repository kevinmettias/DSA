using DSAExperimentation.Algorithms.Sequences.Alignment;

namespace DSAExperimentation.Tests.Algorithms.Sequences.Alignment;

public sealed class SequenceAlignmentTests
{
    // The usual textbook example, with 3 for a match, −3 for a mismatch and −2 for a gap.
    [Fact]
    public void SmithWatermanAlignment_FindsTheTextbookAlignment()
    {
        var scores = new AlignmentScores(3, -3, -2);
        var (alignment, firstStart, secondStart) = SequenceAlignment.SmithWatermanAlignment("TGTTACGG", "GGTTGACTA", scores);

        Assert.Equal(13, SequenceAlignment.SmithWaterman("TGTTACGG", "GGTTGACTA", scores));
        Assert.Equal(new AlignmentResult(13, "GTT-AC", "GTTGAC"), alignment);
        Assert.Equal((1, 1), (firstStart, secondStart));
        Assert.Equal((new AlignmentResult(0, string.Empty, string.Empty), 0, 0), SequenceAlignment.SmithWatermanAlignment("AB", "CD", scores));
    }

    // Against trying every alignment: the best one of the whole strings, and the best over all pairs of substrings.
    [Fact]
    public void Scores_RandomStrings_AreTheBestOfAllAlignments()
    {
        var random = new Random(55);

        for (var trial = 0; trial < 400; trial++)
        {
            string Some() => new([.. Enumerable.Range(0, random.Next(6)).Select(_ => "ab"[random.Next(2)])]);
            var (first, second) = (Some(), Some());
            var scores = new AlignmentScores(random.Next(0, 4), random.Next(-4, 1), random.Next(-3, 0));
            var best = Best(first, second, scores);

            Assert.Equal(best, SequenceAlignment.NeedlemanWunsch(first, second, scores));
            Assert.Equal(best, Worth(SequenceAlignment.HirschbergAlignment(first, second, scores), first, second, scores));
            Assert.Equal(-Best(first, second, new(0, -1, -1)), SequenceAlignment.UnitCostEditDistance(first, second));

            var local = Substrings(first).Max(left => Substrings(second).Max(right => Best(left, right, scores)));
            var (alignment, firstStart, secondStart) = SequenceAlignment.SmithWatermanAlignment(first, second, scores);
            Assert.Equal(local, SequenceAlignment.SmithWaterman(first, second, scores));
            Assert.Equal(local, Worth(
                alignment,
                first.Substring(firstStart, alignment.First.Count(character => character != '-')),
                second.Substring(secondStart, alignment.Second.Count(character => character != '-')),
                scores));
        }
    }

    [Fact]
    public void HirschbergAlignment_LongStrings_HasTheScoreOfTheOtherWay()
    {
        var random = new Random(56);
        string Some(int length) => new([.. Enumerable.Range(0, length).Select(_ => "ACGT"[random.Next(4)])]);
        var (first, second) = (Some(300), Some(260));

        Assert.Equal(
            SequenceAlignment.NeedlemanWunsch(first, second),
            Worth(SequenceAlignment.HirschbergAlignment(first, second), first, second, AlignmentScores.Unit));
        Assert.Throws<ArgumentOutOfRangeException>(() => SequenceAlignment.NeedlemanWunsch(first, second, new(1, -1, 0)));
    }

    // Adds up the columns, after checking that the two rows are the strings with gaps, never one gap over another.
    private static int Worth(AlignmentResult alignment, string first, string second, AlignmentScores scores)
    {
        Assert.Equal(first, alignment.First.Replace("-", string.Empty, StringComparison.Ordinal));
        Assert.Equal(second, alignment.Second.Replace("-", string.Empty, StringComparison.Ordinal));
        Assert.Equal(alignment.First.Length, alignment.Second.Length);
        Assert.DoesNotContain(('-', '-'), alignment.First.Zip(alignment.Second));
        var worth = alignment.First.Zip(alignment.Second).Sum(column =>
            column.First == '-' || column.Second == '-' ? scores.Gap : column.First == column.Second ? scores.Match : scores.Mismatch);
        Assert.Equal(alignment.Score, worth);
        return worth;
    }

    private static int Best(string first, string second, AlignmentScores scores) => first.Length == 0 || second.Length == 0
        ? (first.Length + second.Length) * scores.Gap
        : Math.Max(
            (first[0] == second[0] ? scores.Match : scores.Mismatch) + Best(first[1..], second[1..], scores),
            scores.Gap + Math.Max(Best(first[1..], second, scores), Best(first, second[1..], scores)));

    private static IEnumerable<string> Substrings(string value) =>
        from start in Enumerable.Range(0, value.Length + 1)
        from length in Enumerable.Range(0, value.Length - start + 1)
        select value.Substring(start, length);
}
