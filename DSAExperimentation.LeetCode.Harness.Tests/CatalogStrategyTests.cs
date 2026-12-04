using System.Reflection;
using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Harness.Tests.Probes;
using DSAExperimentation.LeetCode.Solutions.TwoSum;

namespace DSAExperimentation.LeetCode.Harness.Tests;

public sealed partial class CatalogStrategyTests
{
    [Fact]
    public void SolutionsAssembly_ByName_IsTheAssemblyDeclaringTheSolutions() =>
        Assert.Same(typeof(TwoSumSolution).Assembly, CatalogStrategy.SolutionsAssembly);

    [Fact]
    public void EnrolledSolutions_AfterDiscovery_IncludeEverySolutionThatNamesItsQuestion() =>
        Assert.Contains(typeof(TwoSumSolution), CatalogStrategy.EnrolledSolutions());

    [Fact]
    public void Of_EnrolledSolution_FindsItsStrategiesInDeclarationOrder() =>
        Assert.Equal(
            [nameof(TwoSumSolution.TryFindIndicesByBruteForce), nameof(TwoSumSolution.TryFindIndicesByHashMap)],
            CatalogStrategy.Of(typeof(TwoSumSolution)).Select(strategy => strategy.Name));

    [Fact]
    public void Of_StrategyNoCaseCanFeed_ThrowsInvalidOperationException() =>
        Assert.Throws<InvalidOperationException>(() => CatalogStrategy.Of(typeof(UnreadableProbeSolution)));

    [Fact]
    public void Of_MethodNamingNoStrategy_LeavesItOut() =>
        Assert.DoesNotContain(nameof(CountingProbeSolution.Halve), CatalogStrategy.Of(typeof(CountingProbeSolution)).Select(strategy => strategy.Name));

    [Fact]
    public void Of_StrategyCallingALocalFunction_FindsTheStrategyAlone()
    {
        var names = CatalogStrategy.Of(typeof(LocalFunctionProbeSolution)).Select(strategy => strategy.Name);

        Assert.Equal([nameof(LocalFunctionProbeSolution.CountByHelper)], names);
    }

    [Fact]
    public void AnswerTo_StrategyAnsweringInPlace_AnswersWithItsInputAsTheCallLeftIt()
    {
        var strategy = CatalogStrategy.Of(typeof(InPlaceProbeSolution)).Single();
        var columns = strategy.Columns();

        var answer = strategy.AnswerTo(columns, 0);

        Assert.Equal(columns.Cases[0].ExpectedOutput, answer.ToJsonString());
    }

    [Fact]
    public void AnswerTo_TryMethodAnsweringInPlace_AnswersWithItsInputNotItsResult()
    {
        var strategy = CatalogStrategy.Of(typeof(TryInPlaceProbeSolution)).Single();
        var columns = strategy.Columns();

        var answer = strategy.AnswerTo(columns, 0);

        Assert.Equal(columns.Cases[0].ExpectedOutput, answer.ToJsonString());
    }

    [Fact]
    public void Of_DesignSolution_FindsTheFactoriesThatMakeItsInstance() =>
        Assert.Equal([nameof(ScriptProbeSolution.CreateByDictionary)], CatalogStrategy.Of(typeof(ScriptProbeSolution)).Select(strategy => strategy.Name));

    // LRU Cache's example on a map that never evicts: it answers as the cache does except for get(2) after
    // put(3, 3), which the cache had evicted and the map still holds.
    [Fact]
    public void AnswerTo_DesignStrategy_ReplaysTheCasesScriptOnTheInstanceItMakes()
    {
        var strategy = CatalogStrategy.Of(typeof(ScriptProbeSolution)).Single();
        var columns = strategy.Columns();

        Assert.Equal("[null,null,null,1,null,2,null,1,3,4]", strategy.AnswerTo(columns, 0).ToJsonString());
    }

    [Fact]
    public void Solution_AnyStrategy_IsTheClassThatDeclaresIt() =>
        Assert.All(CatalogStrategy.Of(typeof(TwoSumSolution)), strategy => Assert.Equal(typeof(TwoSumSolution), strategy.Solution));

    [Fact]
    public void Name_AnyStrategy_IsItsMethodsName() =>
        Assert.Equal(nameof(CountingProbeSolution.CountByLoop), CatalogStrategy.Of(typeof(CountingProbeSolution)).Single().Name);

    [Fact]
    public void Columns_EnrolledStrategy_ReadsTheCatalogsCasesIntoItsInputs() =>
        Assert.NotEmpty(CatalogStrategy.Of(typeof(TwoSumSolution))[0].Columns().Column<int[]>(0));

    // A strategy's own run applies only its own reach: the one carrying the probe's keeps the shorter
    // flights, and the one carrying none keeps every case, including those beyond the other's.
    [Fact]
    public void Columns_StrategyCarryingAReach_KeepsExactlyItsOwnReach()
    {
        var within = LeetCodeCatalog.Cases("climbing-stairs")
            .Where(testCase => ReachProbeReach.IsWithin(testCase.Input<int>(0)))
            .Select(testCase => testCase.Inputs[0]);

        Assert.Equal(
            within,
            CatalogStrategy.Of(typeof(ReachProbeSolution)).Single(strategy => strategy.Name == nameof(ReachProbeSolution.WaysByCounting)).Columns().Cases.Select(testCase => testCase.Inputs[0]));
    }

    [Fact]
    public void Columns_StrategyWithNoReach_KeepsACaseBeyondAnotherStrategysReach() =>
        Assert.Contains(
            CatalogStrategy.Of(typeof(ReachProbeSolution)).Single(strategy => strategy.Name == nameof(ReachProbeSolution.WaysByAdding)).Columns().Column<int>(0),
            stairs => !ReachProbeReach.IsWithin(stairs));

    // Adding a second, reach-limited strategy to the solution leaves the first strategy's own case list
    // identical: a slower strategy can never reduce another's correctness coverage.
    [Fact]
    public void Columns_FirstStrategyAlone_KeepsTheSameCasesAsWithASecondReachLimitedStrategy()
    {
        var alone = CatalogStrategy.Of(typeof(ReachOnlyProbeSolution)).Single();
        var withSecond = CatalogStrategy.Of(typeof(ReachProbeSolution)).Single(strategy => strategy.Name == nameof(ReachProbeSolution.WaysByCounting));

        Assert.Equal(alone.Columns().Cases.Select(testCase => testCase.Inputs[0]), withSecond.Columns().Cases.Select(testCase => testCase.Inputs[0]));
    }

    [Fact]
    public void Of_StrategyCarryingTwoReaches_ThrowsNamingIt()
    {
        var thrown = Assert.Throws<InvalidOperationException>(() => CatalogStrategy.Of(typeof(DoubleReachProbeSolution)));

        Assert.Contains(nameof(DoubleReachProbeSolution.DoubleByCounting), thrown.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Reach_StrategyCarryingOne_IsTheReachTypeItsAttributeNames()
    {
        var strategy = CatalogStrategy.Of(typeof(ReachProbeSolution)).Single(candidate => candidate.Name == nameof(ReachProbeSolution.WaysByCounting));

        Assert.Equal(typeof(ReachProbeReach), strategy.Reach);
    }

    [Fact]
    public void Domain_StrategyCarryingOne_IsTheDomainTypeItsAttributeNames()
    {
        var strategy = RestrictedDomainStrategy();

        Assert.Equal(typeof(MoveZeroesShortDomain), strategy.Domain);
    }

    [Fact]
    public void Domain_StrategyCarryingNone_IsNull() =>
        Assert.All(CatalogStrategy.Of(typeof(TwoSumSolution)), strategy => Assert.Null(strategy.Domain));

    // A second domain on one strategy is refused at compile time by the attribute's own usage, not by the
    // harness at run time, so no probe can carry two.
    [Fact]
    public void LeetCodeDomainAttribute_SecondOnOneStrategy_IsRefusedByName()
    {
        // Every attribute type carries AttributeUsage; its absence is the one thing this test would fail to
        // read, so it names that failure rather than asserting the value is present.
        var usage = typeof(LeetCodeDomainAttribute).GetCustomAttribute<AttributeUsageAttribute>()
            ?? throw new InvalidOperationException("LeetCodeDomainAttribute carries no AttributeUsage.");

        Assert.False(usage.AllowMultiple);
        Assert.Equal(AttributeTargets.Method, usage.ValidOn);
    }

    // The domain a strategy's own run keeps every case of is the domain its cases were read from: a case
    // outside it is not in the run at all, and no case the run kept is refused.
    [Fact]
    public void IsInDomain_EachCaseOfTheStrategysOwnRun_Holds()
    {
        var strategy = RestrictedDomainStrategy();

        Assert.All(strategy.Columns().Cases, testCase => Assert.True(strategy.IsInDomain(testCase)));
    }

    [Fact]
    public void IsEligibleFor_CaseBeyondTheStrategysDomain_IsFalse()
    {
        var strategy = RestrictedDomainStrategy();
        var outside = LeetCodeCatalog.Cases("move-zeroes")
            .First(testCase => !MoveZeroesShortDomain.IsInDomain(testCase.Input<int[]>(0)));

        Assert.False(strategy.IsInDomain(outside));
        Assert.False(strategy.IsEligibleFor(outside));
    }

    // The reach a strategy carries is the one its own run applies, so every case that run keeps is within it.
    [Fact]
    public void IsWithinReach_EachCaseOfTheStrategysOwnRun_Holds()
    {
        var strategy = CatalogStrategy.Of(typeof(ReachProbeSolution)).Single(candidate => candidate.Name == nameof(ReachProbeSolution.WaysByCounting));
        var columns = strategy.Columns();

        Assert.All(columns.Cases, testCase =>
        {
            var within = strategy.IsWithinReach(testCase);
            Assert.True(within);
        });
    }

    // LC 1's first example: nums [2,7,11,15], target 9, answered by indices 0 and 1.
    [Fact]
    public void AnswerTo_TryStrategy_AnswersTheOutputsItFound()
    {
        var strategy = CatalogStrategy.Of(typeof(TwoSumSolution))[0];
        var columns = strategy.Columns();
        var first = Enumerable.Range(0, columns.Count).First(index => columns.Cases[index].Inputs[0] == "[2,7,11,15]");

        Assert.Equal("[0,1]", strategy.AnswerTo(columns, first).ToJsonString());
    }

    // The strategy reverses the list it reads and writes the values back, so the values say nothing changed
    // while the links did: the node walk catches the relink.
    [Fact]
    public void InputChangesOf_StrategyRelinkingAndRestoringValues_NamesTheList()
    {
        var strategy = StrategyOf(nameof(RelinkingProbeSolution.CountByRelinkAndRestore));
        var changes = strategy.InputChangesOf(strategy.Columns(), 0);

        Assert.False(strategy.MayRewriteInputs);
        Assert.Contains("head", changes);
    }

    [Fact]
    public void AnswerToAndInputChanges_StrategyRelinkingAndRestoringValues_ReportsTheList()
    {
        var strategy = StrategyOf(nameof(RelinkingProbeSolution.CountByRelinkAndRestore));
        var columns = strategy.Columns();

        Assert.Contains("head", strategy.AnswerToAndInputChanges(columns, 0).ChangedInputs);
    }

    [Fact]
    public void AnswerToAndInputChanges_StrategyThatStatesItsRewrite_ReportsNoChange()
    {
        var strategy = StrategyOf(nameof(RelinkingProbeSolution.CountByDeclaredRelinkAndRestore));
        var columns = strategy.Columns();

        Assert.True(strategy.MayRewriteInputs);
        Assert.Empty(strategy.AnswerToAndInputChanges(columns, 0).ChangedInputs);
    }

    [Fact]
    public void InputChangesOf_StrategyLeavingItsInput_ReportsNone()
    {
        var strategy = CatalogStrategy.Of(typeof(KeepingProbeSolution)).Single();
        var changes = strategy.InputChangesOf(strategy.Columns(), 0);

        Assert.Empty(changes);
    }

    private static CatalogStrategy StrategyOf(string name) =>
        CatalogStrategy.Of(typeof(RelinkingProbeSolution)).Single(strategy => strategy.Name == name);

    private static CatalogStrategy RestrictedDomainStrategy() =>
        CatalogStrategy.Of(typeof(MoveZeroesDomainProbeSolution))
            .Single(strategy => strategy.Name == nameof(MoveZeroesDomainProbeSolution.MoveByRestrictedCompaction));
}
