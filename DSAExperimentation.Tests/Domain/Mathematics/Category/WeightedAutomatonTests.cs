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
}
