using DSAExperimentation.Learning.Practice;

namespace DSAExperimentation.Learning.Tests;

// A practice log written briefly: a date, a concept and six answers, + for yes. The answers are, in
// order: model right, solved alone, invariant stated, generality explained, complexity predicted and
// transferred.
internal static class StudyLog
{
    internal static string Of(params string[] lines) => string.Join('\n', lines.Select(Row).Prepend(ProgressLog.Header));

    private static string Row(string line)
    {
        var parts = line.Split(' ');
        var yes = parts[2].Select(answer => answer == '+' ? "yes" : "no").ToArray();
        var invariant = parts[2][2] == '+' ? "it holds" : string.Empty;

        return string.Join('\t', parts[0], "a-problem", "5", parts[1], yes[0], yes[1], "20", invariant, yes[3], yes[4], yes[5]);
    }
}
