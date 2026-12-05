using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The reduce algebra the representation experiment's reduce arms share: the empty tree, then each
// entered node counted once and its depth plus one taken as a height when it is the deepest yet.
public sealed partial class HeightAndSizeReduceAlgebraTests
{
    [Fact]
    public void Seed_IsTheEmptyTree() =>
        Assert.Equal((0, 0), HeightAndSizeReduceAlgebra<int>.Seed);

    [Fact]
    public void Enter_DeeperNode_RaisesTheHeightAndCountsTheNode() =>
        Assert.Equal((4, 3), HeightAndSizeReduceAlgebra<int>.Enter((2, 2), 0, 3));

    [Fact]
    public void Enter_ShallowerNode_KeepsTheHeightAndCountsTheNode() =>
        Assert.Equal((4, 5), HeightAndSizeReduceAlgebra<int>.Enter((4, 4), 0, 1));
}
