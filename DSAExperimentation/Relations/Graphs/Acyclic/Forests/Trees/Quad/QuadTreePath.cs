namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Quad;

// Where an occurrence sits in a quad tree: the quadrant choices from the root, kept as the depth and the
// cell of the 2^depth by 2^depth grid that depth divides the square into, so a path is two ints and a
// depth rather than a list. The root is depth 0, cell (0, 0); each step to a quadrant doubles the row and
// column and adds the quadrant's half - top-left (0, 0), top-right (0, 1), bottom-left (1, 0),
// bottom-right (1, 1), reading order as QuadTreeChildren lists them. Two paths are equal when they name
// the same square of the same tree, so the path is an occurrence's identity: a subtree hung in two
// quadrants has two paths.
//
// A row or column at depth d is below 2^d, so a path fits an int to depth 31; a step past it is refused.
/// <summary>A position in a quad tree: its depth and the cell of the grid that depth divides the square into.</summary>
/// <param name="Depth">How many quadrant steps from the root, 0 for the root.</param>
/// <param name="Row">The row of the position's square among the 2^<paramref name="Depth"/> rows.</param>
/// <param name="Col">The column of the position's square among the 2^<paramref name="Depth"/> columns.</param>
public readonly record struct QuadTreePath(int Depth, int Row, int Col)
{
    // The deepest a path can reach while its row and column fit an int.
    internal const int MaxDepth = 31;

    private const string TooDeepMessage = "A quad tree path reaches at most depth 31, where its row and column still fit an int.";

    /// <summary>Gets the root's path: depth 0, the whole square.</summary>
    public static QuadTreePath Root => default;

    /// <summary>The path one step down, into a quadrant.</summary>
    /// <param name="quadrant">The quadrant in reading order: 0 top-left, 1 top-right, 2 bottom-left, 3 bottom-right.</param>
    /// <returns>The quadrant's path.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The quadrant is not 0 to 3.</exception>
    /// <exception cref="InvalidOperationException">This path is already at depth 31, the deepest whose row and column fit an int.</exception>
    public QuadTreePath Quadrant(int quadrant)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(quadrant);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(quadrant, QuadTreeChildren.QuadrantCount);

        if (Depth == MaxDepth)
        {
            throw new InvalidOperationException(TooDeepMessage);
        }

        return new QuadTreePath(Depth + 1, (Row * 2) + (quadrant >> 1), (Col * 2) + (quadrant & 1));
    }
}
