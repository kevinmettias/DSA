using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class StandardModelContentTests
{
    // Six times each sum: colour 2·1 − 4 + 2, weak 3·1 − 3, cubes 6 − 192 + 24 − 54 + 216, all 6 − 12 + 6 − 6 + 6.
    [Fact]
    public void FirstGeneration_CancelsEveryAnomaly()
    {
        Assert.Equal(new GaugeAnomalies(0, 0, 0, 0, 0, 4), GaugeAnomalies.Of(StandardModelContent.FirstGeneration));
        Assert.True(GaugeAnomalies.Of(StandardModelContent.FirstGeneration).Cancel);
    }

    [Fact]
    public void EveryMultipletIsNeeded() =>
        Assert.All(StandardModelContent.FirstGeneration, multiplet => Assert.False(
            GaugeAnomalies.Of([.. StandardModelContent.FirstGeneration.Where(other => other != multiplet)]).Cancel));

    // The five hypercharges are not free: moving any one of them by a sixth breaks a sum.
    [Fact]
    public void HyperchargesAreFixed() =>
        Assert.All(StandardModelContent.FirstGeneration, multiplet => Assert.False(GaugeAnomalies.Of(
        [
            .. StandardModelContent.FirstGeneration.Select(other => other == multiplet
                ? other with { SixfoldHypercharge = other.SixfoldHypercharge + 1 }
                : other),
        ]).Cancel));

    // A single doublet without hypercharge passes every sum and fails only Witten's count.
    [Fact]
    public void OddNumberOfWeakDoublets_IsAnomalous()
    {
        FermionMultiplet[] lone = [new("lone doublet", 1, 2, 0)];

        Assert.Equal(new GaugeAnomalies(0, 0, 0, 0, 0, 1), GaugeAnomalies.Of(lone));
        Assert.False(GaugeAnomalies.Of(lone).Cancel);
    }

    // Q = T₃ + Y gives 2/3 and −1/3 for the quarks, 0 and −1 for the leptons, and the opposite for the antiparticles.
    [Fact]
    public void Charges_FollowFromTheHypercharges()
    {
        Assert.Equal(
            [[4, -2], [-4], [2], [0, -6], [6]],
            StandardModelContent.FirstGeneration.Select(multiplet => multiplet.SixfoldCharges));
        Assert.Equal(["up quark", "down quark", "electron neutrino", "electron"], new[] { 4, -2, 0, -6 }.Select(charge =>
            Assert.Single(StandardModelContent.Particles, particle =>
                particle.TwiceSpin == 1 && Math.Abs((6 * particle.ElectricCharge) - charge) < 1e-9).Name));
    }
}
