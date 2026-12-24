using DSAExperimentation.Domain.Mathematics.Relation.Preference;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Preference;

public sealed class SocialChoiceTests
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
    public void MajorityRelation_ABallotThatDoesNotRankEveryAlternative_IsRefused()
    {
        Assert.Throws<ArgumentException>(() => SocialChoice.MajorityRelation([[0], [0], [0]], 2));
        Assert.Throws<ArgumentException>(() => SocialChoice.MajorityRelation([[0, 0]], 2));
    }
}
