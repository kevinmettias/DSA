using BranchAndBoundSearch = DSAExperimentation.Algorithms.Search.BranchAndBound.BranchAndBound;
using DSAExperimentation.Algorithms.Search.BranchAndBound;
using DSAExperimentation.DataStructures.Graphs.ShortestPaths;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

namespace DSAExperimentation.Tests.Algorithms.Search.BranchAndBound;

// The statically composed branch-and-bound engine (program S, R5): a rules struct for the same stepped cost
// space the delegate steps describe finds the same optimum, with and without a seeded incumbent, and an
// incomplete seed is refused as the steps' is.
public sealed partial class BranchAndBoundTests
{
    private const int Items = 10;
    private const int SeedCost = 7;

    [Fact]
    public void Search_UnderARulesStruct_FindsWhatTheStepsFind()
    {
        var bySteps = BranchAndBoundSearch.Search((Remaining: Items, Cost: 0), Steps(new ExpansionCounter()));

        var byRules = SearchByRules(new SteppedCostRules(HasSeed: false));
        var seeded = SearchByRules(new SteppedCostRules(HasSeed: true));

        Assert.Equal(bySteps, byRules);
        Assert.Equal(bySteps.Objective, seeded.Objective);
    }

    [Fact]
    public void Search_UnderARulesStruct_RefusesAnIncompleteSeed() =>
        Assert.Throws<ArgumentException>(() => SearchByRules(new SteppedCostRules(HasSeed: true, SeedIsComplete: false)));

    private static BranchAndBoundResult<(int Remaining, int Cost), int> SearchByRules(SteppedCostRules rules) =>
        BranchAndBoundSearch.Search<(int Remaining, int Cost), int, Heap<((int Remaining, int Cost) State, int Bound), ByPriorityOrder<(int Remaining, int Cost), int>>, SteppedCostRules>(
            (Items, 0), rules, new Heap<((int Remaining, int Cost) State, int Bound), ByPriorityOrder<(int Remaining, int Cost), int>>());

    // The stepped cost space as a rules struct: each decision removes one or two items at cost 1, the exact
    // bound is the cost paid, and the seed is a complete state of cost SeedCost - or, to test the refusal,
    // a state with items left.
    private readonly record struct SteppedCostRules(bool HasSeed, bool SeedIsComplete = true)
        : IBranchAndBoundRules<(int Remaining, int Cost), int>
    {
        public bool IsComplete((int Remaining, int Cost) state) => state.Remaining == 0;

        public int Evaluate((int Remaining, int Cost) state) => state.Cost;

        public int Bound((int Remaining, int Cost) state) => state.Cost;

        public IEnumerable<(int Remaining, int Cost)> Expand((int Remaining, int Cost) state) =>
            BranchAndBoundTests.Expand(new ExpansionCounter(), state);

        public bool TryGetInitialSolution(out (int Remaining, int Cost) solution)
        {
            solution = (SeedIsComplete ? 0 : 1, SeedCost);
            return HasSeed;
        }
    }
}
