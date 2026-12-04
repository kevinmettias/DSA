using System.Text;
using DSAExperimentation.LeetCode.Catalog.Storage;
using DSAExperimentation.LeetCode.Catalog.Sync.Dataset;

namespace DSAExperimentation.LeetCode.Catalog.Sync;

// `dataset [source...]`: imports LeetCodeDataset's cases for every enrolled question, from the
// given JSONL paths or URLs, or from the dataset's own two files on Hugging Face. It reads each
// question's signature and constraints from the catalog, so `questions` must have run first. A
// question the dataset does not cover loses any cases file it had, so the folder always lists
// exactly the questions the last import covered. The dataset is a fixed release, not a feed, so
// this is run when it publishes a new one, not weekly.
//
// `dataset-report [source...]`: the same conversion, writing no case file, and printing every
// dropped case with its question, reason, input and output. P2.8's measurement reads this to decide
// which drop reasons should become promises.
internal static class DatasetCommand
{
    public const string Verb = "dataset";

    public const string ReportVerb = "dataset-report";

    public static async Task<int> RunAsync(IReadOnlyList<string> sources, TextWriter output, CancellationToken cancellationToken)
    {
        var chosen = sources.Count > 0 ? sources : LeetCodeDataset.DefaultSources;
        var rows = await LeetCodeDataset.ReadRowsAsync(chosen, cancellationToken);
        var tally = new DatasetTally();

        foreach (var slug in QuestionFiles.Slugs())
        {
            var conversion = ConvertFor(slug, rows);
            CaseFiles.TryWrite(LeetCodeCaseSource.Dataset, slug, conversion.Cases);
            tally.Add(conversion);
        }

        tally.Report(output);
        return 0;
    }

    public static async Task<int> RunReportAsync(
        IReadOnlyList<string> sources, TextWriter output, CancellationToken cancellationToken)
    {
        var chosen = sources.Count > 0 ? sources : LeetCodeDataset.DefaultSources;
        var rows = await LeetCodeDataset.ReadRowsAsync(chosen, cancellationToken);

        foreach (var slug in QuestionFiles.Slugs())
        {
            foreach (var dropped in ConvertFor(slug, rows).DroppedCases)
            {
                output.WriteLine(FormatReportRow(dropped));
            }
        }

        return 0;
    }

    // One dropped case as one tab-separated row. The dataset's input and output text can contain
    // newlines and tabs, so those and the backslash that escapes them are written as two
    // characters; a row is always exactly one line, and its four fields always split the same way.
    // check-test-coverage: allow-untested this type's tests live in the sibling Sync.Tests project, where DatasetCommandTests.FormatReportRow_FieldsWithNewlinesTabsAndBackslashes_StayOnOneLine names FormatReportRow; the Sync-scoped corpus excludes that project, and the documented whole-tree invocation refuses on two pre-existing unreadable files under LeetCode.Solutions, so this check cannot judge the type. The marker records a corpus limit, not an untested promise.
    internal static string FormatReportRow(DroppedCase dropped) =>
        $"{dropped.Reason}\t{dropped.TitleSlug}\t{Escaped(dropped.Input)}\t{Escaped(dropped.Output)}";

    private static string Escaped(string? text)
    {
        if (text is null)
        {
            return string.Empty;
        }

        var escaped = new StringBuilder(text.Length);
        foreach (var character in text)
        {
            switch (character)
            {
                case '\\':
                    escaped.Append('\\').Append('\\');
                    break;
                case '\r':
                    escaped.Append('\\').Append('r');
                    break;
                case '\n':
                    escaped.Append('\\').Append('n');
                    break;
                case '\t':
                    escaped.Append('\\').Append('t');
                    break;
                default:
                    escaped.Append(character);
                    break;
            }
        }

        return escaped.ToString();
    }

    // The dataset covers function questions only; a design question's cases are call scripts.
    internal static DatasetConversion ConvertFor(string slug, IReadOnlyDictionary<string, DatasetRowDto> rows)
    {
        if (!rows.TryGetValue(slug, out var row) || !QuestionFiles.TryRead(slug, out var question))
        {
            return DatasetConversion.None;
        }

        return question.Signature.IsDesign ? DatasetConversion.None : new DatasetCaseConverter(question).Convert(row.Cases);
    }
}
