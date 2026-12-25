using BranchAndBoundSearch = DSAExperimentation.Algorithms.Search.BranchAndBound.BranchAndBound;
using DSAExperimentation.Algorithms.Search.BranchAndBound;
using DSAExperimentation.DataStructures.Graphs.ShortestPaths;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

namespace DSAExperimentation.Tests.Algorithms.Search.BranchAndBound;

// Branch-and-bound over a small cost-minimization space whose exact bound is known, so the optimum is
// pinned by hand and the pruning is observable: a tighter admissible bound expands fewer states and
// finds the same answer, and a seeded incumbent lowers the count without changing the optimum.
// responsibility: allow one record's tests: the engine's hand cases and the brute-force differential that verifies them belong to the same landing and read together.
public sealed partial class BranchAndBoundTests
{
    [Fact]
    public void Search_ASteppedCostSpace_FindsTheOptimum()
    {
        var result = BranchAndBoundSearch.Search((Remaining: 10, Cost: 0), Steps(new ExpansionCounter()));

        Assert.True(result.Found);
        Assert.Equal(5, result.Objective);
        Assert.Equal(0, result.Solution.Remaining);
        Assert.Equal(5, result.Solution.Cost);
    }

    [Fact]
    public void Search_ATighterBound_ExpandsFewerStatesForTheSameAnswer()
    {
        var exact = new ExpansionCounter();
        var loose = new ExpansionCounter();

        var exactResult = BranchAndBoundSearch.Search((Remaining: 14, Cost: 0), Steps(exact));
        var looseResult = BranchAndBoundSearch.Search((Remaining: 14, Cost: 0), Steps(loose, bound: _ => 0));

        Assert.Equal(exactResult.Objective, looseResult.Objective);
        Assert.True(exact.Expansions < loose.Expansions, $"{exact.Expansions} against {loose.Expansions}");
    }

    [Fact]
    public void Search_ASeededIncumbent_StillFindsTheOptimum()
    {
        var result = BranchAndBoundSearch.Search((Remaining: 10, Cost: 0), Steps(new ExpansionCounter(), initial: () => (0, 8)));

        Assert.True(result.Found);
        Assert.Equal(5, result.Objective);
    }

    [Fact]
    public void Search_ASeededIncumbentTheSpaceCannotBeat_IsTheAnswer()
    {
        var result = BranchAndBoundSearch.Search((Remaining: 10, Cost: 0), Steps(new ExpansionCounter(), initial: () => (0, 4)));

        Assert.True(result.Found);
        Assert.Equal(4, result.Objective);
        Assert.Equal((Remaining: 0, Cost: 4), result.Solution);
    }

    [Fact]
    public void Search_AnIncompleteInitialSolution_IsRefused()
    {
        var steps = Steps(new ExpansionCounter(), initial: () => (3, 1));

        Assert.Throws<ArgumentException>(() => BranchAndBoundSearch.Search((Remaining: 10, Cost: 0), steps));
    }

    [Fact]
    public void Search_ASpaceWithNoCompleteState_ReportsNone()
    {
        var steps = new BranchAndBoundSteps<int, int>(
            IsComplete: _ => false,
            Evaluate: _ => 0,
            Bound: _ => 0,
            Expand: _ => Array.Empty<int>());

        var result = BranchAndBoundSearch.Search(0, steps);

        Assert.False(result.Found);
    }

    [Fact]
    public void Search_ACompleteStartState_IsItsOwnAnswer()
    {
        var result = BranchAndBoundSearch.Search((Remaining: 0, Cost: 3), Steps(new ExpansionCounter()));

        Assert.True(result.Found);
        Assert.Equal(3, result.Objective);
    }

    // The frontier is the review's configurable component: any priority-queue witness gives the same
    // optimum, because only the pop order changes.
    [Fact]
    public void Search_WithADaryFrontier_GivesTheSameOptimum()
    {
        var result = BranchAndBoundSearch.Search(
            (Remaining: 10, Cost: 0),
            Steps(new ExpansionCounter()),
            new DaryHeap<((int Remaining, int Cost) State, int Bound), ByPriorityOrder<(int Remaining, int Cost), int>, DaryHeapIndex, GrowableIndexedBuffer<((int Remaining, int Cost) State, int Bound)>>(new DaryHeapIndex(4), new()));

        Assert.True(result.Found);
        Assert.Equal(5, result.Objective);
    }

    [Fact]
    public void Search_WithAPreloadedFrontier_Throws()
    {
        var frontier = new DaryHeap<((int Remaining, int Cost) State, int Bound), ByPriorityOrder<(int Remaining, int Cost), int>, DaryHeapIndex, GrowableIndexedBuffer<((int Remaining, int Cost) State, int Bound)>>(new DaryHeapIndex(4), new());
        frontier.Push((State: (Remaining: 10, Cost: 0), Bound: 0));

        Assert.Throws<ArgumentException>(() =>
            BranchAndBoundSearch.Search((Remaining: 10, Cost: 0), Steps(new ExpansionCounter()), frontier));
    }

    private sealed class ExpansionCounter
    {
        public int Expansions { get; set; }
    }

    // A cost-minimization space: each decision removes one or two items, each costs 1, and a state is
    // complete when none remain. The exact bound is the cost paid, since every remaining item costs at
    // least one more; a looser bound is admissible and prunes less.
    private static BranchAndBoundSteps<(int Remaining, int Cost), int> Steps(
        ExpansionCounter counter,
        Func<(int Remaining, int Cost), int>? bound = null,
        Func<(int Remaining, int Cost)>? initial = null) =>
        new BranchAndBoundSteps<(int Remaining, int Cost), int>(
            IsComplete: state => state.Remaining == 0,
            Evaluate: state => state.Cost,
            Bound: bound ?? (state => state.Cost),
            Expand: state => Expand(counter, state))
        {
            InitialSolution = initial,
        };

    private static IEnumerable<(int Remaining, int Cost)> Expand(
        ExpansionCounter counter,
        (int Remaining, int Cost) state)
    {
        counter.Expansions++;

        if (state.Remaining >= 2)
        {
            yield return (state.Remaining - 2, state.Cost + 1);
        }

        if (state.Remaining >= 1)
        {
            yield return (state.Remaining - 1, state.Cost + 1);
        }
    }
}
