using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class OracleDecisionTreeTests
{
    [Fact]
    public void OracleDecisionTree_ComputesRelativeToAnOracle()
    {
        var xor = OracleDecisionTree.Query(
            0,
            OracleDecisionTree.Query(1, OracleDecisionTree.Leaf(false), OracleDecisionTree.Leaf(true)),
            OracleDecisionTree.Query(1, OracleDecisionTree.Leaf(true), OracleDecisionTree.Leaf(false)));

        Assert.True(xor.Decide(index => index == 1));
        Assert.True(xor.Decide(index => index == 0));
        Assert.False(xor.Decide(_ => true));
    }
}
