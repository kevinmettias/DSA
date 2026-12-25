using DSAExperimentation.Operations.Measures;
using DSAExperimentation.Operations.Measures.Entropy;

namespace DSAExperimentation.Tests.Operations.Measures.Entropy;

// KL divergence matches its binary-entropy computation.
public sealed class RelativeEntropyTests
{
    [Fact]
    public void KullbackLeibler_MatchesKnownDivergenceAndInfinities()
    {
        var biased = new WeightedDistribution<string>(["a", "b"], [1, 3]);
        var uniform = new WeightedDistribution<string>(["a", "b"], [1, 1]);
        var deterministic = new WeightedDistribution<string>(["a", "b"], [1, 0]);

        Assert.Equal(0.0, RelativeEntropy.KullbackLeibler(biased, biased), 12);
        Assert.Equal(
            0.25 * Math.Log2(0.5) + 0.75 * Math.Log2(1.5),
            RelativeEntropy.KullbackLeibler(biased, uniform),
            12);
        Assert.Equal(double.PositiveInfinity, RelativeEntropy.KullbackLeibler(biased, deterministic));
    }
}
