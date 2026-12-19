using DSAExperimentation.Learning.Practice;

namespace DSAExperimentation.Learning.Tests;

// The practice log's parser (ARCHITECTURE 21.7, P1.6): an unreadable or empty minute is not recorded,
// a missing cell is empty, and the model is kept as written so the summary can report an unrecognized
// one. The committed log is the header row alone.
public sealed partial class ProgressLogTests
{
    [Fact]
    public void Parse_TreatsAnEmptyCellAsNotRecorded()
    {
        var attempt = ProgressLog.Parse(SampleLog())
            .Single(parsed => parsed.Model == "MonotoneBoundarySearch" && parsed.MinutesToName == 7);

        Assert.Null(attempt.MinutesToSolve);
    }

    [Fact]
    public void Parse_KeepsAModelThatNamesNoConcept()
    {
        var attempt = ProgressLog.Parse(SampleLog()).Single(parsed => parsed.Model == "NotAConcept");

        Assert.Equal(5, attempt.LineNumber);
    }

    [Fact]
    public void Parse_ReadsTheInvariantAndAnswerColumns()
    {
        var attempt = ProgressLog.Parse(SampleLog()).First();

        Assert.True(attempt.ModelCorrect);
        Assert.True(attempt.SolvedUnaided);
        Assert.True(attempt.StatedInvariant);
        Assert.Equal(20, attempt.MinutesToSolve);
        Assert.True(attempt.ExplainedGenerality);
        Assert.True(attempt.PredictedComplexity);
        Assert.False(attempt.Transfer);
    }

    [Fact]
    public void TheCommittedLog_HasOnlyTheHeaderRow()
    {
        var lines = File.ReadAllText(Path.Combine(TestRepository.Root(), ProgressLog.RelativePath))
            .Replace("\r\n", "\n", StringComparison.Ordinal)
            .Split('\n');

        Assert.Equal(ProgressLog.Header, lines[0]);
        Assert.All(lines.Skip(1), line => Assert.Equal(string.Empty, line));
    }

    private static string SampleLog() =>
        string.Join('\n', new[]
        {
            ProgressLog.Header,
            Row("2026-12-01", "koko-eating-bananas", "5", "MonotoneBoundarySearch", "yes", "yes", "20", "window stays feasible", "yes", "yes", "no"),
            Row("2026-12-02", "sqrtx", "7", "MonotoneBoundarySearch", "no", "no", "", "", "no", "no", "no"),
            Row("2026-12-03", "split-array-largest-sum", "3", "MonotoneBoundarySearch", "yes", "no", "", "greedy split", "yes", "no", "yes"),
            Row("2026-12-04", "search-insert-position", "5", "NotAConcept", "yes", "yes", "10", "", "no", "yes", "yes"),
        });

    private static string Row(params string[] fields) => string.Join('\t', fields);
}
