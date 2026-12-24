using DSAExperimentation.Learning.Pages;
using DSAExperimentation.Learning.Practice;

namespace DSAExperimentation.Learning.Tests;

// The study plan's page and the text of the `next` command, from a log written for the test.
public sealed class NextPageTests
{
    [Fact]
    public void WithoutPractice_ThePageSaysWhereToStart()
    {
        var text = PageFor();

        Assert.Contains("## Start here\n\n[Graph fold](../Concepts/GraphFold.md) (work on rung 01 Understand the general structure).", text, StringComparison.Ordinal);
        Assert.Contains("- none, because no attempt is recorded yet\n", text, StringComparison.Ordinal);
        Assert.Contains(
            "[Adversarial search](../Concepts/AdversarialSearch.md), after [Memoized recurrence](../Concepts/MemoizedRecurrence.md)\n",
            text,
            StringComparison.Ordinal);
        Assert.DoesNotContain("## Left out", text, StringComparison.Ordinal);
    }

    [Fact]
    public void AfterPractice_ThePageMovesOnAndNamesTheReviews()
    {
        var text = PageFor("2026-12-01 GraphFold +++++-", "2026-12-02 GraphFold +++++-", "x OrderedSet ++++++");

        Assert.Contains("## Start here\n\n[DAG fold](../Concepts/DagFold.md)", text, StringComparison.Ordinal);
        Assert.Contains(
            "## Reviews\n\n- 2026-12-08: [Graph fold](../Concepts/GraphFold.md) (work on rung 06 Solve unseen, unclassified problems)\n",
            text,
            StringComparison.Ordinal);
        Assert.Contains("count for nothing here: 4.", text, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("2026-12-07", "Due by 2026-12-07: nothing\nStudy next: DAG fold (work on rung 01 Understand the general structure)\n")]
    [InlineData("2026-12-09", "Due by 2026-12-09: 1\n  Graph fold, since 2026-12-08\nStudy next: DAG fold (work on rung 01 Understand the general structure)\n")]
    public void TheCommand_SaysWhatIsDueOnADay(string day, string expected) =>
        Assert.Equal(
            expected,
            WithLog(root => NextPage.RenderFor(DateOnly.Parse(day), root), "2026-12-01 GraphFold ++++++", "2026-12-02 GraphFold ++++++"));

    private static string PageFor(params string[] log) => WithLog(root => NextPage.Render(root, "study"), log);

    private static string WithLog(Func<string, string> render, params string[] log)
    {
        var root = Directory.CreateTempSubdirectory("dsa-next-").FullName;

        try
        {
            var path = Path.Combine(root, ProgressLog.RelativePath);
            Directory.CreateDirectory(Path.GetDirectoryName(path) ?? throw new InvalidOperationException("The log path names no directory."));
            File.WriteAllText(path, StudyLog.Of(log));

            return render(root);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }
}
