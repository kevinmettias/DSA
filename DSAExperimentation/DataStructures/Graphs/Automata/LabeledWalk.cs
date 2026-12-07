using System.Diagnostics.CodeAnalysis;

namespace DSAExperimentation.DataStructures.Graphs.Automata;

// The walk every labeled-transition structure makes to follow a word: from a start state, one
// transition per label, stopping at the first label that leads nowhere (round 8, H4). The suffix
// automaton's substring test reads it; it was the same loop as a trie's key walk, written apart because
// the shared contract could not name an index state. The trie's own key walk (TrieWalk) stays its own:
// it reads letters through its key type and sits on hot paths whose cost measurement has not compared.
/// <summary>Follows a sequence of labels through a labeled-transition lookup.</summary>
public static class LabeledWalk
{
    /// <summary>Follows each label in turn from a start state.</summary>
    /// <param name="lookup">The transitions.</param>
    /// <param name="start">The state the walk starts at.</param>
    /// <param name="labels">The labels to follow, in order.</param>
    /// <param name="end">The state the last label leads to, when every label leads somewhere.</param>
    /// <returns>True when every label leads somewhere; false at the first that leaves nothing.</returns>
    public static bool TryWalk<TLookup, TState, TLabel>(
        TLookup lookup, TState start, ReadOnlySpan<TLabel> labels, [MaybeNullWhen(false)] out TState end)
        where TLookup : struct, ILabeledTransitionLookup<TState, TLabel>
        where TState : notnull
    {
        var state = start;

        foreach (var label in labels)
        {
            if (!lookup.TryTargetFrom(state, label, out var next))
            {
                end = default;
                return false;
            }

            state = next;
        }

        end = state;
        return true;
    }
}
