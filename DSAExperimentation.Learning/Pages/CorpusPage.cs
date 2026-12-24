using System.Globalization;
using System.Text;

using DSAExperimentation.Learning.Corpus;
using DSAExperimentation.Learning.Corpus.Grading;

namespace DSAExperimentation.Learning.Pages;

// The exercises over the math problem corpus as a page, without their answers, and the report of the
// `grade` command.
internal static class CorpusPage
{
    internal const string FileName = "corpus.md";

    internal static string Render(string refreshCommand)
    {
        var text = new StringBuilder();

        text.Append("# Exercises over known invariants").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        GeneratedNote.Append(text, refreshCommand);
        AppendHowTo(text);

        foreach (var exercise in CorpusExercises.All)
        {
            AppendExercise(text, exercise);
        }

        AppendSources(text);
        return text.ToString();
    }

    // What the grade command prints for a file of answers.
    internal static string Report(IReadOnlyList<CorpusGrade> grades)
    {
        var text = new StringBuilder();

        foreach (var grade in grades)
        {
            text.Append(CultureInfo.InvariantCulture, $"{grade.Exercise}: {grade.Right} of {CorpusGrade.Parts}").Append(LearningConstants.LineFeed);
            AppendPart(text, "value", grade.Value);
            AppendPart(text, "law", grade.Law);
            AppendPart(text, "reason", grade.Reason);
        }

        return text.ToString();
    }

    private static void AppendPart(StringBuilder text, string part, string? fault) =>
        text.Append("  ").Append(part).Append(": ").Append(fault ?? "right").Append(LearningConstants.LineFeed);

    private static void AppendHowTo(StringBuilder text)
    {
        text.Append("Each exercise asks for three things, and each is graded by itself:").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed)
            .Append("- **value**: the number asked for, held against what the source says").Append(LearningConstants.LineFeed)
            .Append("- **law**: an equation between the quantities, which must hold for every object of the corpus and settle the number")
            .Append(LearningConstants.LineFeed)
            .Append("- **reason**: a hypothesis the law needs, shown by an object of your own that lacks only that hypothesis and for which the law fails")
            .Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed)
            .Append("Write the answers to a text file, one block for each exercise, and leave out what you do not know:")
            .Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed)
            .Append("```text").Append(LearningConstants.LineFeed)
            .Append("exercise: name-of-the-exercise").Append(LearningConstants.LineFeed)
            .Append("value: 12").Append(LearningConstants.LineFeed)
            .Append("law: x = 2*(y + 1) - z").Append(LearningConstants.LineFeed)
            .Append("hypothesis: name-of-the-hypothesis").Append(LearningConstants.LineFeed)
            .Append("without: an object").Append(LearningConstants.LineFeed)
            .Append("```").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed)
            .Append("Then run `dotnet run --project DSAExperimentation.Learning -- grade <file>`.")
            .Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
    }

    private static void AppendExercise(StringBuilder text, CorpusExercise exercise)
    {
        text.Append("## ").Append(exercise.Name).Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed)
            .Append(exercise.Task).Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed)
            .Append("> ").Append(exercise.Shown).Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed)
            .Append("The law is about `").Append(exercise.Unknown).Append("` and may use:").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        AppendNames(text, exercise.Quantities);
        text.Append("It holds for ").Append(exercise.Objects.Count).Append(" objects of the corpus, which are all:")
            .Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        AppendNames(text, exercise.Hypotheses);
        text.Append("Write your object as ").Append(exercise.HowToWrite).Append('.').Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
    }

    private static void AppendNames(StringBuilder text, IReadOnlyList<(string Name, string Meaning)> names)
    {
        foreach (var (name, meaning) in names)
        {
            text.Append("- `").Append(name).Append("`: ").Append(meaning).Append(LearningConstants.LineFeed);
        }

        text.Append(LearningConstants.LineFeed);
    }

    private static void AppendSources(StringBuilder text)
    {
        text.Append("## Sources").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        AppendSource(text, InvariantCatalog.SurfacesFile, InvariantCatalog.Surfaces);
        AppendSource(text, InvariantCatalog.IsogenyClassesFile, InvariantCatalog.IsogenyClasses);
        AppendSource(text, InvariantCatalog.GroupCharactersFile, InvariantCatalog.GroupCharacters);
    }

    private static void AppendSource<TRecord>(StringBuilder text, string fileName, InvariantSnapshot<TRecord> snapshot) =>
        text.Append(CultureInfo.InvariantCulture, $"- `{SnapshotFile.RelativePath(fileName)}`: {snapshot.Records.Count} records. {snapshot.Source}, {snapshot.License}, retrieved {snapshot.Retrieved:yyyy-MM-dd}.")
            .Append(LearningConstants.LineFeed);
}
