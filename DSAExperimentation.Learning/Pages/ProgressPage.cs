using System.Globalization;
using System.Text;

using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Practice;

namespace DSAExperimentation.Learning.Pages;

// The progress page (ARCHITECTURE 21.7, P1.6): the practice log summarized per family and per concept,
// with the attempts a model could not place reported by line. It states the medians and shares the log
// supports; it never ranks progress by a count of problems solved.
internal static class ProgressPage
{
    internal const string FileName = "progress.md";

    private const string NotRecorded = "no values recorded";

    private const double WholeScale = 1;

    private const double PercentScale = 100;

    private const string NoSuffix = "";

    private const string PercentSuffix = "%";

    internal static string Render(string repositoryRoot, string refreshCommand)
    {
        var summary = SummaryOf(repositoryRoot);
        var text = new StringBuilder();

        AppendSections(text, summary, refreshCommand);

        return text.ToString();
    }

    private static ProgressSummary SummaryOf(string repositoryRoot)
    {
        var logPath = Path.Combine(repositoryRoot, ProgressLog.RelativePath);
        IReadOnlyList<ProgressAttempt> attempts = [];

        if (File.Exists(logPath))
        {
            var log = File.ReadAllText(logPath);
            attempts = ProgressLog.Parse(log);
        }

        return ProgressSummary.Of(attempts, ConceptSet.TypesIn(typeof(Concept).Assembly));
    }

    private static void AppendSections(StringBuilder text, ProgressSummary summary, string refreshCommand)
    {
        var logPath = ProgressLog.RelativePath.Replace('\\', '/');

        AppendHeader(text, refreshCommand, logPath);
        AppendFamilies(text, summary.Families);
        AppendConcepts(text, summary.Concepts);
        AppendUnrecognized(text, summary.Unrecognized);
    }

    private static void AppendHeader(StringBuilder text, string refreshCommand, string logPath)
    {
        text.Append("# Progress").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        GeneratedNote.Append(text, refreshCommand);
        text.Append("The log `")
            .Append(logPath)
            .Append("` records model naming, invariants, unaided derivation, generality and alternatives, complexity, and transfer to unseen applications.")
            .Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
    }

    private static void AppendFamilies(StringBuilder text, IReadOnlyList<FamilyProgress> families)
    {
        var titles = FamilySet.All().ToDictionary(definition => definition.Family, definition => definition.Title);

        text.Append("## By family").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);

        foreach (var family in families)
        {
            var title = titles.GetValueOrDefault(family.Family, family.Family.ToString());
            var path = Path.GetFileName(StudyPages.PathPagePath(family.Family));
            AppendMeasures(text, title, path, family.Measures);
        }
    }

    private static void AppendConcepts(StringBuilder text, IReadOnlyList<ConceptProgress> concepts)
    {
        text.Append("## By concept").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);

        foreach (var concept in concepts)
        {
            var title = ConceptSet.InstanceOf(concept.ConceptType).Title;
            AppendMeasures(text, title, ConceptPages.LinkFromGenerated(concept.ConceptType), concept.Measures);
        }
    }

    private static void AppendUnrecognized(StringBuilder text, IReadOnlyList<UnrecognizedModel> unrecognized)
    {
        text.Append("## Unrecognized models").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);

        if (unrecognized.Count == 0)
        {
            text.Append("- none").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
            return;
        }

        string verb = "attempts name";

        if (unrecognized.Count == 1)
        {
            verb = "attempt names";
        }

        text.Append("- ").Append(unrecognized.Count).Append(' ').Append(verb).Append(" no known concept:")
            .Append(LearningConstants.LineFeed);

        foreach (var entry in unrecognized)
        {
            text.Append("  - line ").Append(entry.LineNumber).Append(": `").Append(entry.Model).Append('`')
                .Append(LearningConstants.LineFeed);
        }

        text.Append(LearningConstants.LineFeed);
    }

    private static void AppendMeasures(StringBuilder text, string title, string link, ProgressMeasures measures)
    {
        text.Append("### [").Append(title).Append("](").Append(link).Append(')')
            .Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        text.Append("- attempts: ").Append(measures.Attempts).Append(LearningConstants.LineFeed);

        if (measures.Attempts == 0)
        {
            text.Append("- no attempts recorded").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
            return;
        }

        AppendRecordedMeasures(text, measures);
    }

    private static void AppendRecordedMeasures(StringBuilder text, ProgressMeasures measures)
    {
        var minutesToName = Measure(measures.MedianMinutesToName, WholeScale, NoSuffix);
        var modelCorrect = Measure(measures.ModelCorrectShare, PercentScale, PercentSuffix);
        var solvedUnaided = Measure(measures.SolvedUnaidedShare, PercentScale, PercentSuffix);
        var minutesToSolve = Measure(measures.MedianMinutesToSolve, WholeScale, NoSuffix);
        var statedInvariant = Measure(measures.StatedInvariantShare, PercentScale, PercentSuffix);
        var explainedGenerality = Measure(measures.ExplainedGeneralityShare, PercentScale, PercentSuffix);
        var predictedComplexity = Measure(measures.PredictedComplexityShare, PercentScale, PercentSuffix);
        var transferred = Measure(measures.TransferShare, PercentScale, PercentSuffix);

        text.Append("- median minutes to name the model: ").Append(minutesToName).Append(LearningConstants.LineFeed);
        text.Append("- share whose model was right: ").Append(modelCorrect).Append(LearningConstants.LineFeed);
        text.Append("- share solved unaided: ").Append(solvedUnaided).Append(LearningConstants.LineFeed);
        text.Append("- median minutes to solve: ").Append(minutesToSolve).Append(LearningConstants.LineFeed);
        text.Append("- share that stated an invariant: ").Append(statedInvariant).Append(LearningConstants.LineFeed);
        text.Append("- share that explained generality and alternatives: ").Append(explainedGenerality).Append(LearningConstants.LineFeed);
        text.Append("- share that predicted complexity: ").Append(predictedComplexity).Append(LearningConstants.LineFeed);
        text.Append("- share that transferred to an unseen application: ").Append(transferred)
            .Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
    }

    private static string Measure(double? value, double scale, string suffix)
    {
        if (value is not { } number)
        {
            return NotRecorded;
        }

        return Number(number * scale) + suffix;
    }

    private static string Number(double value) => value.ToString("0.#", CultureInfo.InvariantCulture);
}
