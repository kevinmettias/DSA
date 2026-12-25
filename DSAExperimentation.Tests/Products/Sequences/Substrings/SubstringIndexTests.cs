using DSAExperimentation.Products.Sequences.Substrings;
using DSAExperimentation.Tests.Products.Sequences.Substrings.Fixtures;
using HashedTextIndex = DSAExperimentation.Products.Sequences.Text.HashedTextIndex;
using SuffixArrayIndex = DSAExperimentation.Products.Sequences.Text.SuffixArrayIndex;
using SuffixAutomatonStructure = DSAExperimentation.Relations.Graphs.Automata.SuffixAutomaton;
using SuffixTreeStructure =
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.SuffixTree;
using SuffixTrieStructure =
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.SuffixTrie<
        DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.HashedChildren<int>>;

namespace DSAExperimentation.Tests.Products.Sequences.Substrings;

// ISubstringIndex's contract, run over every structure that implements it. The contract suite is
// one class per capability - this one, CountingSubstringIndexTests, LocatingSubstringIndexTests and
// LongestRepeatIndexTests - and each asks every text in SubstringIndexTexts, random and
// adversarial, about every pattern SubstringPatterns draws from it, holding each answer to a scan
// of the text.
public sealed partial class SubstringIndexTests
{
    private static readonly Dictionary<string, Func<string, ISubstringIndex>> Indexes = new()
    {
        ["suffix array"] = text => new SuffixArrayIndex(text),
        ["suffix tree"] = text => new SuffixTreeStructure(text),
        ["hashed text"] = text => new HashedTextIndex(text),
        ["suffix trie"] = text => new SuffixTrieStructure(text),
        ["suffix automaton"] = text => new SuffixAutomatonStructure(text),
    };

    public static TheoryData<string, string> Cases =>
        SubstringIndexTexts.EveryTextFor(Indexes.Keys);

    [Theory]
    [MemberData(nameof(Cases))]
    public void HasSubstring_EveryPattern_HoldsExactlyWhenAScanFindsIt(
        string index, string textName)
    {
        var text = SubstringIndexTexts.Named(textName);
        var built = Indexes[index](text);

        var wrong = SubstringPatterns.PatternsFor(text)
            .Where(pattern => built.HasSubstring(pattern) != IsFoundByScan(text, pattern))
            .ToList();

        Assert.Empty(wrong);
    }

    private static bool IsFoundByScan(string text, string pattern) =>
        BruteForceSubstrings.Starts(text, pattern).Count > 0;
}
