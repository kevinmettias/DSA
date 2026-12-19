using System.Globalization;

using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.Benchmarks.Tests.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests;

// The retained-size lines: a class's fields with heap behind them, in declaration order and without the parameters'
// properties, and one line per parameter combination and field whose bytes are what that field alone holds - checked,
// through the `retained` verb in a process of its own, against the climb, whose structure is two arrays of one int per
// node.
[Collection(HeapReadingCollection.Name)]
public sealed partial class RetainedSizeLinesTests
{
    private const string ClimbingField = "_declaredClimbing";
    private const string NodesParameter = "Nodes=";
    private const int ArraysPerClimb = 2;

    // The structure's object and its two arrays' headers.
    private const int HeaderBytes = 128;

    // A guard against a hung process: the verb reads the ancestry twin in seconds.
    private const int TimeoutMilliseconds = 300_000;

    private static readonly char[] LineBreaks = ['\r', '\n'];

    private static readonly string[] IntervalTwinFields =
        ["_workload", "_probes", "_declaredMerged", "_declaredTree", "_declaredCoverageInRangeFenwick", "_declaredCoverageInSumRangeFenwick", "_declaredCoverageInLazySegment", "_declaredCoverageInDifferenceTrees", "_declaredListed"];

    // Read once for the class: every line prepares and collects five times a field.
    private static readonly Lazy<List<RetainedLine>> AncestryTwinLines = new(() =>
        [.. RetainedSizeLines.All([typeof(LowestCommonAncestorUseBenchmarks)], BenchmarkConfig.For([])).Select(RetainedLine.Parse)]);

    [Fact]
    public void FieldsOf_AUseOnlyTwin_IsItsStructuresInDeclarationOrder() =>
        Assert.Equal(IntervalTwinFields, RetainedSizeLines.FieldsOf(typeof(IntervalOverlapUseBenchmarks)).Select(field => field.Name));

    [Fact]
    public void All_TheAncestryTwin_OneLinePerCombinationAndField()
    {
        var lines = AncestryTwinLines.Value;
        var fields = RetainedSizeLines.FieldsOf(typeof(LowestCommonAncestorUseBenchmarks)).Count();

        Assert.Equal(LowestCommonAncestorUseBenchmarksTests.Workloads.Count() * fields, lines.Count);
    }

    // Read in a process of its own, the `retained` verb's: in the test host, the runner's threads allocate between the
    // two readings of a full-project run and move the exact figure, which a process doing nothing else does not.
    [Fact]
    public void All_TheClimbInItsOwnProcess_HoldsAParentAndADepthPerNode()
    {
        var climbs = VerbLinesOf(nameof(LowestCommonAncestorUseBenchmarks)).Where(line => line.Field == ClimbingField).ToList();

        Assert.NotEmpty(climbs);
        Assert.All(climbs, line => Assert.InRange(line.Bytes - ParentAndDepthBytes(line), 0, HeaderBytes));
    }

    // The `retained` verb's lines for one class, run in the benchmark executable.
    private static List<RetainedLine> VerbLinesOf(string benchmarkClass)
    {
        using var verb = BenchmarksExecutable.Start([RetainedSizesCommand.Name, benchmarkClass]);
        var output = verb.StandardOutput.ReadToEnd();
        var exited = verb.WaitForExit(TimeoutMilliseconds);

        Assert.True(exited && verb.ExitCode == RetainedSizesCommand.ExitSuccess, $"The retained verb failed: {verb.StandardError.ReadToEnd()}");

        return [.. output.Split(LineBreaks, StringSplitOptions.RemoveEmptyEntries).Select(RetainedLine.Parse)];
    }

    // One int per node in each of the parent and depth arrays, the node count read off the line's parameters.
    private static long ParentAndDepthBytes(RetainedLine line)
    {
        var nodes = line.Parameters.Split(WorkloadFingerprintLines.ParameterSeparator).Single(parameter => parameter.StartsWith(NodesParameter, StringComparison.Ordinal));

        return ArraysPerClimb * sizeof(int) * long.Parse(nodes[NodesParameter.Length..], CultureInfo.InvariantCulture);
    }

    // A line's parameters, field and bytes; its class is the one the test named.
    private readonly record struct RetainedLine(string Parameters, string Field, long Bytes)
    {
        // A line without four columns parses to no field and no bytes, which every test above then fails on.
        public static RetainedLine Parse(string line)
        {
            if (line.Split(WorkloadFingerprintLines.ColumnSeparator) is [_, var parameters, var field, var bytes])
            {
                return new(parameters, field, long.Parse(bytes, CultureInfo.InvariantCulture));
            }

            return default;
        }
    }
}
