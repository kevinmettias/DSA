using System.Diagnostics.CodeAnalysis;
using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// Sweeps a hashed trie node's children in one pass over its map's live view (program B, item 2): the same
// order ChildOfRank numbers them in, each child once, k entries for k children where k indexed fetches
// examine O(k^2). It is a ref struct over HashMap's live enumerator and keeps that view's lifetime: adding
// or removing a child of the node during the sweep ends it with InvalidOperationException.
/// <summary>A one-pass sweep over a hashed trie node's children.</summary>
/// <typeparam name="TValue">The value the trie stores under each key.</typeparam>
public ref struct HashedChildrenCursor<TValue> : IChildCursor<TrieNode<HashedChildren<TValue>, TValue>>
{
    private HashMapLiveEntriesEnumerator<char, TrieNode<HashedChildren<TValue>, TValue>> _entries;

    internal HashedChildrenCursor(HashMapLiveEntriesEnumerator<char, TrieNode<HashedChildren<TValue>, TValue>> entries) =>
        _entries = entries;

    /// <inheritdoc/>
    /// <exception cref="InvalidOperationException">A child was added or removed since the sweep began.</exception>
    public bool TryNext([MaybeNullWhen(false)] out TrieNode<HashedChildren<TValue>, TValue> child)
    {
        if (_entries.MoveNext())
        {
            child = _entries.Current.Value;
            return true;
        }

        child = null;
        return false;
    }
}
