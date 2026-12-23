using DSAExperimentation.Domain.Science.Neuroscience;

namespace DSAExperimentation.Tests.Domain.Science.Neuroscience;

// Leaky integrate-and-fire neuron and SIR epidemic steps.
public sealed class NeuroscienceTests
{
    [Fact]
    public void LeakyIntegrateAndFire_DecaysAndSpikes()
    {
        var decayed = LeakyIntegrateAndFire.Step(1.0, 0.0, 2.0, 10.0, 0.1);
        Assert.True(decayed.Potential < 1.0);
        Assert.False(decayed.Spiked);

        var spiked = LeakyIntegrateAndFire.Step(0.95, 10.0, 1.0, 1.0, 0.1);
        Assert.True(spiked.Spiked);
        Assert.Equal(0.0, spiked.Potential);
    }

    [Fact]
    public void SirModel_ConservesThePopulationFraction()
    {
        var (s, i, r) = SirModel.Step(0.9, 0.1, 0.0, 0.5, 0.2, 0.1);
        Assert.Equal(1.0, s + i + r, 12);
        Assert.True(i > 0.1);
        Assert.True(r > 0.0);
    }
}
