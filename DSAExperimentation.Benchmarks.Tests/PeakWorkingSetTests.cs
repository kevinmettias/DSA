using BenchmarkDotNet.Running;

using DSAExperimentation.Benchmarks.ProblemSolutions;
using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests;

// The peak working set reading (ARCHITECTURE 21.14). A process's high-water mark never falls, so the reading that means
// something is taken alone, in a run of the benchmark executable: the bit matrix, whose ten thousand squared bits the
// arm builds inside the call, raises the mark by at least half their bytes, where the compressed runs over the same
// edges raise it by less than a quarter. In the test host only that a reading runs is checked: an arm whose structure
// its iteration setup alone builds runs once that setup has.
public sealed partial class PeakWorkingSetTests
{
    private const int LargeGraph = 10_000;
    private const int BitsPerByte = 8;
    private const int MatrixShareRaisedAtLeast = 2;
    private const int CompressedShareRaisedAtMost = 4;

    [Fact]
    public void Of_AnArmItsIterationSetupAloneBuildsFor_Runs()
    {
        var cases = PeakWorkingSetCaseCommand.CasesOf(typeof(NumberOfIntegersWithPopcountDepthEqualToKIIBenchmarks));

        Assert.NotEmpty(cases);
        Assert.All(cases, benchmarkCase => Assert.True(RiseOf(PeakWorkingSet.Of(benchmarkCase)) >= 0));
    }

    [Fact]
    public void Of_TheBitMatrixReadAlone_RaisesTheMarkByItsBits()
    {
        var matrixBytes = (long)LargeGraph * LargeGraph / BitsPerByte;

        var matrix = RiseOf(LargeGraphReadingOf(nameof(GraphRepresentationBenchmarks.BitMatrix)));
        var compressed = RiseOf(LargeGraphReadingOf(nameof(GraphRepresentationBenchmarks.Compressed)));

        Assert.True(matrix >= matrixBytes / MatrixShareRaisedAtLeast, $"the bit matrix raised the mark {matrix} bytes");
        Assert.True(compressed <= matrixBytes / CompressedShareRaisedAtMost, $"the compressed runs raised the mark {compressed} bytes");
    }

    private static long RiseOf(PeakWorkingSet.Reading reading) => reading.Ran - reading.Prepared;

    // One reading of an arm over the large graph, by the `peak-case` verb in a run of its own.
    private static PeakWorkingSet.Reading LargeGraphReadingOf(string arm)
    {
        var cases = PeakWorkingSetCaseCommand.CasesOf(typeof(GraphRepresentationBenchmarks));
        var index = cases.ToList().FindIndex(benchmarkCase => IsLargeGraphArm(benchmarkCase, arm));

        return PeakWorkingSetVerbs.CaseReadingOf(nameof(GraphRepresentationBenchmarks), index);
    }

    private static bool IsLargeGraphArm(BenchmarkCase benchmarkCase, string arm) =>
        benchmarkCase.Descriptor.WorkloadMethod.Name == arm
        && benchmarkCase.Parameters.Items.Any(parameter => parameter.Name == nameof(GraphRepresentationBenchmarks.Vertices) && Equals(parameter.Value, LargeGraph));
}
