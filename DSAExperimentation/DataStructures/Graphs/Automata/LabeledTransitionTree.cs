using System.Diagnostics.CodeAnalysis;

namespace DSAExperimentation.DataStructures.Graphs.Automata;

// The general labeled transition tree (ARCHITECTURE 21.10): states are dense integer indices, the root is 0, and
// each state keeps a map from a label to its one target. The tree grows only through GetOrAddTargetFrom, which
// adds a fresh state for a label not yet present, so paths never merge and every state has one parent. It is the
// general end of the labeled-transition representation axis that the trie and radix trie compress; a walker reads
// it through ILabeledTransitionLookup, without naming this class.
/// <summary>A labeled transition tree over dense state indices, grown one transition at a time.</summary>
/// <typeparam name="TLabel">The label on an edge.</typeparam>
public sealed class LabeledTransitionTree<TLabel> : ILabeledTransitionStore<int, TLabel>
    where TLabel : notnull
{
    private readonly List<Dictionary<TLabel, int>> _children = [new()];

    /// <summary>The root state, the start of every walk.</summary>
    public const int Root = 0;

    /// <summary>The number of states the tree holds, the root included.</summary>
    public int StateCount => _children.Count;

    /// <inheritdoc/>
    public bool TryTargetFrom(int state, TLabel label, [MaybeNullWhen(false)] out int target)
    {
        CheckState(state);
        return _children[state].TryGetValue(label, out target);
    }

    /// <inheritdoc/>
    public int GetOrAddTargetFrom(int state, TLabel label)
    {
        CheckState(state);
        var children = _children[state];

        if (children.TryGetValue(label, out var target))
        {
            return target;
        }

        target = _children.Count;
        children.Add(label, target);
        _children.Add(new());

        return target;
    }

    private void CheckState(int state)
    {
        if ((uint)state >= (uint)_children.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(state), state, "The state is outside the transition tree.");
        }
    }
}
