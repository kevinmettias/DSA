using DSAExperimentation.Learning.Pages;
using DSAExperimentation.Learning.Practice;

namespace DSAExperimentation.Learning.Tests;

// The progress page's text (ARCHITECTURE 21.7, P1.6): it states the measures the log supports, says in
// one line that the questions with no column are not shown, and reports an unrecognized model by
// line, rather than inventing a measure or ranking progress by a count of problems solved.
public sealed partial class ProgressPageTests
{
    [Fact]
    public void Render_StatesThatTheComplexityAndTransferQuestionsAreNotShown()
    {
        var text = RenderWithLog(SampleLog());

        Assert.Contains("Complexity and alternatives, and transfer to unseen applications, have no column", text);
        Assert.Contains("and are not shown.", text);
    }

    [Fact]
    public void Render_ForAKnownConcept_ShowsOnlyTheMeasuresTheLogSupports()
    {
        var block = BlockFor(RenderWithLog(SampleLog()), "Monotone boundary search");

        Assert.Contains("- attempts: 3", block);
        Assert.Contains("- median minutes to name the model: 5", block);
        Assert.Contains("- share whose model was right: 66.7%", block);
        Assert.Contains("- share solved unaided: 33.3%", block);
        Assert.Contains("- median minutes to solve: 20", block);
        Assert.Contains("- share that stated an invariant: 66.7%", block);
        Assert.DoesNotContain("complexity", block);
    }

    [Fact]
    public void Render_ReportsAnUnrecognizedModelByLine()
    {
        var text = RenderWithLog(SampleLog());

        Assert.Contains("- 1 attempt names no known concept:", text);
        Assert.Contains("  - line 5: `NotAConcept`", text);
    }

    private static string RenderWithLog(string log)
    {
        var root = Directory.CreateTempSubdirectory("dsa-progress-").FullName;

        try
        {
            var path = Path.Combine(root, ProgressLog.RelativePath);
            var directory = Path.GetDirectoryName(path)
                ?? throw new InvalidOperationException("The practice log path names no directory.");
            Directory.CreateDirectory(directory);
            File.WriteAllText(path, log);

            return ProgressPage.Render(root, "study");
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private static string BlockFor(string text, string title)
    {
        var lines = text.Split('\n');
        var start = Array.IndexOf(lines, $"### {title}");

        Assert.True(start >= 0, $"No block for {title}.");

        return string.Join('\n', BlockLines(lines, start));
    }

    private static string[] BlockLines(string[] lines, int start)
    {
        var end = Array.FindIndex(
            lines,
            start + 1,
            line => line.StartsWith("### ", StringComparison.Ordinal) || line.StartsWith("## ", StringComparison.Ordinal));

        if (end < 0)
        {
            return lines[start..];
        }

        return lines[start..end];
    }

    private static string SampleLog() =>
        string.Join('\n', new[]
        {
            ProgressLog.Header,
            Row("2026-12-01", "koko-eating-bananas", "5", "MonotoneBoundarySearch", "yes", "yes", "20", "window stays feasible"),
            Row("2026-12-02", "sqrtx", "7", "MonotoneBoundarySearch", "no", "no", "", ""),
            Row("2026-12-03", "split-array-largest-sum", "3", "MonotoneBoundarySearch", "yes", "no", "", "greedy split"),
            Row("2026-12-04", "search-insert-position", "5", "NotAConcept", "yes", "yes", "10", ""),
        });

    private static string Row(params string[] fields) => string.Join('\t', fields);
}
