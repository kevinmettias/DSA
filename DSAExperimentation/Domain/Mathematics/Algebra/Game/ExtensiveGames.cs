namespace DSAExperimentation.Domain.Mathematics.Algebra.Game;

/// <summary>A perfect-information extensive-game node.</summary>
/// <param name="TerminalValue">The payoff at a leaf; ignored for internal nodes.</param>
/// <param name="Children">The child nodes.</param>
/// <param name="Maximizes">Whether the mover maximizes (true) or minimizes (false).</param>
public sealed record ExtensiveGameNode(
    double TerminalValue,
    IReadOnlyList<ExtensiveGameNode> Children,
    bool Maximizes = true);

/// <summary>Finite backward induction over perfect-information game trees.</summary>
public static class ExtensiveGames
{
    /// <summary>Computes the subgame-perfect value of a finite tree.</summary>
    /// <param name="node">The root node.</param>
    /// <returns>The backward-induction value.</returns>
    public static double BackwardInduction(ExtensiveGameNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        if (node.Children.Count == 0)
        {
            return node.TerminalValue;
        }

        var values = node.Children.Select(BackwardInduction).ToList();
        return node.Maximizes ? values.Max() : values.Min();
    }
}
