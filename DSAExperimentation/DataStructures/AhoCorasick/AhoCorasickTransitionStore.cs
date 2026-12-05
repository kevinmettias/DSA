using DSAExperimentation.DataStructures.LabeledTransitions;

namespace DSAExperimentation.DataStructures.AhoCorasick;

// The automaton's answer to the shared labeled-transition store (the architecture review of
// 2026-12-04): lookup and creation over its child map. It is internal with its node class, but it is
// the second witness that earns the public contract, beside P2.31's lookup-only witness.
/// <summary>An Aho-Corasick node's labeled-transition store, read and grown through its child map.</summary>
/// <param name="comparer">The equality the child map is keyed by.</param>
internal readonly struct AhoCorasickTransitionStore(IEqualityComparer<char> comparer)
    : ILabeledTransitionStore<AhoCorasickNode, char>
{
    /// <inheritdoc/>
    public AhoCorasickNode? TargetFrom(AhoCorasickNode state, char label) =>
        state.Children.TryGetValue(label, out var child) ? child : null;

    /// <inheritdoc/>
    public AhoCorasickNode GetOrAddTargetFrom(AhoCorasickNode state, char label)
    {
        if (state.Children.TryGetValue(label, out var child))
        {
            return child;
        }

        var added = new AhoCorasickNode(comparer);
        state.Children.Set(label, added);
        return added;
    }
}
