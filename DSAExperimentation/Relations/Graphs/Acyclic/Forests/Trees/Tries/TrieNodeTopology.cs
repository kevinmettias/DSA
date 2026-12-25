namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// The tree-topology witness of a trie of any node class whose store can be enumerated, BitTrie's among
// them: what TrieTopology is to a map's TrieNode, for every payload (TrieNodeChildren says why both
// exist).
//
// Realization (ARCHITECTURE.md §21.7): construction-preserved for a trie built through its own operations
// - a node made by its store's New starts childless and each edge is added under one parent - with the
// node's child store exposed by reference as the caveat: a caller who mutates it takes over the promise.
/// <summary>The tree-topology witness of a trie of any node class whose child store can be enumerated.</summary>
/// <typeparam name="TNode">The node class.</typeparam>
/// <typeparam name="TStore">The node's enumerated child store.</typeparam>
public readonly struct TrieNodeTopology<TNode, TStore> : ITreeTopology<TNode, TrieNodeChildren<TNode, TStore>>
    where TNode : class, ITrieNode<TNode, TStore>
    where TStore : struct, IEnumeratedTrieChildStore<TStore, TNode>
{
    /// <inheritdoc/>
    public static TrieNodeChildren<TNode, TStore> GetChildren(TNode node) => new(node);
}
