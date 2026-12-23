using DSAExperimentation.Algorithms.Automata;

namespace DSAExperimentation.Tests.Algorithms.Automata;

// CYK and Earley context-free parsers agree on a small grammar.
public sealed class ContextFreeParsingTests
{
    [Fact]
    public void Parsers_AgreeOnABinaryGrammar()
    {
        var grammar = new ContextFreeGrammar(
            "S",
            new HashSet<string> { "S", "A", "B" },
            [
                new GrammarRule("S", "AB"),
                new GrammarRule("A", "a"),
                new GrammarRule("B", "b"),
            ]);

        Assert.True(CykParser.Accepts(grammar, "ab"));
        Assert.True(EarleyParser.Accepts(grammar, "ab"));
        Assert.False(CykParser.Accepts(grammar, "ba"));
        Assert.False(EarleyParser.Accepts(grammar, "ba"));
    }
}
