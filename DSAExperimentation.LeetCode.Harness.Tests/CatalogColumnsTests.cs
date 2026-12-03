using System.Text.Json.Nodes;
using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Solutions.ClimbingStairs;
using DSAExperimentation.LeetCode.Solutions.MergeIntervals;
using DSAExperimentation.LeetCode.Solutions.TwoSum;
using DSAExperimentation.LeetCode.Harness.Tests.Probes;

namespace DSAExperimentation.LeetCode.Harness.Tests;

public sealed partial class CatalogColumnsTests
{
    private const string ClimbingStairsSlug = "climbing-stairs";

    [Fact]
    public void For_SolutionWithNoPromise_KeepsEveryCaseInCatalogOrder() =>
        Assert.Equal(
            LeetCodeCatalog.Cases(ClimbingStairsSlug).Select(InputTextOf),
            CatalogColumns.For(typeof(ClimbingStairsSolution), typeof(int)).Cases.Select(InputTextOf));

    // LC 1 promises exactly one pair, and LeetCodeDataset's generated inputs do not always keep it.
    [Fact]
    public void For_SolutionWithAPromise_KeepsOnlyTheCasesThatKeepIt()
    {
        var columns = CatalogColumns.For(typeof(TwoSumSolution), typeof(int[]), typeof(int));
        var nums = columns.Column<int[]>(0);
        var targets = columns.Column<int>(1);

        Assert.All(Enumerable.Range(0, columns.Count), index => Assert.True(TwoSumPromise.IsKeptBy(nums[index], targets[index])));
    }

    // Climbing Stairs' catalog climbs to 45 stairs, so a reach of ten leaves some cases out and keeps others.
    // For is the comparison, so it keeps exactly the cases every strategy of the probe reaches.
    [Fact]
    public void For_Comparison_KeepsExactlyTheCasesWithinEveryStrategysReach()
    {
        var within = LeetCodeCatalog.Cases(ClimbingStairsSlug).Where(IsWithinTheProbesReach).Select(InputTextOf);

        Assert.Equal(within, CatalogColumns.For(typeof(ReachProbeSolution), typeof(int)).Cases.Select(InputTextOf));
    }

    // The benchmark tier's comparison reach applies after the strategies' own: five stairs here, narrower
    // than the strategies' ten.
    [Fact]
    public void ForComparison_ComparisonReach_KeepsExactlyItsOwnCases()
    {
        var within = LeetCodeCatalog.Cases(ClimbingStairsSlug).Where(IsWithinTheComparisonsReach).Select(InputTextOf);

        Assert.Equal(
            within,
            CatalogColumns.ForComparison(typeof(ReachProbeSolution), typeof(ComparisonProbeReach), typeof(int)).Cases.Select(InputTextOf));
    }

    // ForStrategy is one strategy's own run: only the reach it carries, never another strategy's and never
    // the benchmark tier's comparison reach.
    [Fact]
    public void ForStrategy_StrategyCarryingAReach_KeepsExactlyItsOwnReach()
    {
        var within = LeetCodeCatalog.Cases(ClimbingStairsSlug).Where(IsWithinTheProbesReach).Select(InputTextOf);

        Assert.Equal(
            within,
            CatalogColumns.ForStrategy(typeof(ReachProbeSolution), typeof(ReachProbeReach), typeof(int)).Cases.Select(InputTextOf));
    }

    // Without a reach of its own, a strategy keeps every case the promise keeps, even one beyond another
    // strategy's reach.
    [Fact]
    public void ForStrategy_StrategyWithNoReach_KeepsACaseBeyondAnotherStrategysReach() =>
        Assert.Contains(
            CatalogColumns.ForStrategy(typeof(ReachProbeSolution), null, typeof(int)).Column<int>(0),
            stairs => !ReachProbeReach.IsWithin(stairs));

    [Fact]
    public void IsWithin_ReachTypeAndCase_IsTheReachsVerdictOnItsInputs()
    {
        var first = LeetCodeCatalog.Cases(ClimbingStairsSlug)[0];
        var expected = ReachProbeReach.IsWithin(first.Input<int>(0));
        var actual = CatalogColumns.IsWithin(typeof(ReachProbeReach), [typeof(int)], first);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void For_FewerTypesThanACaseHasInputs_ThrowsInvalidOperationException() =>
        Assert.Throws<InvalidOperationException>(() => CatalogColumns.For(typeof(TwoSumSolution), typeof(int[])));

    [Fact]
    public void For_RecordsStandingForSeveralInputs_ReadsConsecutiveInputsIntoEach()
    {
        var columns = CatalogColumns.For(typeof(SpreadProbeSolution), typeof(ProbeCorners), typeof(ProbeCorners));
        var inputs = columns.Cases[0].Inputs.Select(int.Parse).ToArray();

        Assert.Equal(new ProbeCorners(inputs[4], inputs[5], inputs[6], inputs[7]), columns.Column<ProbeCorners>(1)[0]);
    }

    // A script lists one call per argument list, the constructor's first.
    [Fact]
    public void ForScripts_DesignQuestion_ReadsEachScriptsCallsBesideTheirArguments()
    {
        var columns = CatalogColumns.ForScripts(typeof(ScriptProbeSolution));

        Assert.Equal(columns.Column<string[]>(0)[0].Length, columns.Column<JsonArray>(1)[0].Count);
    }

    [Fact]
    public void Column_IntervalsAsPairs_ReadsEachIntervalAsAStartAndAnEnd()
    {
        var columns = CatalogColumns.For(typeof(MergeIntervalsSolution), typeof(IEnumerable<(int Start, int End)>));
        var first = LeetCodeCatalog.Cases("merge-intervals")[0].Input<int[][]>(0);

        Assert.Equal(first.Select(row => (row[0], row[1])), columns.Column<IEnumerable<(int Start, int End)>>(0)[0]);
    }

    [Fact]
    public void ValueAt_AnyCase_IsTheValueItsColumnHolds()
    {
        var columns = CatalogColumns.For(typeof(ClimbingStairsSolution), typeof(int));

        Assert.Equal(columns.Column<int>(0)[0], columns.ValueAt(0, 0));
    }

    [Fact]
    public void Count_AnyEnrolledSolution_CountsItsCases()
    {
        var columns = CatalogColumns.For(typeof(ClimbingStairsSolution), typeof(int));

        Assert.Equal(columns.Cases.Count, columns.Count);
    }

    [Fact]
    public void QuestionOf_EnrolledSolution_NamesItsQuestion() =>
        Assert.Equal(ClimbingStairsSlug, CatalogColumns.QuestionOf(typeof(ClimbingStairsSolution)).TitleSlug);

    [Fact]
    public void QuestionOf_TypeNamingNoQuestion_ThrowsInvalidOperationException() =>
        Assert.Throws<InvalidOperationException>(() => CatalogColumns.QuestionOf(typeof(CatalogColumnsTests)));

    // A case's inputs as one text: LeetCodeCase holds them as a list, which compares by reference.
    private static string InputTextOf(LeetCodeCase testCase) => string.Join(LeetCodeNotation.InputSeparator, testCase.Inputs);

    private static bool IsWithinTheProbesReach(LeetCodeCase testCase) => ReachProbeReach.IsWithin(testCase.Input<int>(0));

    private static bool IsWithinTheComparisonsReach(LeetCodeCase testCase) => ComparisonProbeReach.IsWithin(testCase.Input<int>(0));
}
