using BenchmarkDotNet.Running;

namespace DSAExperimentation.Benchmarks;

// The `peak` verb: each named benchmark class's peak working set, one line per benchmark case - the class, its
// parameters, the arm, and the medians over several readings of the high-water mark once prepared and once the arm has
// run one call, with the rise between them (PeakWorkingSet). Each reading is taken alone, by the `peak-case` verb in a
// fresh run of this executable (PeakWorkingSetCaseCommand), since the mark never falls.
internal static class PeakWorkingSetCommand
{
    public const string Name = "peak";

    internal const int ExitSuccess = 0;
    internal const int UsageError = 2;
    internal const int ReadingFailed = 3;

    private const int Readings = 3;
    private const string Usage = "usage: peak <benchmark class> [<benchmark class>...]";

    public static bool IsAskedFor(string[] args) =>
        args.Length > 0 && string.Equals(args[0], Name, StringComparison.Ordinal);

    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        ArgumentNullException.ThrowIfNull(args);
        var names = args.Skip(1).ToList();

        if (UsageErrorIn(names) is { } usageError)
        {
            error.WriteLine(usageError);

            return UsageError;
        }

        return WriteReadings(names, output, error);
    }

    // What is wrong with the named classes: none named, or names that are no hand-written benchmark class.
    private static string? UsageErrorIn(List<string> names)
    {
        var known = PeakWorkingSetCaseCommand.KnownTypes();
        var unknown = names.Where(name => !known.ContainsKey(name)).ToList();

        if (names.Count == 0)
        {
            return Usage;
        }

        if (unknown.Count > 0)
        {
            return $"{Name}: no hand-written benchmark class named {string.Join(", ", unknown)}";
        }

        return null;
    }

    // Every case of the named classes, a line each as its readings finish; a failed reading ends the verb.
    private static int WriteReadings(List<string> names, TextWriter output, TextWriter error)
    {
        var known = PeakWorkingSetCaseCommand.KnownTypes();

        foreach (var name in names)
        {
            var cases = PeakWorkingSetCaseCommand.CasesOf(known[name]);

            for (var index = 0; index < cases.Count; index++)
            {
                if (MedianReading(name, index, error) is not { } reading)
                {
                    return ReadingFailed;
                }

                var line = LineOf(cases[index], reading);
                output.WriteLine(line);
            }
        }

        return ExitSuccess;
    }

    // The medians of several readings of one case, each taken alone; null if one fails.
    private static PeakWorkingSet.Reading? MedianReading(string name, int index, TextWriter error)
    {
        var readings = new List<PeakWorkingSet.Reading>(Readings);

        for (var reading = 0; reading < Readings; reading++)
        {
            if (PeakWorkingSetRun.ReadAlone(name, index, error) is not { } read)
            {
                return null;
            }

            readings.Add(read);
        }

        return new(Median(readings.Select(read => read.Prepared)), Median(readings.Select(read => read.Ran)));
    }

    private static long Median(IEnumerable<long> values)
    {
        var sorted = values.Order().ToList();

        return sorted[sorted.Count / 2];
    }

    // The case, its two marks and how far the call raised the mark.
    private static string LineOf(BenchmarkCase benchmarkCase, PeakWorkingSet.Reading reading)
    {
        var rise = reading.Ran - reading.Prepared;

        return string.Join(
            WorkloadFingerprintLines.ColumnSeparator,
            benchmarkCase.Descriptor.Type.FullName ?? benchmarkCase.Descriptor.Type.Name,
            WorkloadFingerprintLines.ParametersOf(benchmarkCase),
            benchmarkCase.Descriptor.WorkloadMethod.Name,
            reading.Prepared,
            reading.Ran,
            rise);
    }
}
