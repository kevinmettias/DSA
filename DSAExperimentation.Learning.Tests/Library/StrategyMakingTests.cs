using DSAExperimentation.Learning.Library;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Recursion.Recurrences;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;

namespace DSAExperimentation.Learning.Tests.Library;

public sealed class StrategyMakingTests
{
    // One problem, made in three ways that a page can put side by side.
    [Theory]
    [InlineData("MaxDepthByRecursion", nameof(StrategyWay.ByHand))]
    [InlineData("MaxDepthByTreeMetrics", nameof(StrategyWay.GivesParts))]
    [InlineData("MaxDepthByWrittenOutPathSum", nameof(StrategyWay.WrittenOut))]
    public void Of_AStrategyOfMaximumDepth_IsMadeInItsOwnWay(string strategy, string way) =>
        Assert.Equal(way, Making("MaximumDepthOfBinaryTreeSolution", strategy).Way.ToString());

    [Fact]
    public void Of_AStrategyThatAProgramWroteOut_NamesTheGeneralComputation() =>
        Assert.Equal(typeof(FoldRecurrence<,,,,>), Making("MaximumDepthOfBinaryTreeSolution", "MaxDepthByWrittenOutPathSum").WrittenFrom);

    // The height of a tree is a fold with an algebra of its own, and the page has to get there through the metric that names it.
    [Fact]
    public void Of_AMetricOfATree_ComesDownToTheFoldWithTheMetricsAlgebra()
    {
        var metric = Assert.Single(Making("MaximumDepthOfBinaryTreeSolution", "MaxDepthByTreeMetrics").Steps);
        var fold = Assert.Single(metric.Below);

        Assert.Equal("TreeMetrics.Height", metric.Name);
        Assert.Equal("TreeFold.Fold", fold.Name);
        Assert.Contains(fold.Parts, part => part.Place == "TAlgebra" && part.Part.GetGenericTypeDefinition() == typeof(HeightAlgebra<>));
    }

    // Each step chooses something the step before left open, down to the search that any order of visits runs.
    [Fact]
    public void Of_AShortestPath_ComesDownToTheGeneralSearch()
    {
        var steps = Making("NetworkDelayTimeSolution", "MinutesToReachAllByDijkstra").Steps.SelectMany(step => step.All).ToList();

        Assert.Equal(["ShortestPath.Dijkstra", "ShortestPath.Explore", "GraphSearch.Run"], steps.Select(step => step.Name));
        Assert.Contains(steps[2].Parts, part => part.ToString() == "WeightSum<·> as TExtension");
    }

    // The checks are handed over as delegates that static fields hold, and one of them joins sets.
    [Fact]
    public void Of_AStrategyThatReadsAStaticField_UsesWhatTheFieldIsMadeOf()
    {
        const string Solution = "MaximizeSpanningTreeStabilityWithUpgradesSolution";

        Assert.Contains(typeof(DisjointSet), Making(Solution, "MaxStabilityByDisjointSet").Uses);
        Assert.All(
            StrategySet.NamesIn(Problem(Solution)).Where(name => name != "MaxStabilityByDisjointSet"),
            name => Assert.DoesNotContain(typeof(DisjointSet), Making(Solution, name).Uses));
    }

    [Fact]
    public void OnePartAway_MaximumDepthAsASumOverPaths_IsTheDiameterAndTheMinimumDepth()
    {
        var problem = Problem("MaximumDepthOfBinaryTreeSolution");
        var neighbours = MadeProblems.All.OnePartAway(problem, StrategyMaking.Of(problem, "MaxDepthByPathSum"));

        Assert.Equal("TreeFold.Fold", neighbours?.Computation);
        Assert.Equal(["DiameterOfBinaryTreeSolution"], With("`PathSumAlgebra<·, MaxPlus<·>, ·, EqualWeight<·, ·>>` as `TAlgebra`"));
        Assert.Equal(["MinimumDepthOfBinaryTreeSolution"], With("`LeafPathSumAlgebra<·, MinPlus<·>, ·, EqualWeight<·, ·>>` as `TAlgebra`"));

        IEnumerable<string> With(string part) => neighbours!.By.Single(by => by.Part == part).Solutions.Select(solution => solution.Name);
    }

    // The type of the numbers is no difference between two problems.
    [Theory]
    [InlineData(typeof(HeightAlgebra<int>), typeof(HeightAlgebra<string>), true)]
    [InlineData(typeof(HeightAlgebra<int>), typeof(HeightAlgebra<>), true)]
    [InlineData(typeof(HeightAlgebra<int>), typeof(DiameterAlgebra<int>), false)]
    public void IsTheSamePartAs_LooksAtThePartAndNotAtWhatItIsAbout(Type first, Type second, bool same) =>
        Assert.Equal(same, new ChosenPart("TAlgebra", typeof(object), first).IsTheSamePartAs(new("TAlgebra", typeof(object), second)));

    private static StrategyMaking Making(string solution, string strategy) => StrategyMaking.Of(Problem(solution), strategy);

    private static Type Problem(string solution) => CuratedProblems.All.Single(type => type.Name == solution);
}
