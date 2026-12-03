using System.Runtime.CompilerServices;

namespace DSAExperimentation.Benchmarks.Tests.Generators;

// The catalog benchmark comparisons' baselines: the benchmark tier names each comparison's baseline in
// CatalogComparisons.cs, and the generator must mark that arm rather than the first one declared.
public sealed partial class CatalogBenchmarkGeneratorBaselineTests
{
    // The diagnostic the generator reports for a comparison whose baseline the table does not settle.
    private const string UnsettledBaseline = "DSACAT002";

    // The generated arm lines the baseline tests read, and the prefix every seeded table entry starts with.
    private const string LoopBaselineMark = "[global::BenchmarkDotNet.Attributes.Benchmark(Baseline = true)]\n    public int[] CountByLoop()";
    private const string RecursionBaselineMark = "[global::BenchmarkDotNet.Attributes.Benchmark(Baseline = true)]\n    public int[] CountByRecursion()";
    private const string BaselineEntryPrefix = "[assembly: CatalogBaseline(";
    private const string NameofCallPrefix = "nameof(";

    // Where the table sits, from the repository root this file's own path gives.
    private const string BenchmarksProjectFolder = "DSAExperimentation.Benchmarks";
    private const string CatalogFolder = "Catalog";
    private const string ComparisonTableFile = "CatalogComparisons.cs";
    private const string ParentFolder = "..";

    // A comparison of two arms whose table names the strategy declared first, as the seeded table does.
    private const string FirstStrategyProbe = """
        using DSAExperimentation.LeetCode;

        [assembly: DSAExperimentation.Benchmarks.Catalog.CatalogBaseline(
            typeof(DSAExperimentation.LeetCode.Solutions.Probe.ProbeSolution),
            nameof(DSAExperimentation.LeetCode.Solutions.Probe.ProbeSolution.CountByLoop))]

        namespace DSAExperimentation.LeetCode.Solutions.Probe
        {
            [LeetCodeQuestion("probe", LeetCodeAnswerOrder.AsWritten)]
            internal static class ProbeSolution
            {
                public static int CountByLoop(int[] values) => values.Length;

                public static int CountByRecursion(int[] values) => values.Length;
            }
        }
        """;

    // The same comparison with its baseline table naming the strategy declared second, which the first
    // declared no longer decides.
    private const string SecondBaselineProbe = """
        using DSAExperimentation.LeetCode;

        [assembly: DSAExperimentation.Benchmarks.Catalog.CatalogBaseline(
            typeof(DSAExperimentation.LeetCode.Solutions.Probe.ProbeSolution),
            nameof(DSAExperimentation.LeetCode.Solutions.Probe.ProbeSolution.CountByRecursion))]

        namespace DSAExperimentation.LeetCode.Solutions.Probe
        {
            [LeetCodeQuestion("probe", LeetCodeAnswerOrder.AsWritten)]
            internal static class ProbeSolution
            {
                public static int CountByLoop(int[] values) => values.Length;

                public static int CountByRecursion(int[] values) => values.Length;
            }
        }
        """;

    // The same two strategies declared in the other order, with the same baseline named, so a swap leaves
    // the baseline where the table put it.
    private const string SwappedStrategyProbe = """
        using DSAExperimentation.LeetCode;

        [assembly: DSAExperimentation.Benchmarks.Catalog.CatalogBaseline(
            typeof(DSAExperimentation.LeetCode.Solutions.Probe.ProbeSolution),
            nameof(DSAExperimentation.LeetCode.Solutions.Probe.ProbeSolution.CountByLoop))]

        namespace DSAExperimentation.LeetCode.Solutions.Probe
        {
            [LeetCodeQuestion("probe", LeetCodeAnswerOrder.AsWritten)]
            internal static class ProbeSolution
            {
                public static int CountByRecursion(int[] values) => values.Length;

                public static int CountByLoop(int[] values) => values.Length;
            }
        }
        """;

    // A comparison of two arms whose baseline the table never states.
    private const string UnstatedBaselineProbe = """
        using DSAExperimentation.LeetCode;

        namespace DSAExperimentation.LeetCode.Solutions.Probe
        {
            [LeetCodeQuestion("probe", LeetCodeAnswerOrder.AsWritten)]
            internal static class ProbeSolution
            {
                public static int CountByLoop(int[] values) => values.Length;

                public static int CountByRecursion(int[] values) => values.Length;
            }
        }
        """;

    // A table entry naming a strategy the comparison does not have.
    private const string WrongBaselineProbe = """
        using DSAExperimentation.LeetCode;

        [assembly: DSAExperimentation.Benchmarks.Catalog.CatalogBaseline(
            typeof(DSAExperimentation.LeetCode.Solutions.Probe.ProbeSolution),
            nameof(DSAExperimentation.LeetCode.Solutions.Probe.ProbeSolution.Halve))]

        namespace DSAExperimentation.LeetCode.Solutions.Probe
        {
            [LeetCodeQuestion("probe", LeetCodeAnswerOrder.AsWritten)]
            internal static class ProbeSolution
            {
                public static int CountByLoop(int[] values) => values.Length;

                public static int CountByRecursion(int[] values) => values.Length;

                public static int Halve(int value) => value / 2;
            }
        }
        """;

    // One arm is its own baseline, so it needs no entry.
    private const string OneArmProbe = """
        using DSAExperimentation.LeetCode;

        [LeetCodeQuestion("probe", LeetCodeAnswerOrder.AsWritten)]
        internal static class ProbeSolution
        {
            public static int CountByLoop(int[] values) => values.Length;
        }
        """;

    [Fact]
    public void Initialize_TableNamesTheFirstStrategy_MakesItTheBaseline() =>
        Assert.Contains(LoopBaselineMark, SourceOf(FirstStrategyProbe), StringComparison.Ordinal);

    // The table names the baseline, so naming a strategy declared later moves it off the first declared.
    [Fact]
    public void Initialize_TableNamesALaterStrategy_MakesItTheBaseline()
    {
        var source = SourceOf(SecondBaselineProbe);

        Assert.Contains(RecursionBaselineMark, source, StringComparison.Ordinal);
        Assert.DoesNotContain(LoopBaselineMark, source, StringComparison.Ordinal);
    }

    // The same baseline named with the strategies declared in the other order keeps it in place.
    [Fact]
    public void Initialize_TableNamesTheBaseline_SwappingTheDeclarationOrderLeavesItInPlace()
    {
        var source = SourceOf(SwappedStrategyProbe);

        Assert.Contains(LoopBaselineMark, source, StringComparison.Ordinal);
        Assert.DoesNotContain(RecursionBaselineMark, source, StringComparison.Ordinal);
    }

    [Fact]
    public void Initialize_ComparisonOfTwoArmsWithNoEntry_ReportsTheBaselineUnstated() =>
        Assert.Contains(GeneratorProbe.Generate(UnstatedBaselineProbe).Diagnostics, diagnostic => diagnostic.Id == UnsettledBaseline);

    [Fact]
    public void Initialize_EntryNamingNoArm_ReportsTheBaselineUnresolved() =>
        Assert.Contains(GeneratorProbe.Generate(WrongBaselineProbe).Diagnostics, diagnostic => diagnostic.Id == UnsettledBaseline);

    [Fact]
    public void Initialize_ComparisonOfOneArm_NeedsNoEntry() =>
        Assert.DoesNotContain(GeneratorProbe.Generate(OneArmProbe).Diagnostics, diagnostic => diagnostic.Id == UnsettledBaseline);

    // Every entry names its strategy with nameof, so a rename breaks the build rather than a string literal
    // drifting from the arm it names.
    [Fact]
    public void Initialize_EveryTableEntry_NamesItsStrategyWithNameof()
    {
        var entries = File.ReadAllLines(TablePath())
            .Where(line => line.StartsWith(BaselineEntryPrefix, StringComparison.Ordinal))
            .ToList();

        Assert.NotEmpty(entries);
        Assert.All(entries, entry => Assert.Contains(NameofCallPrefix, entry, StringComparison.Ordinal));
    }

    // The table's path from this file's own [CallerFilePath]: its file name stands for one folder level, so
    // the first ParentFolder cancels it and the next two reach the repository root.
    private static string TablePath([CallerFilePath] string sourceFilePath = "") =>
        Path.GetFullPath(Path.Combine(
            sourceFilePath,
            ParentFolder,
            ParentFolder,
            ParentFolder,
            BenchmarksProjectFolder,
            CatalogFolder,
            ComparisonTableFile));

    private static string SourceOf(string probe) => GeneratorProbe.Generate(probe).GeneratedTrees.Single().ToString();
}
