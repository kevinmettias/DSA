namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Tries;

// A hashed trie node's children, by index (ChildOfRank) or by a one-pass sweep, in the same order.
/// <summary>A hashed trie node's children, by index or by a one-pass sweep in the same order.</summary>
/// <typeparam name="TValue">The value the trie stores under each key.</typeparam>
/// <param name="node">The node whose children these are.</param>
public readonly struct HashedTrieChildren<TValue>(TrieNode<HashedChildren<TValue>, TValue> node)
    : ICursorChildren<TrieNode<HashedChildren<TValue>, TValue>, HashedChildrenCursor<TValue>>
{
    /// <inheritdoc/>
    public int Count => node.Children.Count;

    /// <inheritdoc/>
    public TrieNode<HashedChildren<TValue>, TValue> Get(int index) => node.Children.ChildOfRank(index);

    /// <inheritdoc/>
    public HashedChildrenCursor<TValue> Sweep() => node.Children.Sweep();
}
