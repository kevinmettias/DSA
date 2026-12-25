using BranchAndBoundSearch = DSAExperimentation.Recursion.BranchAndBound.BranchAndBound;
using DSAExperimentation.Recursion.BranchAndBound;

namespace DSAExperimentation.Tests.Recursion.BranchAndBound;

// The engine's whole answer against the space itself: random small knapsacks, the search's optimum
// compared with every subset's. The bound ignores the capacity, so it is admissible and loose - the
// case that makes a wrong prune observable. Its own class, apart from the hand cases, because it
// verifies the engine by an independent computation rather than pinning named answers.
public sealed partial class BranchAndBoundDifferentialTests
{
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
            Assert.Equal(result.Objective, ExhaustiveSearch.Search((Index: 0, Weight: 0, Value: 0), Knapsack(items, capacity)).Objective);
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
}
