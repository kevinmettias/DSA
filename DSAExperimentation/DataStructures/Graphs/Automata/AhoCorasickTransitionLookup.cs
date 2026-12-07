using System.Diagnostics.CodeAnalysis;

namespace DSAExperimentation.DataStructures.Graphs.Automata;

// The automaton's answer to the shared labeled-transition lookup (the architecture review of
// 2026-12-04): the trie-portion transition on a character, before any failure link is followed. It is
// internal with its node class, but it is the second witness that earns the public contract, and it
// shows the point - a walker over labeled transitions steps a trie and an automaton with one loop.
/// <summary>An Aho-Corasick node's trie transitions, read from its child map.</summary>
internal readonly struct AhoCorasickTransitionLookup : ILabeledTransitionLookup<AhoCorasickNode, char>
{
    /// <summary>Finds the child on the edge a character labels.</summary>
    /// <param name="state">The node the transition starts at.</param>
    /// <param name="label">The character on the edge.</param>
    /// <param name="target">The child, when the node has that transition.</param>
    /// <returns>True when the node has the transition; false when it has none.</returns>
    public bool TryTargetFrom(AhoCorasickNode state, char label, [MaybeNullWhen(false)] out AhoCorasickNode target) =>
        state.Children.TryGetValue(label, out target);
}
