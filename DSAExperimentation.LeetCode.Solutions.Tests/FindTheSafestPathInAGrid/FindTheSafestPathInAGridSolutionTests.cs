using DSAExperimentation.LeetCode.Solutions.FindTheSafestPathInAGrid;

namespace DSAExperimentation.LeetCode.Solutions.Tests.FindTheSafestPathInAGrid;

// The value-vertex arm (L12 P2.7-W1e) is held to LeetCode's published examples, which
// CatalogCaseTests also judges; this file pins the arm on its own so the thresholded walk
// over GridSuccessors/GridVertices is stated here beside the solution's other strategies.
public sealed partial class FindTheSafestPathInAGridSolutionTests
{
    public static TheoryData<int[][], int> Cases =>
        new()
        {
            { [[0, 0, 0, 0, 1], [0, 0, 0, 0, 0], [0, 0, 0, 0, 0], [0, 0, 0, 0, 0], [1, 0, 0, 0, 0]], 3 },
            { [[1, 0, 0, 0], [0, 0, 0, 0], [0, 0, 0, 0], [0, 0, 0, 1]], 0 },
        };

    [Theory]
    [MemberData(nameof(Cases))]
    public void MaximumSafenessFactorByValueGridBfs_Cases_ReturnsTheWidestBottleneck(
        int[][] grid, int expected) =>
        Assert.Equal(expected, FindTheSafestPathInAGridSolution.MaximumSafenessFactorByValueGridBfs(grid));
}
