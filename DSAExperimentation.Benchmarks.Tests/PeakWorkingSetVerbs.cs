using System.Globalization;

namespace DSAExperimentation.Benchmarks.Tests;

// The peak working set verbs run in the benchmark executable (BenchmarksExecutable), for the tests whose readings must
// be taken alone: a process's high-water mark never falls, and the test host's is already the runner's.
internal static class PeakWorkingSetVerbs
{
    // A guard against a hung run: a reading takes seconds, the `peak` verb's readings of a small class a few more.
    private const int TimeoutMilliseconds = 300_000;

    private static readonly char[] LineBreaks = ['\r', '\n'];

    // One case's two marks, read by the `peak-case` verb.
    public static PeakWorkingSet.Reading CaseReadingOf(string benchmarkClass, int index)
    {
        var output = OutputOf([PeakWorkingSetCaseCommand.Name, benchmarkClass, index.ToString(CultureInfo.InvariantCulture)]);
        var marks = output.Trim().Split(WorkloadFingerprintLines.ColumnSeparator);

        return new(Bytes(marks[0]), Bytes(marks[^1]));
    }

    // The `peak` verb's lines for one class, each split into its columns.
    public static List<string[]> PeakLinesOf(string benchmarkClass)
    {
        var output = OutputOf([PeakWorkingSetCommand.Name, benchmarkClass]);

        return [.. output.Split(LineBreaks, StringSplitOptions.RemoveEmptyEntries).Select(line => line.Split(WorkloadFingerprintLines.ColumnSeparator))];
    }

    public static long Bytes(string column) => long.Parse(column, CultureInfo.InvariantCulture);

    // The executable's output for the given arguments, once it has exited successfully.
    private static string OutputOf(IEnumerable<string> arguments)
    {
        using var verb = BenchmarksExecutable.Start(arguments);
        var output = verb.StandardOutput.ReadToEnd();
        var exited = verb.WaitForExit(TimeoutMilliseconds);

        Assert.True(exited && verb.ExitCode == PeakWorkingSetCommand.ExitSuccess, $"The peak verb failed: {verb.StandardError.ReadToEnd()}");

        return output;
    }
}
