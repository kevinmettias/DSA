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
}
