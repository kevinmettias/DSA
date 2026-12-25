using System.Diagnostics.CodeAnalysis;
using DSAExperimentation.DataStructures;
using DSAExperimentation.Relations.Graphs.Automata;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// The trie family's answer to the shared labeled-transition store (the architecture review of
// 2026-12-04): lookup through the child store, creation through its get-or-add. The witness is
// generic over the store, so every character-lettered store of a word trie's node - its alphabet
// slots or its hashed children - grows through the one loop: the construction half of P2.31's
// lookup capability. Its labels are chars and its node is TrieNode, so a bit trie, whose digits are
// ints and whose nodes are its own, does not grow through it.
/// <summary>A trie node's labeled-transition store, read and grown through its child store.</summary>
/// <typeparam name="TStore">The node's lettered child store.</typeparam>
/// <typeparam name="TValue">The value the trie stores under each key.</typeparam>
[Represents(typeof(Trie<,,,>), "labeled transition system")]
public readonly struct TrieTransitionStore<TStore, TValue>
    : ILabeledTransitionStore<TrieNode<TStore, TValue>, char>
    where TStore : struct, ILetteredTrieChildStore<TStore, TrieNode<TStore, TValue>, char>
{
    /// <inheritdoc/>
    public bool TryTargetFrom(TrieNode<TStore, TValue> state, char label, [MaybeNullWhen(false)] out TrieNode<TStore, TValue> target)
    {
        target = state.Children.ChildFor(label);
        return target is not null;
    }

    /// <inheritdoc/>
    public TrieNode<TStore, TValue> GetOrAddTargetFrom(TrieNode<TStore, TValue> state, char label) =>
        state.Children.GetOrAddChildFor(label);
}
