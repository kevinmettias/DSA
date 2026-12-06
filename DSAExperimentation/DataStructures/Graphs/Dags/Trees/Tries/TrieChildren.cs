using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Tries;

// A trie node's children as a generic tree engine sweeps them, Get(0) to Get(Count - 1), in the
// store's enumeration order - the letters' for a slot store, the map's for a hashed one. Enumeration
// is the only capability a sweep needs; alphabetic order is a separate promise the store may or may
// not make (the architecture review of 2026-12-04, its trie discussion).
/// <summary>A trie node's children in its store's enumeration order, for a tree engine to sweep.</summary>
/// <typeparam name="TStore">The trie's enumerated child store.</typeparam>
/// <typeparam name="TValue">The value the trie stores under each key.</typeparam>
/// <param name="node">The node whose children to list.</param>
public readonly struct TrieChildren<TStore, TValue>(TrieNode<TStore, TValue> node) : IChildren<TrieNode<TStore, TValue>>
    where TStore : struct, IEnumeratedTrieChildStore<TStore, TrieNode<TStore, TValue>>
{
    /// <inheritdoc/>
    public int Count => node.Children.Count;

    /// <inheritdoc/>
    public TrieNode<TStore, TValue> Get(int index) => node.Children.ChildOfRank(index);
}
