using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class MetropolisHastingsTests
{
    [Fact]
    public void MetropolisHastings_ApproximatesATwoStateStationaryDistribution()
    {
        var frequencies = MetropolisHastings.SampleStationary([0.2, 0.8], 20_000, burnIn: 1_000, seed: 3);

        Assert.InRange(frequencies[0], 0.15, 0.25);
        Assert.InRange(frequencies[1], 0.75, 0.85);
        Assert.Equal(0.25, MetropolisHastings.AcceptanceProbability(0.8, 0.2), 12);
        Assert.Equal(1.0, MetropolisHastings.AcceptanceProbability(0.2, 0.8), 12);
    }
}
