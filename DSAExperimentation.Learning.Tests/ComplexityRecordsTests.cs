using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Pages;

namespace DSAExperimentation.Learning.Tests;

// The authored complexity records (O11): every strategy of the curated slices' problems has exactly
// one, each names a strategy that resolves, states both bounds, and uses exactly the variables it
// defines; and each slice problem's page carries its strategies' records. The records cover the two
// vertical slices and nothing more, as the owner's answer to P2.168 Q2 scopes them.
public sealed class ComplexityRecordsTests
{
    [Fact]
    public void EverySliceStrategy_HasExactlyOneRecord()
    {
        foreach (var solution in SliceProblems.All)
        {
            var recorded = ComplexityRecords.All
                .Where(record => record.Solution == solution)
                .Select(record => record.Method)
                .Order(StringComparer.Ordinal)
                .ToList();

            Assert.Equal(StrategySet.NamesIn(solution).Order(StringComparer.Ordinal), recorded);
        }
    }

    [Fact]
    public void EveryRecord_BelongsToASliceProblem() =>
        Assert.All(ComplexityRecords.All, record => Assert.Contains(record.Solution, SliceProblems.All));

    [Fact]
    public void EveryRecord_StatesBothBoundsAndItsAssumptions() =>
        Assert.All(ComplexityRecords.All, record =>
        {
            Assert.StartsWith("O(", record.Time, StringComparison.Ordinal);
            Assert.StartsWith("O(", record.AuxiliarySpace, StringComparison.Ordinal);
            Assert.True(Enum.IsDefined(record.Bound), $"{record.Method} names no known bound.");
            Assert.NotEmpty(record.Assumptions);
            Assert.NotEmpty(record.ComposedOf);
        });

    [Fact]
    public void EveryRecord_DefinesEveryVariableItUses() =>
        Assert.All(ComplexityRecords.All, record =>
            Assert.True(
                ComplexityRecords.UndefinedVariablesOf(record).Count == 0,
                $"{record.Method} uses {string.Join(", ", ComplexityRecords.UndefinedVariablesOf(record))} without defining it."));

    [Fact]
    public void EveryRecord_UsesEveryVariableItDefines() =>
        Assert.All(ComplexityRecords.All, record =>
            Assert.True(
                ComplexityRecords.UnusedVariablesOf(record).Count == 0,
                $"{record.Method} defines {string.Join(", ", ComplexityRecords.UnusedVariablesOf(record))} and never uses it."));

    [Fact]
    public void UndefinedVariablesOf_NamesAVariableUsedWithoutADefinition()
    {
        var record = new ComplexityRecord(
            typeof(object),
            nameof(ToString),
            "O(n k)",
            ComplexityBound.WorstCase,
            "O(log(max(n, 1)))",
            [new ComplexityVariable("n", "the input's length")],
            ["an assumption"],
            [new ComposedCost("an operation", "O(k)")]);

        Assert.Equal(["k"], ComplexityRecords.UndefinedVariablesOf(record));
        Assert.Empty(ComplexityRecords.UnusedVariablesOf(record));
    }

    [Fact]
    public void UnusedVariablesOf_NamesAVariableNoBoundUses()
    {
        var record = new ComplexityRecord(
            typeof(object),
            nameof(ToString),
            "O(n)",
            ComplexityBound.WorstCase,
            "O(1)",
            [new ComplexityVariable("n", "the input's length"), new ComplexityVariable("m", "never used")],
            ["an assumption"],
            [new ComposedCost("an operation", "O(n)")]);

        Assert.Equal(["m"], ComplexityRecords.UnusedVariablesOf(record));
    }

    [Fact]
    public void EverySliceProblemPage_CarriesItsStrategiesRecords()
    {
        var pages = ProblemPages.Render().ToDictionary(page => page.RelativePath, page => page.Content);

        foreach (var record in ComplexityRecords.All)
        {
            var page = pages[ProblemPages.RelativePathOf(record.Solution)];
            var section = page[page.IndexOf($"### {record.Method}\n", StringComparison.Ordinal)..];

            Assert.Contains($"- time: {record.Time}, ", section, StringComparison.Ordinal);
            Assert.Contains($"- auxiliary space: {record.AuxiliarySpace}\n", section, StringComparison.Ordinal);
        }
    }
}
