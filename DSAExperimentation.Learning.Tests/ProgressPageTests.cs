using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Pages;
using DSAExperimentation.Learning.Practice;

namespace DSAExperimentation.Learning.Tests;

// The progress page's text (ARCHITECTURE 21.7, P1.6): it states the measures the log supports across
// naming, invariants, unaided derivation, generality, complexity and transfer, and reports an
// unrecognized model by line, rather than inventing a measure or ranking progress by a count of
// problems solved.
public sealed partial class ProgressPageTests
{
    [Fact]
    public void Render_StatesThatTheLogRecordsTheQuestionsIncludingComplexityAndTransfer()
    {
        var text = RenderWithLog(SampleLog());

        Assert.Contains("generality and alternatives, complexity, and transfer to unseen applications", text);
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
        Assert.Contains("- share that explained generality and alternatives: 66.7%", block);
        Assert.Contains("- share that predicted complexity: 33.3%", block);
        Assert.Contains("- share that transferred to an unseen application: 33.3%", block);
    }

    [Fact]
    public void Render_ReportsAnUnrecognizedModelByLine()
    {
        var text = RenderWithLog(SampleLog());

        Assert.Contains("- 1 attempt names no known concept:", text);
        Assert.Contains("  - line 5: `NotAConcept`", text);
    }

    // The practice summary reaches what it summarizes: each family heading links its study path,
    // each concept heading its concept page, so a reader with attempts lands where the attempts lead.
    [Fact]
    public void Render_LinksEachFamilyAndConceptHeading()
    {
        var text = RenderWithLog(SampleLog());

        foreach (var definition in FamilySet.All())
        {
            var path = Path.GetFileName(StudyPages.PathPagePath(definition.Family));

            Assert.Contains($"### [{definition.Title}]({path})", text, StringComparison.Ordinal);
        }

        foreach (var conceptType in ConceptSet.TypesIn(typeof(Concept).Assembly))
        {
            Assert.Contains(
                $"### [{ConceptSet.InstanceOf(conceptType).Title}](../Concepts/{conceptType.Name}.md)",
                text,
                StringComparison.Ordinal);
        }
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
        var start = Array.FindIndex(lines, line => line.StartsWith($"### [{title}](", StringComparison.Ordinal));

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
            Row("2026-12-01", "koko-eating-bananas", "5", "MonotoneBoundarySearch", "yes", "yes", "20", "window stays feasible", "yes", "yes", "no"),
            Row("2026-12-02", "sqrtx", "7", "MonotoneBoundarySearch", "no", "no", "", "", "no", "no", "no"),
            Row("2026-12-03", "split-array-largest-sum", "3", "MonotoneBoundarySearch", "yes", "no", "", "greedy split", "yes", "no", "yes"),
            Row("2026-12-04", "search-insert-position", "5", "NotAConcept", "yes", "yes", "10", "", "no", "yes", "yes"),
        });

    private static string Row(params string[] fields) => string.Join('\t', fields);
}
