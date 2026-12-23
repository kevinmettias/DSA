using DSAExperimentation.Algorithms.Graphs.Matching;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Matching;

// Jonker-Volgenant shortest-augmenting-path assignment agrees with the Hungarian strategy.
public sealed class JonkerVolgenantTests
{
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

    private static int Cost(int[][] cost, int[] assignment) =>
        assignment.Select((column, row) => cost[row][column]).Sum();
}
