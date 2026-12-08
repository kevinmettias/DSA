namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Quad;

// QuadTreeSuccessors over occurrences: an internal node's occurrence leads to its four quadrants'
// occurrences, each at its quadrant's path, and a leaf's leads nowhere. Full-or-none is checked as
// QuadTreeSuccessors checks it, by asking it, so the two witnesses refuse the same nodes.
//
// The occurrences form a tree whatever the nodes share - each has one parent, the path one step up - so
// this is a tree witness even over a compressed quad tree whose node graph is a DAG, and a walk over it
// at any tier enters every occurrence once.
/// <summary>A quad tree as a tree of occurrences: each internal occurrence's four quadrant occurrences, and a leaf's none.</summary>
[Represents(typeof(QuadTreeNode), "tree of occurrences, identified by path")]
public readonly struct QuadTreeOccurrenceSuccessors : ITreeSuccessors<QuadTreeOccurrence, QuadTreeOccurrenceChildren>
{
    /// <inheritdoc/>
    /// <exception cref="ArgumentException">
    /// The node breaks full-or-none: it is not a leaf and lacks a quadrant, or it is a leaf and holds one.
    /// </exception>
    public QuadTreeOccurrenceChildren Successors(QuadTreeOccurrence vertex) =>
        new(default(QuadTreeSuccessors).Successors(vertex.Node), vertex.Path);
}
