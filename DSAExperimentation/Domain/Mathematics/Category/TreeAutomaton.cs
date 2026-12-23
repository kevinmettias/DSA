namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>A labelled finite tree term for bottom-up tree-automaton checking.</summary>
/// <param name="Label">The node label.</param>
/// <param name="Children">The child subtrees, in order.</param>
public sealed record TreeTerm(string Label, IReadOnlyList<TreeTerm> Children);

/// <summary>A deterministic bottom-up tree automaton over ranked labels.</summary>
/// <param name="transitions">The label and child-state transition function.</param>
/// <param name="accepting">The accepting root states.</param>
public sealed class TreeAutomaton(
    Func<string, IReadOnlyList<string>, string?> transitions,
    IReadOnlySet<string> accepting)
{
    /// <summary>Decides whether a tree evaluates to an accepting root state.</summary>
    /// <param name="tree">The labelled tree.</param>
    /// <returns>True when the automaton accepts.</returns>
    public bool Accepts(TreeTerm tree)
    {
        ArgumentNullException.ThrowIfNull(tree);
        var state = Evaluate(tree);
        return state is not null && accepting.Contains(state);
    }

    private string? Evaluate(TreeTerm tree)
    {
        var childStates = new List<string>();
        foreach (var child in tree.Children)
        {
            var childState = Evaluate(child);
            if (childState is null)
            {
                return null;
            }

            childStates.Add(childState);
        }

        return transitions(tree.Label, childStates);
    }
}
