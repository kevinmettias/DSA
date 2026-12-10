using BenchmarkDotNet.Running;

using DSAExperimentation.Benchmarks.Catalog;
using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests;

// The lines the `workload-fingerprints` verb writes (ARCHITECTURE 21.5): the class, its parameters,
// the setups they run, and the fingerprint they built, one line per distinct preparation.
public sealed partial class WorkloadFingerprintLinesTests
{
    private const int ClassColumn = 0;
    private const int ParametersColumn = 1;
    private const int FingerprintColumn = 3;
    private const int FingerprintLength = 16;

    [Fact]
    public void Types_EveryBenchmarkClass_IsHandWritten()
    {
        IReadOnlyList<Type> types = [.. WorkloadFingerprintLines.Types()];

        Assert.Contains(typeof(BufferCapacityBenchmarks), types);
        Assert.DoesNotContain(types, type => typeof(ICatalogBenchmarks).IsAssignableFrom(type));
    }

    [Fact]
    public void All_OneType_WritesOnlyThatTypesLines()
    {
        var name = NameOfBufferCapacity;
        IReadOnlyList<string> lines = [.. WorkloadFingerprintLines.All([typeof(BufferCapacityBenchmarks)], BenchmarkConfig.For([]))];

        Assert.NotEmpty(lines);
        Assert.All(lines, line => Assert.StartsWith(name, line, StringComparison.Ordinal));
    }

    [Fact]
    public void LineOf_ABenchmarkCase_StatesItsClassParametersPreparationAndFingerprint()
    {
        var benchmarkCase = CasesOfBufferCapacity()[0];
        var columns = WorkloadFingerprintLines.LineOf(benchmarkCase).Split(WorkloadFingerprintLines.ColumnSeparator);

        Assert.Equal(NameOfBufferCapacity, columns[ClassColumn]);
        Assert.Equal(WorkloadFingerprintLines.ParametersOf(benchmarkCase), columns[ParametersColumn]);
        Assert.Equal(FingerprintLength, columns[FingerprintColumn].Length);
    }

    // Two arms with one parameter value are prepared alike; another value is another preparation.
    [Fact]
    public void PreparationKey_ArmsSharingParameters_AreOneKey()
    {
        var cases = CasesOfBufferCapacity();
        var keysPerParameters = cases.GroupBy(WorkloadFingerprintLines.ParametersOf).Select(group => group.Select(WorkloadFingerprintLines.PreparationKey).Distinct().Count());

        Assert.All(keysPerParameters, count => Assert.Equal(1, count));
        Assert.Equal(cases.Select(WorkloadFingerprintLines.ParametersOf).Distinct().Count(), cases.Select(WorkloadFingerprintLines.PreparationKey).Distinct().Count());
    }

    [Fact]
    public void ParametersOf_ABenchmarkCase_NamesEachParameterAndItsValue()
    {
        var parameters = WorkloadFingerprintLines.ParametersOf(CasesOfBufferCapacity()[0]);

        Assert.StartsWith("OperationCount=", parameters, StringComparison.Ordinal);
    }

    private static string NameOfBufferCapacity =>
        typeof(BufferCapacityBenchmarks).FullName ?? nameof(BufferCapacityBenchmarks);

    private static IReadOnlyList<BenchmarkCase> CasesOfBufferCapacity() =>
        [.. BenchmarkConverter.TypeToBenchmarks(typeof(BufferCapacityBenchmarks), BenchmarkConfig.For([])).BenchmarksCases];
}
