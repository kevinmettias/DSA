namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Quad;

// An internal quad tree node's quadrants as a children view, in reading order - top-left, top-right,
// bottom-left, bottom-right - and a leaf's view, like the default one, empty. Only QuadTreeSuccessors
// makes a non-empty view, after checking the node holds all four, so a rank here is always a quadrant's
// position: full-or-none occupancy makes the compact view positional with no further contract (AR2.4).
// What a quadrant means - its label, the region it covers - stays the consumer's.
/// <summary>The four quadrants of an internal quad tree node in reading order, or none for a leaf.</summary>
public readonly struct QuadTreeChildren : IChildren<QuadTreeNode>
{
    // How many quadrants an internal node holds.
    internal const int QuadrantCount = 4;

    private const int TopLeft = 0;

    private const int TopRight = 1;

    private const int BottomLeft = 2;

    private const int BottomRight = 3;

    // The internal node whose quadrants these are; null for a leaf.
    private readonly QuadTreeNode? _node;

    internal QuadTreeChildren(QuadTreeNode? node) => _node = node;

    /// <inheritdoc/>
    public int Count => _node is null ? 0 : QuadrantCount;

    /// <inheritdoc/>
    /// <exception cref="ArgumentOutOfRangeException">The view is a leaf's, or the index is not 0 to 3.</exception>
    public QuadTreeNode Get(int index) => (_node, index) switch
    {
        ({ } node, TopLeft) => node.TopLeft!,
        ({ } node, TopRight) => node.TopRight!,
        ({ } node, BottomLeft) => node.BottomLeft!,
        ({ } node, BottomRight) => node.BottomRight!,
        _ => throw new ArgumentOutOfRangeException(nameof(index)),
    };
}
