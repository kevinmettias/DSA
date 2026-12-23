using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

// Pushdown, Büchi and semiring-weighted automata, plus the Chomsky hierarchy.
public sealed class AutomataTheoryTests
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

    [Fact]
    public void BuchiAndWeightedAutomaton_EvaluateAsSpecified()
    {
        var buchi = new BuchiAutomaton(2, 0, new HashSet<int> { 1 }, (state, symbol) => symbol == 'a' ? 1 : 0);
        Assert.True(buchi.AcceptsUltimatelyPeriodic("", "a"));
        Assert.False(buchi.AcceptsUltimatelyPeriodic("", "b"));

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

    [Fact]
    public void TreeAutomaton_AcceptsTheLeafInternalLanguage()
    {
        var automaton = new TreeAutomaton(
            (label, children) => (label, children.Count) switch
            {
                ("leaf", 0) => "L",
                ("node", var count) when count >= 1 && children.All(state => state == "L" || state == "I") => "I",
                _ => null,
            },
            new HashSet<string> { "L", "I" });

        Assert.True(automaton.Accepts(new TreeTerm("leaf", [])));
        Assert.True(automaton.Accepts(new TreeTerm("node", [new TreeTerm("leaf", [])])));
        Assert.False(automaton.Accepts(new TreeTerm("node", [])));
    }

    [Fact]
    public void ChomskyHierarchy_OrdersTheFourClasses()
    {
        Assert.True(FormalLanguageFacts.IsContainedIn(ChomskyClass.Regular, ChomskyClass.ContextFree));
        Assert.True(FormalLanguageFacts.IsContainedIn(ChomskyClass.ContextFree, ChomskyClass.ContextSensitive));
        Assert.False(FormalLanguageFacts.IsContainedIn(ChomskyClass.ContextSensitive, ChomskyClass.ContextFree));
    }
}
