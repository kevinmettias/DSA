using System.Diagnostics;
using System.Runtime.InteropServices;

using BenchmarkDotNet.Running;

using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.Benchmarks.Tests.Baseline;

namespace DSAExperimentation.Benchmarks.Tests;

// A benchmark's workload must be the same in every process that builds it, or two runs comparing the
// same code time different inputs and their ratio means nothing (D9; the tuple HashSet order behind
// LC 3001's 23% A/A spread). BenchmarkDotNet builds [GlobalSetup] in a child process a report column
// cannot see into, so the only way to observe a per-process workload is to build it in two processes
// and compare. The classes that do differ cannot be made stable by this test, so each is listed below
// with why, and the test fails for any class not on the list (ARCHITECTURE 21.5).
public sealed partial class WorkloadFingerprintTests
{
    private const string BenchmarksAssembly = "DSAExperimentation.Benchmarks.dll";
    private const string UnwalkablePrefix = WorkloadFingerprint.UnwalkableMarker + ":";
    private const string ErrorPrefix = WorkloadFingerprint.ErrorMarker + ":";

    private const int ExitSuccess = 0;
    private const int FingerprintLength = 16;

    // A guard against a hung process, not a speed requirement. One pass took 102 s on the 16-core
    // development machine (2026-12-09), 49 s of it in SubstringIndexBenchmarks' four identical
    // preparations at 100,000 letters; on a shared CI runner the two passes at once, beside the rest
    // of the suite, outgrew the earlier five minutes once (run 48354020328) while still progressing.
    private const int TimeoutMinutes = 15;
    private const int MillisecondsPerMinute = 60_000;

    // Classes measured to build a different workload in each process. Each is a D item in
    // IMPROVEMENT-WORKLIST.md; removing its entry is how a fix is proved. They share one cause: the
    // prepared state holds a hash table - this repository's Set or HashMap, or a graph or design
    // system built over one - whose bucket layout, and the order a bucket-chain walk yields it in,
    // follows hash codes that .NET seeds afresh in every process.
    private static readonly IReadOnlyDictionary<string, string> KnownProcessDependent =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["DSAExperimentation.Benchmarks.ProblemSolutions.ConcatenatedWordsBenchmarks"] = "D16: a Set<string>'s bucket layout",
            ["DSAExperimentation.Benchmarks.ProblemSolutions.DesignMovieRentalSystemBenchmarks"] = "D17: a design system over HashMaps",
            ["DSAExperimentation.Benchmarks.ProblemSolutions.EncodeAndDecodeTinyURLBenchmarks"] = "D18: a HashMap-backed codec",
            ["DSAExperimentation.Benchmarks.ProblemSolutions.EscapeALargeMazeBenchmarks"] = "D19: a HashSet<(int, int)>'s bucket layout",
            ["DSAExperimentation.Benchmarks.ProblemSolutions.MaximumAreaRectangleWithPointConstraintsIBenchmarks"] = "D20: a Set<(int, int)>'s bucket layout",
            ["DSAExperimentation.Benchmarks.ProblemSolutions.OpenTheLockBenchmarks"] = "D22: a HashMap-backed lock graph",
            ["DSAExperimentation.Benchmarks.ProblemSolutions.PrefixAndSuffixSearchBenchmarks"] = "D23: a HashMap-built prefix/suffix index",
            ["DSAExperimentation.Benchmarks.ProblemSolutions.RaceCarBenchmarks"] = "D24: a HashMap-backed state graph",
            ["DSAExperimentation.Benchmarks.ProblemSolutions.SellingPiecesOfWoodBenchmarks"] = "D25: HashMaps keyed by ValueTuples",
            ["DSAExperimentation.Benchmarks.ProblemSolutions.SlidingPuzzleBenchmarks"] = "D26: a HashMap-backed state graph",
            ["DSAExperimentation.Benchmarks.ProblemSolutions.TimeBasedKeyValueStoreBenchmarks"] = "D27: a design system over a HashMap",
            ["DSAExperimentation.Benchmarks.ProblemSolutions.TweetCountsPerFrequencyBenchmarks"] = "D28: a design system over a HashMap",
            ["DSAExperimentation.Benchmarks.ProblemSolutions.WalkingRobotSimulationBenchmarks"] = "D29: a Set<(int, int)>'s bucket layout",
        };

    // Classes whose prepared fields FingerprintWalk cannot read. Each is listed with the reason, so a
    // class is never silently unjudged.
    private static readonly IReadOnlyDictionary<string, string> KnownUnwalkable =
        new Dictionary<string, string>(StringComparer.Ordinal);

    // The fingerprint and the preparation the verb's lines are built from, over one hand-written class.
    [Fact]
    public void Of_AHandWrittenCase_IsAStructuralHashOfWhatItsSetupBuilt()
    {
        var cases = CasesOf("BalancedTreeFold");
        var fingerprint = WorkloadFingerprint.Of(cases[0]);

        Assert.Equal(FingerprintLength, fingerprint.Length);
        Assert.NotEqual(fingerprint, WorkloadFingerprint.Of(cases[^1]));
    }

    // The instance a retained-size reading clears a field on: its parameter assigned and its setup run.
    [Fact]
    public void Prepare_AUseOnlyTwin_AssignsItsParameterAndRunsItsSetup()
    {
        var benchmarkCase = CasesOf("IntervalOverlapUse")[0];
        var prepared = Assert.IsType<IntervalOverlapUseBenchmarks>(WorkloadFingerprint.Prepare(benchmarkCase));

        Assert.Equal(benchmarkCase.Parameters.Items.Single().Value, prepared.Bookings);
        Assert.Equal(prepared.Bookings, prepared.Merged().Length);
    }

    [Fact]
    public void PreparationOf_TwoArmsPreparedAlike_IsOneValue()
    {
        var cases = CasesOf("BalancedTreeFold");

        Assert.Equal(WorkloadFingerprint.PreparationOf(cases[0]), WorkloadFingerprint.PreparationOf(cases[^1]));
    }

    [Fact]
    public void TwoProcesses_BuildTheSameFingerprints()
    {
        using var scratch = new ScratchDirectory();
        var firstPath = scratch.At("first.tsv");
        var secondPath = scratch.At("second.tsv");

        using var first = Start(firstPath);
        using var second = Start(secondPath);

        try
        {
            WaitFor(first, "first", firstPath);
            WaitFor(second, "second", secondPath);
        }
        finally
        {
            Kill(first);
            Kill(second);
        }

        var firstRun = Read(firstPath);
        var secondRun = Read(secondPath);

        Assert.Equal(Sorted(firstRun.Keys), Sorted(secondRun.Keys));

        var unexpectedDifferences = firstRun
            .Where(entry => secondRun[entry.Key] != entry.Value)
            .Where(entry => !KnownProcessDependent.ContainsKey(TypeOf(entry.Key)))
            .Select(entry => $"{entry.Key} builds two workloads: {entry.Value} in one process, {secondRun[entry.Key]} in another.")
            .ToList();

        Assert.True(unexpectedDifferences.Count == 0, string.Join(Environment.NewLine, unexpectedDifferences));

        var unexpectedUnwalkable = firstRun
            .Where(entry => entry.Value.StartsWith(UnwalkablePrefix, StringComparison.Ordinal))
            .Select(entry => TypeOf(entry.Key))
            .Distinct(StringComparer.Ordinal)
            .Where(type => !KnownUnwalkable.ContainsKey(type))
            .Select(type => $"{type} has fields FingerprintWalk cannot read.")
            .ToList();

        Assert.True(unexpectedUnwalkable.Count == 0, string.Join(Environment.NewLine, unexpectedUnwalkable));

        var errors = firstRun
            .Where(entry => entry.Value.StartsWith(ErrorPrefix, StringComparison.Ordinal))
            .Select(entry => entry.Key)
            .ToList();

        Assert.True(errors.Count == 0, $"these workloads could not be built: {string.Join(", ", errors)}");
    }

    // Both processes run at once: each is a complete pass over the corpus, and running them one after
    // the other would double the test's time.
    private static Process Start(string outputPath)
    {
        var start = new ProcessStartInfo(DotnetHost())
        {
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            UseShellExecute = false,
        };

        start.ArgumentList.Add(Path.Combine(AppContext.BaseDirectory, BenchmarksAssembly));
        start.ArgumentList.Add(WorkloadFingerprintsCommand.Name);
        start.ArgumentList.Add(outputPath);

        return Process.Start(start) ?? throw new InvalidOperationException("The fingerprint process could not be started.");
    }

    private static void WaitFor(Process process, string order, string outputPath)
    {
        if (!process.WaitForExit(TimeoutMinutes * MillisecondsPerMinute))
        {
            Kill(process);
            Assert.Fail(
                $"The {order} fingerprint process did not finish within {TimeoutMinutes} minutes; its last line was '{LastLineOf(outputPath)}'.");
        }

        var error = process.StandardError.ReadToEnd();
        Assert.True(process.ExitCode == ExitSuccess, $"The {order} fingerprint process exited with {process.ExitCode}: {error}");
    }

    private static string LastLineOf(string path) =>
        File.Exists(path) && File.ReadLines(path).LastOrDefault() is { } line ? line : "nothing";

    // The host `dotnet test` itself runs under: the SDK sets DOTNET_HOST_PATH for its children, and
    // the runtime directory's own host is three levels above it when that variable is absent.
    private static string DotnetHost()
    {
        if (Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") is { Length: > 0 } configured && File.Exists(configured))
        {
            return configured;
        }

        var root = Path.GetFullPath(Path.Combine(RuntimeEnvironment.GetRuntimeDirectory(), "..", "..", ".."));
        var host = Path.Combine(root, OperatingSystem.IsWindows() ? "dotnet.exe" : "dotnet");

        return File.Exists(host) ? host : "dotnet";
    }

    // The file's columns: the class, its parameters, the setups those parameters run, and the
    // fingerprint they built. One line per distinct preparation, so two arms prepared alike share a line.
    private static IReadOnlyDictionary<string, string> Read(string path) =>
        File.ReadAllLines(path)
            .Where(line => line.Length > 0)
            .Select(line => line.Split('\t'))
            .ToDictionary(
                parts => $"{parts[0]}\t{parts[1]}\t{parts[2]}",
                parts => parts[3],
                StringComparer.Ordinal);

    private static string TypeOf(string key) => key[..key.IndexOf('\t', StringComparison.Ordinal)];

    private static IReadOnlyList<BenchmarkCase> CasesOf(string benchmarkName) =>
        [.. BenchmarkConverter.TypeToBenchmarks(BenchmarkClass.Named(benchmarkName).Type, BenchmarkConfig.For([])).BenchmarksCases];

    private static IReadOnlyList<string> Sorted(IEnumerable<string> keys) =>
        [.. keys.OrderBy(key => key, StringComparer.Ordinal)];

    private static void Kill(Process process)
    {
        if (!process.HasExited)
        {
            process.Kill(entireProcessTree: true);
        }
    }
}
