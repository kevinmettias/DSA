using DSAExperimentation.Products.Sequences.Substrings;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// A substring index with nothing of its own: a trie whose keys are a text's suffixes, each with the position it starts
// at. A pattern occurs where a suffix begins with it, so whether it occurs is whether it is a prefix of some key, and
// where it occurs is every value below the node it leads to.
//
// It has a node for each different substring, so building it takes time and memory quadratic in the text. That is what
// the other indexes take away: SuffixTree is this trie with each chain of only children made one edge, SuffixArrayIndex
// keeps only the order its leaves come in, and SuffixAutomaton makes equal subtrees one state. Use this on short texts,
// and to check those.
//
// The store decides which characters may be asked about. HashedChildren takes any, which is what the index contract
// promises; an alphabet's slots take only their own letters, so patterns over them must stay inside the alphabet.
/// <summary>The substrings of a text, held as a trie of its suffixes.</summary>
/// <typeparam name="TStore">
/// How a node keeps its children; it must take every character of the text and of the patterns, as
/// <see cref="HashedChildren{TValue}"/> does.
/// </typeparam>
public sealed class SuffixTrie<TStore> : ICountingSubstringIndex, ILocatingSubstringIndex
    where TStore : struct,
        ILetteredTrieChildStore<TStore, TrieNode<TStore, int>, char>,
        IEnumeratedTrieChildStore<TStore, TrieNode<TStore, int>>
{
    private readonly Trie<TStore, int> _suffixes = new();

    /// <summary>Indexes a text's substrings.</summary>
    /// <param name="text">The text, whose characters the child store must accept.</param>
    public SuffixTrie(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        for (var start = 0; start <= text.Length; start++)
        {
            _suffixes.Set(text[start..], start);
        }
    }

    /// <inheritdoc/>
    public bool HasSubstring(ReadOnlySpan<char> pattern) => _suffixes.HasPrefix(pattern.ToString());

    /// <inheritdoc/>
    public int CountOccurrences(ReadOnlySpan<char> pattern) => StartsBelow(pattern).Count;

    /// <inheritdoc/>
    public IEnumerable<int> FindOccurrences(ReadOnlySpan<char> pattern) => StartsBelow(pattern);

    private List<int> StartsBelow(ReadOnlySpan<char> pattern)
    {
        var node = TrieWalk<TrieNode<TStore, int>, TStore, char>.Find(_suffixes.Root, new TextKey(pattern.ToString()));

        return TreeFold.Fold<TrieNode<TStore, int>, TrieTopology<TStore, int>, TrieChildren<TStore, int>, Values, List<int>>(node, new([]));
    }

    // Every value at or below a node, gathered in one list.
    private readonly struct Values(List<int> gathered) : IFoldAlgebra<TrieNode<TStore, int>, List<int>>
    {
        public List<int> Empty => gathered;

        public List<int> Combine(TrieNode<TStore, int> node, ReadOnlySpan<List<int>> children)
        {
            if (node.HasValue)
            {
                gathered.Add(node.Value);
            }

            return gathered;
        }
    }
}
