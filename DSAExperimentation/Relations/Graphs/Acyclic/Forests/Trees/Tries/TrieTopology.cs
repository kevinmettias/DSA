using DSAExperimentation.DataStructures;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// A trie is a tree whose edges are characters: this witness lets every generic tree engine (TreeMetrics,
// LowestCommonAncestor, TreeFold, Reduce, ...) run on a trie with no trie code of its own, for any store
// whose children can be enumerated. The enumeration order is the store's own - the letters' for a slot
// store, the map's for a hashed one - so an engine that promises alphabetic order asks the store for
// that promise separately (the architecture review of 2026-12-04, its trie discussion).
//
// Realization (ARCHITECTURE.md §21.7): construction-preserved for a trie built through its own operations
// - insertion creates a fresh node under one parent and never moves or shares it - with the caveat that
// a node's child store is public by reference (TrieNode.Children, Trie.Root): a caller who mutates it
// takes over the promise.
/// <summary>The tree-topology witness of a trie whose child store can be enumerated.</summary>
/// <typeparam name="TStore">The trie's enumerated child store.</typeparam>
/// <typeparam name="TValue">The value the trie stores under each key.</typeparam>
[Represents(typeof(Trie<,,,>), "tree")]
public readonly struct TrieTopology<TStore, TValue> : ITreeTopology<TrieNode<TStore, TValue>, TrieChildren<TStore, TValue>>
    where TStore : struct, IEnumeratedTrieChildStore<TStore, TrieNode<TStore, TValue>>
{
    /// <inheritdoc/>
    public static TrieChildren<TStore, TValue> GetChildren(TrieNode<TStore, TValue> node) => new(node);
}
