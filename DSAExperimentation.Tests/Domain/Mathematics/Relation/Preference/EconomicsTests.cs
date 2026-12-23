using DSAExperimentation.Domain.Mathematics.Relation.Preference;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Preference;

// Microeconomic aggregation/mechanism facts, macro fixed points and the Keynesian multiplier.
public sealed class EconomicsTests
{
    [Fact]
    public void SocialChoice_DetectsTheCondorcetCycleAndNoCycleForUnanimity()
    {
        int[][] cyclic = [[0, 1, 2], [1, 2, 0], [2, 0, 1]];
        int[][] unanimous = [[0, 1, 2], [0, 1, 2], [0, 1, 2]];

        Assert.True(SocialChoice.HasCycle(SocialChoice.MajorityRelation(cyclic, 3)));
        Assert.False(SocialChoice.HasCycle(SocialChoice.MajorityRelation(unanimous, 3)));
    }

    [Fact]
    public void VickreyAndWarp_HoldTheIncentiveAndConsistencyRules()
    {
        var (winner, payment) = VickreyAuction.Award([10.0, 20.0, 15.0]);
        Assert.Equal(1, winner);
        Assert.Equal(15.0, payment, 12);
        Assert.True(VickreyAuction.IsTruthfulDominant(20.0, 15.0, [0.0, 10.0, 14.0, 16.0, 25.0]));
        Assert.Equal([0, 2], ParetoEfficiency.Frontier([[2.0, 2.0], [1.0, 1.0], [3.0, 1.0]]));

        Assert.False(RevealedPreference.SatisfiesWarp(
        [
            new RevealedPreference.Observation(new HashSet<int> { 0, 1 }, 0),
            new RevealedPreference.Observation(new HashSet<int> { 0, 1 }, 1),
        ]));
        Assert.True(RevealedPreference.SatisfiesWarp(
        [
            new RevealedPreference.Observation(new HashSet<int> { 0, 1 }, 0),
            new RevealedPreference.Observation(new HashSet<int> { 1, 2 }, 1),
        ]));
        Assert.False(RevealedPreference.SatisfiesSarp(
        [
            new RevealedPreference.Observation(new HashSet<int> { 0, 1 }, 0),
            new RevealedPreference.Observation(new HashSet<int> { 1, 2 }, 1),
            new RevealedPreference.Observation(new HashSet<int> { 0, 2 }, 2),
        ]));
        Assert.True(RevealedPreference.SatisfiesSarp(
        [
            new RevealedPreference.Observation(new HashSet<int> { 0, 1 }, 0),
            new RevealedPreference.Observation(new HashSet<int> { 1, 2 }, 1),
        ]));
    }

    [Fact]
    public void Solow_AndKeynesianMultiplier_ReachTheirClosedForms()
    {
        var steadyState = SolowModel.SteadyState(0.2, 0.1, 0.5);
        Assert.Equal(4.0, steadyState, 12);
        Assert.Equal(steadyState, SolowModel.NextCapital(steadyState, 0.2, 0.1, 0.5), 12);
        Assert.Equal(200.0, KeynesianMultiplier.Output(100.0, 0.5), 12);
        Assert.Equal(2.0, KeynesianMultiplier.Multiplier(0.5), 12);
        Assert.Equal(0.5, OverlappingGenerations.SavingRate(1.0), 12);
        Assert.Equal(50.0, OverlappingGenerations.Saving(100.0, 1.0), 12);
    }
}
