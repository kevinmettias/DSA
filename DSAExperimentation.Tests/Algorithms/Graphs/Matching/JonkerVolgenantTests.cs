using DSAExperimentation.Algorithms.Graphs.Matching;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Matching;

// Jonker-Volgenant shortest-augmenting-path assignment agrees with the Hungarian strategy, and costs what the best
// of all permutations costs.
public sealed class JonkerVolgenantTests
{
    private const int Seed = 20261223;

    [Fact]
    public void AssignmentStrategies_MatchOnKnownCostMatrix()
    {
        int[][] cost =
        [
            [4, 1, 3],
            [2, 0, 5],
            [3, 2, 2],
        ];
        var hungarian = HungarianAssignment.Solve(cost);
        var jonker = JonkerVolgenantAssignment.Solve(cost);

        Assert.Equal(Cost(cost, hungarian), Cost(cost, jonker));
        Assert.Equal(5, Cost(cost, jonker));
        Assert.Equal(3, jonker.Distinct().Count());
    }

    [Fact]
    public void Solve_AnEarlierRowHoldsTheColumnALaterRowNeeds_ReassignsTheEarlierRow()
    {
        int[][] cost = [[1, 2], [1, 100]];

        Assert.Equal([1, 0], JonkerVolgenantAssignment.Solve(cost));
    }

    [Fact]
    public void Solve_RandomCostMatrices_CostsTheBestPermutation()
    {
        var random = new Random(Seed);
        for (var round = 0; round < 400; round++)
        {
            var size = random.Next(1, 7);
            var cost = Enumerable.Range(0, size)
                .Select(_ => Enumerable.Range(0, size).Select(_ => random.Next(0, 12)).ToArray())
                .ToArray();

            var assignment = JonkerVolgenantAssignment.Solve(cost);

            Assert.Equal(Enumerable.Range(0, size), assignment.Order());
            Assert.Equal(BestPermutationCost(cost, 0, new bool[size]), Cost(cost, assignment));
        }
    }

    [Fact]
    public void Solve_CostsNearTheIntegerLimit_DoesNotOverflow()
    {
        int[][] cost = [[int.MaxValue, 1, 0], [int.MaxValue, 0, 1], [0, int.MaxValue, int.MaxValue]];

        Assert.Equal([2, 1, 0], JonkerVolgenantAssignment.Solve(cost));
    }

    private static int BestPermutationCost(int[][] cost, int row, bool[] taken)
    {
        if (row == cost.Length)
        {
            return 0;
        }

        var best = int.MaxValue;
        for (var column = 0; column < cost.Length; column++)
        {
            if (taken[column])
            {
                continue;
            }

            taken[column] = true;
            best = Math.Min(best, cost[row][column] + BestPermutationCost(cost, row + 1, taken));
            taken[column] = false;
        }

        return best;
    }

    private static int Cost(int[][] cost, int[] assignment) =>
        assignment.Select((column, row) => cost[row][column]).Sum();
}
