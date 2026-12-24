using DSAExperimentation.Domain.Mathematics.Relation.Preference;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Preference;

public sealed class SocialChoiceAxiomsTests
{
    [Fact]
    public void CondorcetCycle_ShowsMajorityRuleViolatesTransitivity()
    {
        var profile = SocialChoiceAxioms.CondorcetProfile();

        Assert.True(SocialChoiceAxioms.MajorityHasCycle(profile, 3));
        Assert.False(SocialChoiceAxioms.MajorityHasCycle([[0, 1, 2], [0, 2, 1]], 3));
        Assert.True(SocialChoiceAxioms.MajorityRespectsUnanimity(profile, 3));
    }

    [Fact]
    public void ArrowAxiomChecks_IdentifyDictatorshipAndUnanimity()
    {
        Func<IReadOnlyList<int[]>, int[]> dictator = profile => [.. profile[0]];
        var profiles = new IReadOnlyList<int[]>[]
        {
            new[] { new[] { 0, 1, 2 }, new[] { 1, 0, 2 } },
            new[] { new[] { 1, 2, 0 }, new[] { 2, 1, 0 } },
        };

        Assert.True(SocialChoiceAxioms.IsDictatorialOnProfiles(dictator, profiles));
        Assert.False(SocialChoiceAxioms.IsDictatorialOnProfiles(_ => [0, 1, 2], profiles));
        Assert.True(SocialChoiceAxioms.RuleRespectsUnanimity(
            dictator, new[] { new[] { 0, 1, 2 }, new[] { 0, 2, 1 } }));
    }

    // Two voters rank 0 first and 1 second or the other way round. Moving alternative 2 in the second ranking flips
    // the Borda order of 0 and 1, although nobody changed their mind about those two.
    [Fact]
    public void Independence_HoldsForADictatorAndFailsForBorda()
    {
        int[][] rankings = [[0, 1, 2], [0, 2, 1], [1, 0, 2], [1, 2, 0], [2, 0, 1], [2, 1, 0]];
        IReadOnlyList<int[]>[] profiles =
            [.. from first in rankings from second in rankings select new[] { first, second }];

        Assert.True(SocialChoiceAxioms.RespectsIndependence(profile => profile[1], profiles));
        Assert.True(SocialChoiceAxioms.RespectsIndependence(_ => [2, 0, 1], profiles));
        Assert.False(SocialChoiceAxioms.RespectsIndependence(Borda, profiles));
        Assert.Equal([0, 1, 2], Borda([[0, 1, 2], [1, 0, 2]]));
        Assert.Equal([1, 0, 2], Borda([[0, 1, 2], [1, 2, 0]]));

        static int[] Borda(IReadOnlyList<int[]> profile) =>
            [.. Enumerable.Range(0, 3).OrderBy(alternative => profile.Sum(ranking => Array.IndexOf(ranking, alternative)))];
    }
}
