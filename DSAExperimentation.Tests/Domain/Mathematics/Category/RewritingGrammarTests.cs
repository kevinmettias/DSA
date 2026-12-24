using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class RewritingGrammarTests
{
    // Equally many a, b and c: the standard language that no context-free grammar has.
    private static readonly RewritingGrammar ThreeEqualRuns = new(
        'S', "SBC".ToCharArray(), new("S", "aSBC"), new("S", "aBC"), new("CB", "BC"), new("aB", "ab"), new("bB", "bb"), new("bC", "bc"), new("cC", "cc"));

    [Fact]
    public void Classify_PlacesAGrammarByTheFormOfItsRules()
    {
        Assert.Equal(ChomskyClass.Regular, new RewritingGrammar('S', ['S', 'T'], new("S", "aS"), new("S", "bT"), new("T", "")).Classify());
        Assert.Equal(ChomskyClass.Regular, new RewritingGrammar('S', ['S', 'T'], new("S", "Sa"), new("S", "Tb"), new("T", "c")).Classify());
        Assert.Equal(ChomskyClass.ContextFree, new RewritingGrammar('S', ['S'], new("S", "aSb"), new("S", "ab")).Classify());
        Assert.Equal(ChomskyClass.ContextSensitive, ThreeEqualRuns.Classify());
        Assert.Equal(ChomskyClass.RecursivelyEnumerable, new RewritingGrammar('S', ['S', 'T'], new("S", "aTb"), new("aT", "a")).Classify());
    }

    // Nonterminals at the right end in one rule and at the left end in another make a grammar that counts.
    [Fact]
    public void Classify_NonterminalsAtBothEnds_IsNotRegular()
    {
        var grammar = new RewritingGrammar('S', ['S', 'T'], new("S", "aT"), new("T", "Sb"), new("S", "ab"));

        Assert.Equal(ChomskyClass.ContextFree, grammar.Classify());
        Assert.True(grammar.Generates("aaabbb"));
        Assert.False(grammar.Generates("aabbb"));
    }

    [Fact]
    public void Generates_ThreeEqualRuns_AcceptsNoOtherWord()
    {
        foreach (var length in Enumerable.Range(1, 7))
        {
            for (var code = 0; code < (int)Math.Pow(3, length); code++)
            {
                var word = string.Concat(Enumerable.Range(0, length).Select(place => (char)('a' + (code / (int)Math.Pow(3, place) % 3))));

                Assert.Equal(word is "abc" or "aabbcc", ThreeEqualRuns.Generates(word));
            }
        }
    }

    [Fact]
    public void Generates_TheEmptyWord_NeedsARuleForTheStartAlone()
    {
        Assert.True(new RewritingGrammar('S', ['S', 'T'], new("S", ""), new("S", "T"), new("T", "aT"), new("T", "a")).Generates(""));
        Assert.False(ThreeEqualRuns.Generates(""));
        Assert.Throws<InvalidOperationException>(() => new RewritingGrammar('S', ['S'], new("S", "aSS"), new("S", "")).Generates("a"));
    }
}
