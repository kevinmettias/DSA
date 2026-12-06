namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Tries;

// The tree-topology witness of a trie of any node class whose store can be enumerated, BitTrie's among
// them: what TrieTopology is to a map's TrieNode, for every payload (TrieNodeChildren says why both
// exist).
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
