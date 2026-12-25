using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class WeightedAutomatonTests
{
    [Fact]
    public void WeightedAutomaton_EvaluatesOverASemiring()
    {
        var booleanAutomaton = new WeightedAutomaton<bool, BooleanSemiring>(
            2,
            [(0, 'a', 1, true), (1, 'b', 0, true)]);
        var final = new Dictionary<int, bool> { [0] = true };
        Assert.True(booleanAutomaton.Evaluate("", 0, final));
        Assert.True(booleanAutomaton.Evaluate("ab", 0, final));
        Assert.False(booleanAutomaton.Evaluate("a", 0, final));

        var minPlusAutomaton = new WeightedAutomaton<long, MinPlus<long>>(
            2,
            [(0, 'a', 1, 2L), (0, 'a', 1, 5L)]);
        Assert.Equal(2L, minPlusAutomaton.Evaluate("a", 0, new Dictionary<int, long> { [1] = 0L }));
        Assert.Equal(long.MaxValue, minPlusAutomaton.Evaluate("b", 0, new Dictionary<int, long> { [1] = 0L }));
    }

    // The transitions are grouped by symbol when the automaton is made, so a transition to a state it has
    // not got is refused there rather than while a word is being read.
    [Fact]
    public void ATransitionToAStateTheAutomatonHasNotGot_IsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new WeightedAutomaton<bool, BooleanSemiring>(
            2, [(0, 'a', 2, true)]));
        Assert.Throws<ArgumentOutOfRangeException>(() => new WeightedAutomaton<bool, BooleanSemiring>(
            2, [(-1, 'a', 1, true)]));
    }
}
