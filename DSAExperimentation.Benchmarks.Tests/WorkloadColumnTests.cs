using BenchmarkDotNet.Running;

using DSAExperimentation.Benchmarks.Catalog;
using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Harness;

namespace DSAExperimentation.Benchmarks.Tests;

// The Workload column states an arm's workload as a fact about the benchmark's code and its
// parameters, never as a reading of a name and never from a run (ARCHITECTURE 21.5). It is driven
// here the way BenchmarkDotNet drives it - over the cases discovery really builds - without running
// an arm.
public sealed partial class WorkloadColumnTests
{
    [Fact]
    public void WorkloadOf_GeneratedClass_StatesItsCatalogSnapshot()
    {
        var benchmark = BenchmarkClass.Named("AccountsMergeCatalog");
        var question = CatalogColumns.QuestionOf(SolutionOf(benchmark.Type));
        var expected = $"catalog {question.TitleSlug} ({LeetCodeCatalog.Cases(question.TitleSlug).Count} cases)";

        Assert.Equal(expected, TextOf(benchmark.Type));
    }

    [Fact]
    public void WorkloadOf_HandWrittenClass_StatesItsParametersAndEveryConstant()
    {
        var text = TextOf(BenchmarkClass.Named("BufferCapacity").Type);

        Assert.Equal("OperationCount=1000; const Headroom=1", text);
    }

    [Fact]
    public void WorkloadOf_ClassDeclaringNoConstant_StatesOnlyItsParameters()
    {
        var text = TextOf(BenchmarkClass.Named("BalancedTreeFold").Type);

        Assert.Equal("NodeCount=10000", text);
    }

    [Fact]
    public void For_AnyArguments_AddsTheWorkloadColumn() =>
        Assert.Contains(BenchmarkConfig.For([]).GetColumnProviders(), provider => provider is WorkloadColumnProvider);

    // The cases BenchmarkDotNet's own discovery builds for the class, at its first parameter set.
    private static string TextOf(Type benchmarkType)
    {
        var cases = BenchmarkConverter.TypeToBenchmarks(benchmarkType, BenchmarkConfig.For([])).BenchmarksCases;

        return WorkloadColumn.Instance.WorkloadOf(cases[0]);
    }

    private static Type SolutionOf(Type benchmarkType)
    {
        if (Activator.CreateInstance(benchmarkType) is ICatalogBenchmarks catalog)
        {
            return catalog.Solution;
        }

        throw new InvalidOperationException($"{benchmarkType.Name} is not a generated catalog benchmark class.");
    }
}
