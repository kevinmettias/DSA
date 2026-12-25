namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Quad;

// An occurrence's quadrants as a children view: the node's quadrants (QuadTreeChildren, already checked
// full-or-none), each paired with its quadrant's path, in the same reading order.
/// <summary>The quadrant occurrences of an internal quad tree occurrence in reading order, or none for a leaf.</summary>
public readonly struct QuadTreeOccurrenceChildren : IChildren<QuadTreeOccurrence>
{
    private readonly QuadTreeChildren _quadrants;

    private readonly QuadTreePath _path;

    internal QuadTreeOccurrenceChildren(QuadTreeChildren quadrants, QuadTreePath path)
    {
        _quadrants = quadrants;
        _path = path;
    }

    /// <inheritdoc/>
    public int Count => _quadrants.Count;

    /// <inheritdoc/>
    /// <exception cref="ArgumentOutOfRangeException">The view is a leaf's, or the index is not 0 to 3.</exception>
    public QuadTreeOccurrence Get(int index) => new(_quadrants.Get(index), _path.Quadrant(index));
}
