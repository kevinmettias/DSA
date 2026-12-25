namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// One node of a Trie<TStore, TValue>: its children, kept however the store keeps them, and the
// value payload, a value and whether a key ends here, which a map needs because one key may end on
// the path of another (ITrieNode). The store is a struct field handed out by reference, so a child
// added through Children is added to this node's own store, not to a copy of it.
/// <summary>A node of a trie: its children, kept by the trie's child store, and an optional value.</summary>
/// <typeparam name="TStore">How the node keeps its children.</typeparam>
/// <typeparam name="TValue">The value the trie stores under each key.</typeparam>
public sealed class TrieNode<TStore, TValue> : ITrieNode<TrieNode<TStore, TValue>, TStore>
    where TStore : struct, ITrieChildStore<TStore, TrieNode<TStore, TValue>>
{
    private TStore _children = TStore.Empty();

    /// <inheritdoc/>
    public ref TStore Children => ref _children;

    /// <summary>Gets or sets whether a key ends at this node; writing it here leaves the trie's own count of keys as it was.</summary>
    public bool HasValue { get; set; }

    // presumption: allow -- Value is only meaningful once HasValue is true (set by Trie.Set); every
    // reader (HasKey/TryGetValue) checks HasValue first.
    /// <summary>Gets or sets the value stored under the key that ends here, meaningful only when <see cref="HasValue"/> is true.</summary>
    public TValue Value { get; set; } = default!;

    internal TrieNode()
    {
    }

    /// <inheritdoc/>
    static TrieNode<TStore, TValue> ITrieNode<TrieNode<TStore, TValue>, TStore>.New() => new();
}
