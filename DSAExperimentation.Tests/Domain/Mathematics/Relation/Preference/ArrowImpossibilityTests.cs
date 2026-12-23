using DSAExperimentation.Domain.Mathematics.Relation.Preference;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Preference;

public sealed class ArrowImpossibilityTests
{
    [Fact]
    public void CondorcetCycle_ShowsMajorityRuleViolatesTransitivity()
    {
        var profile = ArrowImpossibility.CondorcetProfile();

        Assert.True(ArrowImpossibility.MajorityHasCycle(profile, 3));
        Assert.False(ArrowImpossibility.MajorityHasCycle([[0, 1, 2], [0, 2, 1]], 3));
        Assert.True(ArrowImpossibility.MajorityRespectsUnanimity(profile, 3));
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

        Assert.True(ArrowImpossibility.IsDictatorialOnProfiles(dictator, profiles));
        Assert.False(ArrowImpossibility.IsDictatorialOnProfiles(_ => [0, 1, 2], profiles));
        Assert.True(ArrowImpossibility.RuleRespectsUnanimity(
            dictator, new[] { new[] { 0, 1, 2 }, new[] { 0, 2, 1 } }));
    }
}
