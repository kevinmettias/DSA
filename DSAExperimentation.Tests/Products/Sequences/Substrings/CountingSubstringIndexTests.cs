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

// ICountingSubstringIndex's contract over the suffix array (with its text), the suffix tree and the
// suffix automaton: every count a scan of the text gives, the empty pattern's n + 1 among them.
public sealed partial class CountingSubstringIndexTests
{
    private static readonly Dictionary<string, Func<string, ICountingSubstringIndex>> Indexes =
        new()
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
    public void CountOccurrences_EveryPattern_CountsWhatAScanFinds(
        string index, string textName)
    {
        var text = SubstringIndexTexts.Named(textName);
        var built = Indexes[index](text);

        var wrong = SubstringPatterns.PatternsFor(text)
            .Where(pattern => built.CountOccurrences(pattern) != CountByScan(text, pattern))
            .ToList();

        Assert.Empty(wrong);
    }

    private static int CountByScan(string text, string pattern) =>
        BruteForceSubstrings.Starts(text, pattern).Count;
}
