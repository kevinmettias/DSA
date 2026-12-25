namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// A hashed trie as a tree successor topology whose children view offers both access forms (program B,
// item 2): indexed - Get walks the map to the child of that rank, O(k) - and swept - one pass over the
// map's live view. An engine that only sweeps reads the cursor and examines k entries per node; the
// indexed engines read Get as they do for every view. Stateless: the nodes carry their own children.
//
// Realization (ARCHITECTURE.md §21.7): construction-preserved for a trie built through its own operations
// - insertion creates a fresh node under one parent and never moves or shares it - with the caveat that
// a node's child store is public by reference (TrieNode.Children, Trie.Root): a caller who mutates it
// takes over the promise.
/// <summary>A hashed trie as a tree successor topology, its children reachable by index or by one sweep.</summary>
/// <typeparam name="TValue">The value the trie stores under each key.</typeparam>
public readonly struct HashedTrieSuccessors<TValue> : ITreeSuccessors<TrieNode<HashedChildren<TValue>, TValue>, HashedTrieChildren<TValue>>
{
    /// <inheritdoc/>
    public HashedTrieChildren<TValue> Successors(TrieNode<HashedChildren<TValue>, TValue> vertex) => new(vertex);
}
