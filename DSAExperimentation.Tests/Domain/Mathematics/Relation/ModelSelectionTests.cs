using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

public sealed class ModelSelectionTests
{
    [Fact]
    public void ModelSelection_PenalizesParametersAndRewardsLikelihood()
    {
        Assert.Equal(22, ModelSelection.Akaike(1, -10), 12);
        Assert.Equal(Math.Log(10) + 20, ModelSelection.Bayesian(1, 10, -10), 12);
        Assert.True(ModelSelection.Akaike(1, -10) < ModelSelection.Akaike(3, -10));
    }
}
