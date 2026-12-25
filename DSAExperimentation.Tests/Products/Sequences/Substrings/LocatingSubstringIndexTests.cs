using DSAExperimentation.Products.Sequences.Substrings;
using DSAExperimentation.Tests.Products.Sequences.Substrings.Fixtures;
using HashedTextIndex = DSAExperimentation.Products.Sequences.Text.HashedTextIndex;
using SuffixArrayIndex = DSAExperimentation.Products.Sequences.Text.SuffixArrayIndex;
using SuffixTreeStructure =
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.SuffixTree;
using SuffixTrieStructure =
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.SuffixTrie<
        DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.HashedChildren<int>>;

namespace DSAExperimentation.Tests.Products.Sequences.Substrings;

// ILocatingSubstringIndex's contract over the suffix array (with its text) and the suffix tree, the
// two structures that answer it; the automaton does not. Positions come in no promised order, so
// they are compared sorted.
public sealed partial class LocatingSubstringIndexTests
{
    private static readonly Dictionary<string, Func<string, ILocatingSubstringIndex>> Indexes =
        new()
        {
            ["suffix array"] = text => new SuffixArrayIndex(text),
            ["suffix tree"] = text => new SuffixTreeStructure(text),
            ["hashed text"] = text => new HashedTextIndex(text),
            ["suffix trie"] = text => new SuffixTrieStructure(text),
        };

    public static TheoryData<string, string> Cases =>
        SubstringIndexTexts.EveryTextFor(Indexes.Keys);

    [Theory]
    [MemberData(nameof(Cases))]
    public void FindOccurrences_EveryPattern_ListsWhatAScanFinds(
        string index, string textName)
    {
        var text = SubstringIndexTexts.Named(textName);
        var built = Indexes[index](text);

        var wrong = SubstringPatterns.PatternsFor(text)
            .Where(pattern => !IsWhatAScanFinds(text, pattern, built.FindOccurrences(pattern)))
            .ToList();

        Assert.Empty(wrong);
    }

    private static bool IsWhatAScanFinds(string text, string pattern, IEnumerable<int> starts) =>
        starts.Order().SequenceEqual(BruteForceSubstrings.Starts(text, pattern));
}
