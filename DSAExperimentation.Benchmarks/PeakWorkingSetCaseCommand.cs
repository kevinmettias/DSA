using System.Globalization;

using BenchmarkDotNet.Running;

namespace DSAExperimentation.Benchmarks;

// The `peak-case` verb: one benchmark case's peak working set read in this process (PeakWorkingSet), its two marks
// written tab-separated, for the `peak` verb to read back (PeakWorkingSetRun). A case is named by its class and its
// index among the class's cases, which both verbs enumerate as BenchmarkDotNet does, so they agree on an index.
internal static class PeakWorkingSetCaseCommand
{
    public const string Name = "peak-case";

    private const string Usage = "usage: peak-case <benchmark class> <case index>";

    // The verb, the class and the index.
    private const int Arguments = 3;
    private const int ClassArgument = 1;
    private const int IndexArgument = 2;

    public static bool IsAskedFor(string[] args) =>
        args.Length > 0 && string.Equals(args[0], Name, StringComparison.Ordinal);

    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        ArgumentNullException.ThrowIfNull(args);

        if (CaseNamedBy(args) is not { } benchmarkCase)
        {
            error.WriteLine(Usage);

            return PeakWorkingSetCommand.UsageError;
        }

        var reading = PeakWorkingSet.Of(benchmarkCase);
        var line = string.Join(WorkloadFingerprintLines.ColumnSeparator, reading.Prepared, reading.Ran);
        output.WriteLine(line);

        return PeakWorkingSetCommand.ExitSuccess;
    }

    // The case the arguments name: a hand-written benchmark class, and an index among its cases.
    private static BenchmarkCase? CaseNamedBy(string[] args)
    {
        if (args.Length != Arguments)
        {
            return null;
        }

        var known = KnownTypes();

        if (!known.TryGetValue(args[ClassArgument], out var type))
        {
            return null;
        }

        var cases = CasesOf(type);
        var isIndex = int.TryParse(args[IndexArgument], NumberStyles.None, CultureInfo.InvariantCulture, out var index);

        if (!isIndex || index >= cases.Count)
        {
            return null;
        }

        return cases[index];
    }

    /// <summary>The hand-written benchmark classes, by name.</summary>
    /// <returns>Each class under its type name.</returns>
    internal static Dictionary<string, Type> KnownTypes() =>
        WorkloadFingerprintLines.Types().ToDictionary(type => type.Name, StringComparer.Ordinal);

    /// <summary>A class's benchmark cases, in the order BenchmarkDotNet enumerates them.</summary>
    /// <param name="type">The benchmark class.</param>
    /// <returns>One case per arm and parameter combination.</returns>
    internal static IReadOnlyList<BenchmarkCase> CasesOf(Type type) =>
        BenchmarkConverter.TypeToBenchmarks(type, BenchmarkConfig.For([])).BenchmarksCases;
}
