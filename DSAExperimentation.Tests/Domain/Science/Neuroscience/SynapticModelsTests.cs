using DSAExperimentation.Domain.Science.Neuroscience;

namespace DSAExperimentation.Tests.Domain.Science.Neuroscience;

public sealed class SynapticModelsTests
{
    [Fact]
    public void SynapticRules_UpdateWeightsWithDecayAndNormalization()
    {
        Assert.Equal(1.1, SynapticModels.HebbianUpdate(1.0, 1, 1, 0.1), 12);
        Assert.Equal(0.9, SynapticModels.HebbianUpdate(1.0, 0, 0, 0.1, decay: 0.1), 12);
        Assert.Equal(1.0, SynapticModels.OjaUpdate(1.0, 1, 1, 0.1, output: 1.0), 12);
    }
}
