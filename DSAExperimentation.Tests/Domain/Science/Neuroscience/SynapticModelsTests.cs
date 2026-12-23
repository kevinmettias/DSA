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

    [Fact]
    public void SynapticRules_NameTheParameterThatFailed()
    {
        // Each guard reports its own parameter: a negative decay must not be blamed on the learning rate.
        var decay = Assert.Throws<ArgumentOutOfRangeException>(
            () => SynapticModels.HebbianUpdate(1.0, 0, 0, 0.1, decay: -0.1));
        Assert.Equal("decay", decay.ParamName);

        var rate = Assert.Throws<ArgumentOutOfRangeException>(
            () => SynapticModels.HebbianUpdate(1.0, 0, 0, -0.1));
        Assert.Equal("learningRate", rate.ParamName);

        var oja = Assert.Throws<ArgumentOutOfRangeException>(
            () => SynapticModels.OjaUpdate(1.0, 1, 1, -0.1, output: 1.0));
        Assert.Equal("learningRate", oja.ParamName);
    }
}
