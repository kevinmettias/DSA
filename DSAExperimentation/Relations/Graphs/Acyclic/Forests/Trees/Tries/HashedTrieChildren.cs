using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// A hashed trie node's children, by index (ChildOfRank), by a one-pass sweep, or resumed from a stored
// position (C1: the hash map's live-walk state as a plain value), all in the same order.
/// <summary>A hashed trie node's children, by index or by a one-pass sweep in the same order.</summary>
/// <typeparam name="TValue">The value the trie stores under each key.</typeparam>
/// <param name="node">The node whose children these are.</param>
public readonly struct HashedTrieChildren<TValue>(TrieNode<HashedChildren<TValue>, TValue> node)
    : ICursorChildren<TrieNode<HashedChildren<TValue>, TValue>, HashedChildrenCursor<TValue>>,
      IResumableChildren<TrieNode<HashedChildren<TValue>, TValue>, HashMapPosition>
{
    /// <inheritdoc/>
    public int Count => node.Children.Count;

    /// <inheritdoc/>
    public TrieNode<HashedChildren<TValue>, TValue> Get(int index) => node.Children.ChildOfRank(index);

    /// <inheritdoc/>
    public HashedChildrenCursor<TValue> Sweep() => node.Children.Sweep();

    /// <inheritdoc/>
    public HashMapPosition Start() => node.Children.Start();

    /// <inheritdoc/>
    /// <exception cref="InvalidOperationException">A child was added or removed since the position started.</exception>
    public bool TryNext(ref HashMapPosition state, out TrieNode<HashedChildren<TValue>, TValue> child) =>
        node.Children.TryNext(ref state, out child);
}
