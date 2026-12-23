using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class PushdownAutomatonTests
{
    [Fact]
    public void PushdownAutomaton_AcceptsDyckAB()
    {
        var automaton = new PushdownAutomaton(
        [
            new PushdownTransition(0, 'a', 'Z', 0, "AZ"),
            new PushdownTransition(0, 'a', 'A', 0, "AA"),
            new PushdownTransition(0, 'b', 'A', 1, ""),
            new PushdownTransition(1, 'b', 'A', 1, ""),
            new PushdownTransition(1, null, 'Z', 2, "Z"),
            new PushdownTransition(0, null, 'Z', 2, "Z"),
        ], 0, new HashSet<int> { 2 });

        Assert.True(automaton.Accepts(""));
        Assert.True(automaton.Accepts("ab"));
        Assert.True(automaton.Accepts("aaabbb"));
        Assert.False(automaton.Accepts("a"));
        Assert.False(automaton.Accepts("ba"));
        Assert.False(automaton.Accepts("abb"));
    }
}
