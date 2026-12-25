using System.Diagnostics.CodeAnalysis;
using DSAExperimentation.DataStructures;
using DSAExperimentation.Relations.Graphs.Automata;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// The trie family's answer to the shared labeled-transition lookup (the architecture review of
// 2026-12-04): a node's child on the edge a letter labels, the read the key walk already makes. The
// witness is generic over the store, so a word trie's slot store and a bit trie's digit store both
// answer it without the walker naming either.
/// <summary>A trie node's labeled transitions, read through its child store.</summary>
/// <typeparam name="TStore">The node's lettered child store.</typeparam>
/// <typeparam name="TValue">The value the trie stores under each key.</typeparam>
[Represents(typeof(Trie<,,,>), "labeled transition system")]
public readonly struct TrieTransitionLookup<TStore, TValue>
    : ILabeledTransitionLookup<TrieNode<TStore, TValue>, char>
    where TStore : struct, ILetteredTrieChildStore<TStore, TrieNode<TStore, TValue>, char>
{
    /// <summary>Finds the child on the edge a letter labels.</summary>
    /// <param name="state">The node the transition starts at.</param>
    /// <param name="label">The letter on the edge.</param>
    /// <param name="target">The child, when the edge names one.</param>
    /// <returns>True when the edge names a child; false when it names none.</returns>
    public bool TryTargetFrom(TrieNode<TStore, TValue> state, char label, [MaybeNullWhen(false)] out TrieNode<TStore, TValue> target)
    {
        target = state.Children.ChildFor(label);
        return target is not null;
    }
}
