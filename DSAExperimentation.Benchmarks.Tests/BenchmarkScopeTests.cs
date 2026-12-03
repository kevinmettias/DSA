using System.Reflection;

namespace DSAExperimentation.Benchmarks.Tests;

// Every benchmark arm states the scope of its timed region (ARCHITECTURE 17.7, 21.5): either [BenchmarkScope]
// on the arm, as the generated catalog classes and the strategy-swap suites do, or the build-time classifier's
// entry for what the arm's body calls. An arm neither states nor is placed is a harness defect, because a
// number whose scope is unknown cannot say what it measured - and the classifier's own three rules are shown
// here to place one arm of each kind.
public sealed partial class BenchmarkScopeTests
{
    private const char ArmSeparator = '.';
    private const string EveryFlag = "Preparation+Validation+Execution+Output";

    // One hand-written arm of each kind the classifier places, and the scope it reports. The first calls a
    // solution strategy with LeetCode's raw input; the second replays a query on an object [GlobalSetup] built;
    // the third constructs its structure inside the timed call and replays on it; the fourth builds a table
    // from the input inside the timed call, as the factory-and-replay rule covers.
    [Theory]
    [InlineData("AddDigits.Arithmetic", "Preparation+Execution+Output")]
    [InlineData("ApplyDiscountEveryNOrders.LinearScanLookup", "Execution+Output")]
    [InlineData("AllOneDataStructure.BruteForceDictionaryScan", "Preparation+Execution+Output")]
    [InlineData("RangeSumQueryImmutable.FenwickTreeQuery", "Preparation+Execution+Output")]
    public void Arm_OfEachPlaceableKind_ReportsItsScope(string qualifiedArm, string expected)
    {
        var arm = ArmOf(qualifiedArm);

        Assert.Equal(expected, ScopeColumn.TextOf(arm));
    }

    // The check that makes the column trustworthy: no arm in the assembly - hand-written, strategy swap or
    // generated catalog class - is left "unstated".
    [Fact]
    public void EveryArm_StatesOrIsPlacedAsItsScope()
    {
        var unstated = BenchmarkClass.All
            .SelectMany(benchmark => benchmark.Arms.Select(arm => (benchmark.Type, Arm: arm)))
            .Where(pair => ScopeColumn.ScopeOf(pair.Arm) is null)
            .Select(pair => $"{pair.Type.Name}{ArmSeparator}{pair.Arm.Name}")
            .ToList();

        Assert.True(unstated.Count == 0, string.Join(Environment.NewLine, unstated));
    }

    // The vocabulary's own order: preparation, validation, execution, output, and never a flag outside it.
    [Fact]
    public void Format_EveryFlag_NamesItInVocabularyOrder() =>
        Assert.Equal(
            EveryFlag,
            ScopeColumn.Format(
                BenchmarkScope.Preparation | BenchmarkScope.Validation | BenchmarkScope.Execution | BenchmarkScope.Output));

    private static MethodInfo ArmOf(string qualifiedArm)
    {
        var separator = qualifiedArm.IndexOf(ArmSeparator, StringComparison.Ordinal);
        var benchmark = BenchmarkClass.Named(qualifiedArm[..separator]);

        return benchmark.Arms.Single(arm => arm.Name == qualifiedArm[(separator + 1)..]);
    }
}
