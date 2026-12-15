using System.Diagnostics;
using System.Globalization;

namespace DSAExperimentation.Benchmarks;

// A peak working set reading taken alone (ARCHITECTURE 21.14): this executable started again with the `peak-case` verb,
// the class and the case's index, and the two marks it writes read back. A process's high-water mark never falls, so
// the `peak` verb takes every reading in a fresh run, where an earlier reading's mark cannot hide a later one.
internal static class PeakWorkingSetRun
{
    private const string DotnetHost = "dotnet";

    /// <summary>One reading of a case, taken alone in a fresh run of this executable.</summary>
    /// <param name="name">The case's class.</param>
    /// <param name="index">The case's index among its class's cases.</param>
    /// <param name="error">Where a failed reading is described.</param>
    /// <returns>The two marks, or null when the run failed or wrote something else.</returns>
    internal static PeakWorkingSet.Reading? ReadAlone(string name, int index, TextWriter error)
    {
        using var run = Process.Start(StartOf([PeakWorkingSetCaseCommand.Name, name, index.ToString(CultureInfo.InvariantCulture)]));

        if (run is null)
        {
            error.WriteLine($"{PeakWorkingSetCommand.Name}: {name} case {index} could not be started");

            return null;
        }

        var written = run.StandardOutput.ReadToEnd().Trim();
        run.WaitForExit();
        var exitedCleanly = run.ExitCode == PeakWorkingSetCommand.ExitSuccess;
        var reading = exitedCleanly ? MarksIn(written) : null;

        if (reading is null)
        {
            error.WriteLine($"{PeakWorkingSetCommand.Name}: {name} case {index} exited {run.ExitCode} writing '{written}'");
        }

        return reading;
    }

    // The running executable again: its apphost directly, or the dotnet host handed this assembly.
    private static ProcessStartInfo StartOf(IEnumerable<string> arguments)
    {
        var host = Environment.ProcessPath ?? DotnetHost;
        var start = new ProcessStartInfo(host) { RedirectStandardOutput = true, UseShellExecute = false };

        if (string.Equals(Path.GetFileNameWithoutExtension(host), DotnetHost, StringComparison.OrdinalIgnoreCase))
        {
            start.ArgumentList.Add(typeof(PeakWorkingSetRun).Assembly.Location);
        }

        foreach (var argument in arguments)
        {
            start.ArgumentList.Add(argument);
        }

        return start;
    }

    // The two marks a reading writes, or null when the line is not two byte counts.
    private static PeakWorkingSet.Reading? MarksIn(string written)
    {
        if (written.Split(WorkloadFingerprintLines.ColumnSeparator) is not [var prepared, var ran])
        {
            return null;
        }

        if (!long.TryParse(prepared, NumberStyles.None, CultureInfo.InvariantCulture, out var preparedBytes)
            || !long.TryParse(ran, NumberStyles.None, CultureInfo.InvariantCulture, out var ranBytes))
        {
            return null;
        }

        return new(preparedBytes, ranBytes);
    }
}
