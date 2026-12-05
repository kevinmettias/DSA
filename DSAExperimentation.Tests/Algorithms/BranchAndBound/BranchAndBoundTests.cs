using BranchAndBoundSearch = DSAExperimentation.Algorithms.BranchAndBound.BranchAndBound;
using DSAExperimentation.Algorithms.BranchAndBound;

namespace DSAExperimentation.Tests.Algorithms.BranchAndBound;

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

    // The engine's whole answer against the space itself: random small knapsacks, the search's optimum
    // compared with every subset's. The bound ignores the capacity, so it is admissible and loose - the
    // case that makes a wrong prune observable.
    [Fact]
    public void Search_RandomKnapsacks_AgreeWithEverySubset()
    {
        var random = new Random(20261205);

        for (var sample = 0; sample < 50; sample++)
        {
            var capacity = random.Next(1, 8);
            var items = Enumerable.Range(0, random.Next(0, 6))
                .Select(_ => (Weight: random.Next(1, 6), Value: random.Next(0, 10)))
                .ToArray();

            var expected = BestSubset(items, capacity);
            var result = BranchAndBoundSearch.Search(
                (Index: 0, Weight: 0, Value: 0),
                Knapsack(items, capacity));

            Assert.Equal(expected.HasValue, result.Found);
            Assert.Equal(expected ?? 0, -result.Objective);
        }
    }

    // Minimize the negated value: skip or take each item, and a set over capacity is not complete.
    private static BranchAndBoundSteps<(int Index, int Weight, int Value), int> Knapsack(
        (int Weight, int Value)[] items,
        int capacity) =>
        new BranchAndBoundSteps<(int Index, int Weight, int Value), int>(
            IsComplete: state => state.Index == items.Length,
            Evaluate: state => -state.Value,
            Bound: state => -(state.Value + items[state.Index..].Sum(item => item.Value)),
            Expand: state => TakeOrSkip(items, capacity, state));

    private static IEnumerable<(int Index, int Weight, int Value)> TakeOrSkip(
        (int Weight, int Value)[] items,
        int capacity,
        (int Index, int Weight, int Value) state)
    {
        var item = items[state.Index];

        if (state.Weight + item.Weight <= capacity)
        {
            yield return (state.Index + 1, state.Weight + item.Weight, state.Value + item.Value);
        }

        yield return (state.Index + 1, state.Weight, state.Value);
    }

    private static int? BestSubset((int Weight, int Value)[] items, int capacity)
    {
        var best = (int?)null;

        for (var subset = 0; subset < 1 << items.Length; subset++)
        {
            var weight = 0;
            var value = 0;

            for (var index = 0; index < items.Length; index++)
            {
                if ((subset & (1 << index)) != 0)
                {
                    weight += items[index].Weight;
                    value += items[index].Value;
                }
            }

            var feasibleAndBetter = weight <= capacity && (best is null || value > best);

            if (feasibleAndBetter)
            {
                best = value;
            }
        }

        return best;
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
