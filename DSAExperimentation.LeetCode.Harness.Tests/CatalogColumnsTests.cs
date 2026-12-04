using System.Text.Json.Nodes;
using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Solutions.ClimbingStairs;
using DSAExperimentation.LeetCode.Solutions.MergeIntervals;
using DSAExperimentation.LeetCode.Solutions.RectangleOverlap;
using DSAExperimentation.LeetCode.Solutions.TwoSum;
using DSAExperimentation.LeetCode.Harness.Tests.Probes;

namespace DSAExperimentation.LeetCode.Harness.Tests;

public sealed partial class CatalogColumnsTests
{
    private const string ClimbingStairsSlug = "climbing-stairs";
    private const string MoveZeroesSlug = "move-zeroes";

    // The 9,000,000-cell bound RectangleOverlapReach stated until P1.8-W2 removed it, kept here so the
    // comparison-set test below can restate the set the removed reach kept.
    private const long RemovedUnitGridReachCellCount = 9_000_000;

    [Fact]
    public void For_SolutionWithNoPromise_KeepsEveryCaseInCatalogOrder() =>
        Assert.Equal(
            LeetCodeCatalog.Cases(ClimbingStairsSlug).Select(InputTextOf),
            CatalogColumns.For(typeof(ClimbingStairsSolution), typeof(int)).Cases.Select(InputTextOf));

    // The question's own statement's bounds are a promise: Climbing Stairs states 1 <= n <= 45, so a
    // zero-stair case is outside it even though the question declares no promise type.
    [Fact]
    public void IsPromiseKept_ACaseOutsideTheStatementsBounds_IsNotKept()
    {
        var question = CatalogColumns.QuestionOf(typeof(ClimbingStairsSolution));
        var outside = new LeetCodeCase { Inputs = ["0"], ExpectedOutput = "1" };
        var inside = new LeetCodeCase { Inputs = ["3"], ExpectedOutput = "3" };

        Assert.False(CatalogColumns.IsPromiseKept(question, [typeof(int)], outside));
        Assert.True(CatalogColumns.IsPromiseKept(question, [typeof(int)], inside));
    }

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
            CatalogColumns.ForStrategy(typeof(ReachProbeSolution), null, typeof(ReachProbeReach), typeof(int)).Cases.Select(InputTextOf));
    }

    // Without a reach of its own, a strategy keeps every case the promise keeps, even one beyond another
    // strategy's reach.
    [Fact]
    public void ForStrategy_StrategyWithNoReach_KeepsACaseBeyondAnotherStrategysReach() =>
        Assert.Contains(
            CatalogColumns.ForStrategy(typeof(ReachProbeSolution), null, null, typeof(int)).Column<int>(0),
            stairs => !ReachProbeReach.IsWithin(stairs));

    // A strategy carrying a declared domain keeps only the cases the domain accepts, in its own run.
    [Fact]
    public void ForStrategy_StrategyCarryingADomain_KeepsExactlyItsDomainCases()
    {
        var within = LeetCodeCatalog.Cases(MoveZeroesSlug)
            .Where(testCase => MoveZeroesShortDomain.IsInDomain(testCase.Input<int[]>(0)))
            .Select(InputTextOf);

        Assert.Equal(
            within,
            CatalogColumns.ForStrategy(typeof(MoveZeroesDomainProbeSolution), typeof(MoveZeroesShortDomain), null, typeof(int[])).Cases.Select(InputTextOf));
    }

    // The comparison every generated arm runs leaves out a case any compared strategy's domain refuses, so
    // every arm still answers the same cases. The strategies' own runs, not the comparison, decide what
    // each one answers.
    [Fact]
    public void For_Comparison_LeavesOutACaseAnyComparedStrategysDomainRefuses()
    {
        var comparison = CatalogColumns.For(typeof(MoveZeroesDomainProbeSolution), typeof(int[]));

        Assert.All(comparison.Cases, testCase => Assert.True(MoveZeroesShortDomain.IsInDomain(testCase.Input<int[]>(0))));
        Assert.Contains(
            LeetCodeCatalog.Cases(MoveZeroesSlug),
            testCase => !MoveZeroesShortDomain.IsInDomain(testCase.Input<int[]>(0)));
    }

    // The other strategy of the solution carries no domain, so its own run includes the case the
    // restricted strategy's domain refuses: coverage is per strategy.
    [Fact]
    public void ForStrategy_StrategyWithNoDomain_KeepsACaseAnotherStrategysDomainRefuses()
    {
        var strategy = CatalogStrategy.Of(typeof(MoveZeroesDomainProbeSolution))
            .Single(candidate => candidate.Name == nameof(MoveZeroesDomainProbeSolution.MoveBySwaps));

        Assert.Contains(strategy.Columns().Cases, testCase => !MoveZeroesShortDomain.IsInDomain(testCase.Input<int[]>(0)));
    }

    [Fact]
    public void IsWithin_ReachTypeAndCase_IsTheReachsVerdictOnItsInputs()
    {
        var first = LeetCodeCatalog.Cases(ClimbingStairsSlug)[0];
        var expected = ReachProbeReach.IsWithin(first.Input<int>(0));
        var actual = CatalogColumns.IsWithin(typeof(ReachProbeReach), [typeof(int)], first);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void IsInDomain_DomainTypeAndCase_IsTheDomainsVerdictOnItsInputs()
    {
        var first = LeetCodeCatalog.Cases(MoveZeroesSlug)[0];
        var expected = MoveZeroesShortDomain.IsInDomain(first.Input<int[]>(0));
        var actual = CatalogColumns.IsInDomain(typeof(MoveZeroesShortDomain), [typeof(int[])], first);

        Assert.Equal(expected, actual);
    }

    // P1.8-W2: every comparison's case set is what it was before the harness read domains. A comparison
    // was the promise's cases within every compared strategy's reach; a domain narrower than every reach
    // would narrow it, and none is. Rectangle Overlap's unit-grid scan lost its 9,000,000-cell reach in
    // this item, and the six cases that reach left out are the six its declared domain refuses, so its
    // comparison keeps the same cases: the ones within the removed bound, restated here as the set that
    // was.
    [Fact]
    public void For_EveryEnrolledSolution_KeepsTheCasesItsComparisonKeptBefore()
    {
        foreach (var solution in CatalogStrategy.EnrolledSolutions())
        {
            var strategies = CatalogStrategy.Of(solution).Where(strategy => !strategy.IsDesign).ToList();

            if (strategies.Count == 0)
            {
                continue;
            }

            var cases = LeetCodeCatalog.Cases(CatalogColumns.QuestionOf(solution).TitleSlug);

            foreach (var strategy in strategies)
            {
                var before = cases
                    .Where(testCase => strategy.IsPromiseKept(testCase))
                    .Where(testCase => strategies.All(other => other.IsWithinReach(testCase)))
                    .Where(testCase => solution != typeof(RectangleOverlapSolution) || IsWithinTheRemovedUnitGridReach(testCase));

                Assert.Equal(
                    before.Select(InputTextOf),
                    CatalogColumns.For(solution, [.. strategy.InputTypes]).Cases.Select(InputTextOf));
            }
        }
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

    // The 9,000,000-cell bound RectangleOverlapReach stated, restated so the comparison-set test can say
    // the scan's comparison keeps exactly the cases the removed reach kept.
    private static bool IsWithinTheRemovedUnitGridReach(LeetCodeCase testCase) =>
        BoxCellCount(testCase) <= RemovedUnitGridReachCellCount;

    // The cell count of the box both rectangles fit in, as the removed reach measured it.
    private static long BoxCellCount(LeetCodeCase testCase)
    {
        var rec1 = testCase.Input<int[]>(0);
        var rec2 = testCase.Input<int[]>(1);

        return ((long)Math.Max(rec1[2], rec2[2]) - Math.Min(rec1[0], rec2[0]))
            * ((long)Math.Max(rec1[3], rec2[3]) - Math.Min(rec1[1], rec2[1]));
    }

    private static bool IsWithinTheProbesReach(LeetCodeCase testCase) => ReachProbeReach.IsWithin(testCase.Input<int>(0));

    private static bool IsWithinTheComparisonsReach(LeetCodeCase testCase) => ComparisonProbeReach.IsWithin(testCase.Input<int>(0));
}
