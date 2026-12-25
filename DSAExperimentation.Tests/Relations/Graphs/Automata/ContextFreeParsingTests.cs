using DSAExperimentation.Relations.Graphs.Automata;

namespace DSAExperimentation.Tests.Relations.Graphs.Automata;

// The two recognizers on known grammars, and on random ones against the language itself: every word up to a length
// limit that the rules generate, grown to a fixed point.
public sealed class ContextFreeParsingTests
{
    private const int Seed = 20261223;
    private const int LongestWord = 4;
    private static readonly HashSet<string> Nonterminals = ["S", "A", "B"];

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

    [Fact]
    public void Parsers_ReadNonterminalsWithLongNames()
    {
        var grammar = new ContextFreeGrammar(
            "Sum",
            new HashSet<string> { "Sum", "Rest", "Plus" },
            [
                new GrammarRule("Sum", ["Sum", "Rest"]),
                new GrammarRule("Sum", "a"),
                new GrammarRule("Rest", ["Plus", "Sum"]),
                new GrammarRule("Plus", "+"),
            ]);

        foreach (var accepts in new[] { CykParser.Accepts, EarleyParser.Accepts })
        {
            Assert.True(accepts(grammar, "a"));
            Assert.True(accepts(grammar, "a+a+a"));
            Assert.False(accepts(grammar, "a+"));
            Assert.False(accepts(grammar, "Sum"));
        }
    }

    [Fact]
    public void CykParser_AUnitRule_CarriesWhatItsNonterminalDerives()
    {
        var grammar = new ContextFreeGrammar("S", Nonterminals, [new("S", "A"), new("A", "a")]);

        Assert.True(CykParser.Accepts(grammar, "a"));
        Assert.False(CykParser.Accepts(grammar, "A"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("AAA")]
    public void CykParser_ARuleOutsideItsForm_IsRefused(string right)
    {
        var grammar = new ContextFreeGrammar("S", Nonterminals, [new("S", right), new("A", "a")]);

        Assert.Throws<ArgumentException>(() => CykParser.Accepts(grammar, "aaa"));
    }

    [Fact]
    public void EarleyParser_ANullableNonterminalUsedTwice_DerivesTheEmptyWord()
    {
        var grammar = new ContextFreeGrammar("S", Nonterminals, [new("S", "AA"), new("A", "")]);

        Assert.True(EarleyParser.Accepts(grammar, ""));
        Assert.False(EarleyParser.Accepts(grammar, "a"));
    }

    [Fact]
    public void CykParser_RandomBinaryAndUnitGrammars_AcceptsTheirLanguage() =>
        AssertRecognizesTheLanguage(CykParser.Accepts, shortestRule: 1, longestRule: 2);

    [Fact]
    public void EarleyParser_RandomGrammars_AcceptsTheirLanguage() =>
        AssertRecognizesTheLanguage(EarleyParser.Accepts, shortestRule: 0, longestRule: 3);

    private static void AssertRecognizesTheLanguage(Func<ContextFreeGrammar, string, bool> accepts, int shortestRule, int longestRule)
    {
        string[] words = [.. Enumerable.Range(0, LongestWord + 1).SelectMany(length => Words("ab", length))];
        var random = new Random(Seed);
        for (var round = 0; round < 400; round++)
        {
            GrammarRule[] rules =
            [
                .. Enumerable.Range(0, random.Next(2, 8)).Select(_ => new GrammarRule(
                    "SAB"[random.Next(3)].ToString(),
                    string.Concat(Enumerable.Range(0, random.Next(shortestRule, longestRule + 1)).Select(_ => "SABab"[random.Next(5)])))),
            ];
            var grammar = new ContextFreeGrammar("S", Nonterminals, rules);
            var renamed = new ContextFreeGrammar(
                LongName("S"),
                Nonterminals.Select(LongName).ToHashSet(),
                [.. rules.Select(rule => new GrammarRule(LongName(rule.Left), [.. rule.Right.Select(LongName)]))]);
            var language = Language(rules);

            Assert.All(words, word => Assert.Equal(language.Contains(word), accepts(grammar, word)));
            Assert.All(words, word => Assert.Equal(language.Contains(word), accepts(renamed, word)));
        }
    }

    private static string LongName(string symbol) => Nonterminals.Contains(symbol) ? $"{symbol}ab" : symbol;

    private static HashSet<string> Language(GrammarRule[] rules)
    {
        var languages = Nonterminals.ToDictionary(nonterminal => nonterminal, _ => new HashSet<string>());
        var grew = true;
        while (grew)
        {
            grew = false;
            foreach (var rule in rules)
            {
                IEnumerable<string> derived = [""];
                foreach (var symbol in rule.Right)
                {
                    string[] next = languages.TryGetValue(symbol, out var words) ? [.. words] : [symbol];
                    derived = [.. from word in derived from tail in next where word.Length + tail.Length <= LongestWord select word + tail];
                }

                foreach (var word in derived)
                {
                    grew |= languages[rule.Left].Add(word);
                }
            }
        }

        return languages["S"];
    }

    private static IEnumerable<string> Words(string alphabet, int length) => length == 0
        ? [""]
        : Words(alphabet, length - 1).SelectMany(word => alphabet.Select(symbol => word + symbol));
}
