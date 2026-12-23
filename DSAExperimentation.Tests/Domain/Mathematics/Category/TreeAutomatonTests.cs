using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class TreeAutomatonTests
{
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
}
