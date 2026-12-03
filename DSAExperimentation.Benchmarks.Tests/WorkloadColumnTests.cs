using BenchmarkDotNet.Running;

using DSAExperimentation.Benchmarks.Catalog;
using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Harness;

namespace DSAExperimentation.Benchmarks.Tests;

// The Workload column states an arm's workload as a fact about the benchmark's code and its
// parameters, never as a reading of a name (ARCHITECTURE 21.5): the specification first, and beside
// it the realized fingerprint of what [GlobalSetup] built. It is driven here the way BenchmarkDotNet
// drives it - over the cases discovery really builds - without running an arm.
public sealed partial class WorkloadColumnTests
{
    private const string FingerprintSeparator = "; fingerprint ";
    private const int FingerprintLength = 16;

    [Fact]
    public void WorkloadOf_GeneratedClass_StatesItsCatalogSnapshotAndFingerprint()
    {
        var benchmark = BenchmarkClass.Named("AccountsMergeCatalog");
        var question = CatalogColumns.QuestionOf(SolutionOf(benchmark.Type));
        var expected = $"catalog {question.TitleSlug} ({LeetCodeCatalog.Cases(question.TitleSlug).Count} cases)";
        var (specification, fingerprint) = Split(TextOf(benchmark.Type));

        Assert.Equal(expected, specification);
        AssertHexFingerprint(fingerprint);
    }

    [Fact]
    public void WorkloadOf_HandWrittenClass_StatesItsParametersItsConstantsAndAFingerprint()
    {
        var (specification, fingerprint) = Split(TextOf(BenchmarkClass.Named("BufferCapacity").Type));

        Assert.Equal("OperationCount=1000; const Headroom=1", specification);
        AssertHexFingerprint(fingerprint);
    }

    [Fact]
    public void WorkloadOf_ClassDeclaringNoConstant_StatesOnlyItsParametersAndAFingerprint()
    {
        var (specification, fingerprint) = Split(TextOf(BenchmarkClass.Named("BalancedTreeFold").Type));

        Assert.Equal("NodeCount=10000", specification);
        AssertHexFingerprint(fingerprint);
    }

    // The fingerprint is of the input, not of the specification: the same class at a size that builds
    // a different tree hashes differently, and the same case built twice hashes the same.
    [Fact]
    public void WorkloadFingerprint_SameClassAtAnotherSize_Differs()
    {
        var cases = CasesOf("BalancedTreeFold");
        var small = WorkloadFingerprint.Of(cases[0]);
        var large = WorkloadFingerprint.Of(cases[^1]);

        Assert.NotEqual(small, large);
    }

    [Fact]
    public void WorkloadFingerprint_SameCaseBuiltTwice_IsEqual()
    {
        var cases = CasesOf("BalancedTreeFold");

        Assert.Equal(WorkloadFingerprint.Of(cases[0]), WorkloadFingerprint.Of(cases[0]));
    }

    [Fact]
    public void For_AnyArguments_AddsTheWorkloadColumn() =>
        Assert.Contains(BenchmarkConfig.For([]).GetColumnProviders(), provider => provider is WorkloadColumnProvider);

    // The cases BenchmarkDotNet's own discovery builds for the class, at its first parameter set.
    private static string TextOf(Type benchmarkType) =>
        WorkloadColumn.Instance.WorkloadOf(CasesOf(benchmarkType)[0]);

    private static IReadOnlyList<BenchmarkCase> CasesOf(string benchmarkName) =>
        CasesOf(BenchmarkClass.Named(benchmarkName).Type);

    private static IReadOnlyList<BenchmarkCase> CasesOf(Type benchmarkType) =>
        [.. BenchmarkConverter.TypeToBenchmarks(benchmarkType, BenchmarkConfig.For([])).BenchmarksCases];

    private static (string Specification, string Fingerprint) Split(string workload)
    {
        var index = workload.LastIndexOf(FingerprintSeparator, StringComparison.Ordinal);

        return (workload[..index], workload[(index + FingerprintSeparator.Length)..]);
    }

    private static void AssertHexFingerprint(string fingerprint) =>
        Assert.True(
            fingerprint.Length == FingerprintLength
                && fingerprint.All(character => character is >= '0' and <= '9' or >= 'a' and <= 'f'),
            $"'{fingerprint}' is not a {FingerprintLength}-digit lowercase hexadecimal fingerprint.");

    private static Type SolutionOf(Type benchmarkType)
    {
        if (Activator.CreateInstance(benchmarkType) is ICatalogBenchmarks catalog)
        {
            return catalog.Solution;
        }

        throw new InvalidOperationException($"{benchmarkType.Name} is not a generated catalog benchmark class.");
    }
}
