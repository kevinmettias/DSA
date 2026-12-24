using System.Globalization;
using System.Text;

using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Practice;

namespace DSAExperimentation.Learning.Pages;

// The study plan as a page (ARCHITECTURE 21.7): the concept to study next, each family's next step, and
// the days the practised concepts come back. It is worked out from the practice log, so like the progress
// page it is as current as the last refresh. It names the days and never says what is overdue, because a
// page cannot know today; the `next` command does.
internal static class NextPage
{
    internal const string FileName = "next.md";

    private const string DateFormat = "yyyy-MM-dd";

    internal static string Render(string repositoryRoot, string refreshCommand)
    {
        var plan = PlanFor(repositoryRoot);
        var text = new StringBuilder();

        AppendHeader(text, refreshCommand);
        AppendStart(text, plan);
        AppendFamilies(text, plan);
        AppendReviews(text, plan);
        AppendUndated(text, plan);
        AppendGrades(text);

        return text.ToString();
    }

    // The plan as the `next` command prints it: what is due by the day asked about, then what to start.
    internal static string RenderFor(DateOnly day, string repositoryRoot)
    {
        var plan = PlanFor(repositoryRoot);
        var text = new StringBuilder();
        var due = plan.DueBy(day);

        text.Append(CultureInfo.InvariantCulture, $"Due by {Day(day)}: {(due.Count == 0 ? "nothing" : due.Count)}").Append(LearningConstants.LineFeed);

        foreach (var standing in due)
        {
            text.Append(CultureInfo.InvariantCulture, $"  {TitleOf(standing.Concept)}, since {Day(standing.Due)}{RungNote(standing)}")
                .Append(LearningConstants.LineFeed);
        }

        text.Append(plan.Start is { } start
                ? $"Study next: {TitleOf(start.Concept)}{RungNote(start)}"
                : "Study next: every concept is mastered.")
            .Append(LearningConstants.LineFeed);

        return text.ToString();
    }

    private static StudyPlan PlanFor(string repositoryRoot) =>
        StudyPlan.Of(ProgressLog.ReadIn(repositoryRoot), FamilySet.All(), ConceptPrerequisites.Curated());

    private static void AppendHeader(StringBuilder text, string refreshCommand)
    {
        text.Append("# What to study next").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        GeneratedNote.Append(text, refreshCommand);
        text.Append("Worked out from the practice log `").Append(ProgressLog.RelativePath)
            .Append("` and [the concept graph](../Relationships/README.md). A concept is ready once every concept it")
            .Append(LearningConstants.LineFeed)
            .Append("requires, refines, composes or represents is mastered. It is mastered after passes on ")
            .Append(ConceptStanding.PassesToMaster).Append(" different days in a row, the last one")
            .Append(LearningConstants.LineFeed)
            .Append("graded ").Append(ConceptStanding.GradeToMaster)
            .Append(" or better, and a failed review takes that away. `dotnet run --project DSAExperimentation.Learning -- next`")
            .Append(LearningConstants.LineFeed)
            .Append("says what is due today.").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
    }

    private static void AppendStart(StringBuilder text, StudyPlan plan)
    {
        AppendHeading(text, "Start here");

        if (plan.Start is not { } start)
        {
            text.Append("Every concept is mastered.").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
            return;
        }

        text.Append(LinkTo(start.Concept)).Append(RungNote(start))
            .Append(". Of the concepts that are ready, this is the one the most others wait for.")
            .Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
    }

    private static void AppendFamilies(StringBuilder text, StudyPlan plan)
    {
        AppendHeading(text, "The next step in each family");

        foreach (var step in plan.Families)
        {
            text.Append("- [").Append(step.Family.Title).Append("](")
                .Append(Path.GetFileName(StudyPages.PathPagePath(step.Family.Family))).Append("): ")
                .Append(StepText(step.Concept)).Append(LearningConstants.LineFeed);
        }

        text.Append(LearningConstants.LineFeed);
    }

    private static string StepText(ConceptStanding? standing) => standing switch
    {
        null => "mastered",
        { IsReady: true } => LinkTo(standing.Concept) + RungNote(standing),
        _ => $"{LinkTo(standing.Concept)}, after {string.Join(" and ", standing.WaitsFor.Select(LinkTo))}",
    };

    private static void AppendReviews(StringBuilder text, StudyPlan plan)
    {
        AppendHeading(text, "Reviews");
        var reviews = plan.Reviews();

        if (reviews.Count == 0)
        {
            text.Append("- none, because no attempt is recorded yet").Append(LearningConstants.LineFeed);
        }

        foreach (var standing in reviews)
        {
            text.Append("- ").Append(Day(standing.Due)).Append(": ").Append(LinkTo(standing.Concept)).Append(RungNote(standing))
                .Append(LearningConstants.LineFeed);
        }

        text.Append(LearningConstants.LineFeed);
    }

    private static void AppendUndated(StringBuilder text, StudyPlan plan)
    {
        if (plan.UndatedLines.Count == 0)
        {
            return;
        }

        AppendHeading(text, "Left out");
        text.Append("These lines of the log hold no date written as ").Append(Day(new DateOnly(2026, 12, 24)))
            .Append(", so they count for nothing here: ").AppendJoin(", ", plan.UndatedLines).Append('.')
            .Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
    }

    private static void AppendGrades(StringBuilder text)
    {
        AppendHeading(text, "How an attempt is graded");
        text.Append("- 0 or 1: the wrong model was named, 1 when the problem was solved all the same").Append(LearningConstants.LineFeed)
            .Append("- 2: the right model was named, but the problem was not solved alone").Append(LearningConstants.LineFeed)
            .Append("- 3: named and solved alone").Append(LearningConstants.LineFeed)
            .Append("- one more for stating the invariant, and one more for explaining generality and predicting complexity")
            .Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed)
            .Append("Below 3 is a failed review. A day counts once, with its weakest attempt. The days between reviews follow the")
            .Append(LearningConstants.LineFeed)
            .Append("SM-2 rule: 1 day, 6 days, then longer each time by a factor that the grades change.").Append(LearningConstants.LineFeed);
    }

    private static void AppendHeading(StringBuilder text, string heading) =>
        text.Append("## ").Append(heading).Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);

    private static string RungNote(ConceptStanding standing) =>
        standing.NextRung is { } rung ? $" (work on rung {rung.Label})" : string.Empty;

    private static string LinkTo(Type concept) => $"[{TitleOf(concept)}]({ConceptPages.LinkFromGenerated(concept)})";

    private static string TitleOf(Type concept) => ConceptSet.InstanceOf(concept).Title;

    private static string Day(DateOnly? day) => day?.ToString(DateFormat, CultureInfo.InvariantCulture) ?? string.Empty;
}
