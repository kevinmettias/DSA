using DSAExperimentation.Algorithms.Graphs.Flow;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Flow;

// Minimum-cost flow by successive shortest augmenting paths.
public sealed class MinCostFlowTests
{
    [Fact]
    public void Compute_SendsCheapestFlowFirst()
    {
        (int From, int To, long Capacity, long Cost)[] edges =
        [
            (0, 1, 2, 1),
            (1, 2, 2, 2),
            (0, 2, 1, 5),
        ];

        Assert.Equal(new MinCostFlowResult(2, 6), MinCostFlow.Compute(3, edges, 0, 2, 2));
        Assert.Equal(new MinCostFlowResult(3, 11), MinCostFlow.Compute(3, edges, 0, 2, 3));
        Assert.Equal(new MinCostFlowResult(3, 11), MinCostFlow.Compute(3, edges, 0, 2, 4));
    }
}
