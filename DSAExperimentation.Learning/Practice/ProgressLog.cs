namespace DSAExperimentation.Learning.Practice;

// The owner's practice log (ARCHITECTURE 21.7, P1.6): tab-separated, one row per attempt, the header
// row naming the columns. Only the progress renderer reads it; nothing generates or edits it. Parsing
// is lenient about a malformed cell - an unreadable minute is treated as not recorded - but a model
// that names no concept is kept, not dropped, so the summary can report it with its line number.
internal static class ProgressLog
{
    internal const string RelativePath = "DSAExperimentation.Learning/Practice/log.tsv";

    internal const string Header =
        "date\tproblem\tminutes_to_name\tmodel\tmodel_correct\tsolved_unaided\tminutes_to_solve\tinvariant\texplained_generality\tpredicted_complexity\ttransfer";

    private const string CarriageReturnLineFeed = "\r\n";

    private const string LineFeed = "\n";

    private const char Tab = '\t';

    private const char SplitLineFeed = '\n';

    private const string Yes = "yes";

    private const int ModelColumn = 3;

    private const int MinutesToNameColumn = 2;

    private const int ModelCorrectColumn = 4;

    private const int SolvedUnaidedColumn = 5;

    private const int MinutesToSolveColumn = 6;

    private const int InvariantColumn = 7;

    private const int ExplainedGeneralityColumn = 8;

    private const int PredictedComplexityColumn = 9;

    private const int TransferColumn = 10;

    internal static IReadOnlyList<ProgressAttempt> Parse(string text)
    {
        var normalized = text.Replace(CarriageReturnLineFeed, LineFeed, StringComparison.Ordinal);
        var lines = normalized.Split(SplitLineFeed);
        var attempts = new List<ProgressAttempt>();

        // Line one is the header row, so the first data row is line two.
        for (var index = 1; index < lines.Length; index++)
        {
            if (string.IsNullOrWhiteSpace(lines[index]))
            {
                continue;
            }

            var fields = lines[index].Split(Tab);
            var model = Field(fields, ModelColumn);
            var minutesToName = Field(fields, MinutesToNameColumn);
            var modelCorrect = Field(fields, ModelCorrectColumn);
            var solvedUnaided = Field(fields, SolvedUnaidedColumn);
            var minutesToSolve = Field(fields, MinutesToSolveColumn);
            var invariant = Field(fields, InvariantColumn);
            var explainedGenerality = Field(fields, ExplainedGeneralityColumn);
            var predictedComplexity = Field(fields, PredictedComplexityColumn);
            var transfer = Field(fields, TransferColumn);

            attempts.Add(new ProgressAttempt(
                LineNumber: index + 1,
                Model: model,
                MinutesToName: Minutes(minutesToName),
                ModelCorrect: IsYes(modelCorrect),
                SolvedUnaided: IsYes(solvedUnaided),
                MinutesToSolve: Minutes(minutesToSolve),
                StatedInvariant: invariant.Length > 0,
                ExplainedGenerality: IsYes(explainedGenerality),
                PredictedComplexity: IsYes(predictedComplexity),
                Transfer: IsYes(transfer)));
        }

        return attempts;
    }

    private static string Field(IReadOnlyList<string> fields, int column) =>
        column < fields.Count ? fields[column].Trim() : string.Empty;

    private static int? Minutes(string text) =>
        int.TryParse(text, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var value)
            ? value
            : null;

    private static bool IsYes(string text) => string.Equals(text, Yes, StringComparison.Ordinal);
}
