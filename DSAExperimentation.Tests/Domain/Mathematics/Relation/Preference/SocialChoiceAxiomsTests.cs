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
}
