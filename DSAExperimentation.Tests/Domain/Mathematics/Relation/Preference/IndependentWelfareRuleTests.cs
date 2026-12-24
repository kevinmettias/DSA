using DSAExperimentation.Domain.Mathematics.Relation.Preference;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Preference;

public sealed class IndependentWelfareRuleTests
{
    // Arrow's theorem: of the 64 rules for two voters and the 262,144 for three, only the dictatorships are left.
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void UnanimousRulesThatNeverCycle_AreTheDictatorships(int voterCount) =>
        Assert.Equal(
            Enumerable.Range(0, voterCount).Select(voter => (int?)voter),
            IndependentWelfareRule.UnanimousAndAcyclic(voterCount).Select(rule => rule.Dictator).Order());

    // Majority over three voters: the sets with two or more members win. It has no dictator.
    [Fact]
    public void Majority_IsNotAmongThem()
    {
        var table = (1u << 0b011) | (1u << 0b101) | (1u << 0b110) | (1u << 0b111);
        var majority = new IndependentWelfareRule(3, table, table, table);

        Assert.Null(majority.Dictator);
        Assert.DoesNotContain(majority, IndependentWelfareRule.UnanimousAndAcyclic(3));
    }
}
