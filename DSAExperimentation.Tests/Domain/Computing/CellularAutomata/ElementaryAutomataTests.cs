using DSAExperimentation.Domain.Computing.CellularAutomata;

namespace DSAExperimentation.Tests.Domain.Computing.CellularAutomata;

// Elementary CA rules, cycle reversibility and finite-type subshifts.
public sealed class ElementaryAutomataTests
{
    [Fact]
    public void Rules_ZeroAndIdentityBehaveAsExpected()
    {
        var zero = new ElementaryAutomaton(0);
        var identity = new ElementaryAutomaton(204);

        Assert.False(zero.Next(true, true, true));
        Assert.True(new ElementaryAutomaton(255).Next(false, false, false));
        Assert.True(identity.Next(false, true, false));
        Assert.False(identity.Next(true, false, true));
        Assert.Equal([false, true, false], identity.Step([false, true, false]));
    }

    [Fact]
    public void Reversibility_AcceptsIdentityAndRejectsRuleThirty()
    {
        Assert.True(ReversibleAutomaton.IsReversibleOnCycle(204, 4));
        Assert.False(ReversibleAutomaton.IsReversibleOnCycle(30, 5));
    }

    [Fact]
    public void Subshift_RejectsForbiddenPairs()
    {
        HashSet<int> forbidden = [3];

        Assert.False(SubshiftOfFiniteType.IsAllowed([true, true], forbidden));
        Assert.True(SubshiftOfFiniteType.IsAllowed([true, false, true], forbidden));
    }
}
