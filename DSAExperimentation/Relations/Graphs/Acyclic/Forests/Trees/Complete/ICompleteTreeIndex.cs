namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;

// The review's heap family (the architecture review of 2026-12-04, its heap discussion) separates
// the complete tree's shape from the storage: a heap is a complete d-ary tree packed level by level
// into a flat array, so parent and child positions are arithmetic over the branching factor rather
// than stored links. This is the shape axis - the binary heap is the d = 2 configuration, and the
// same maintenance walk runs over any arity.
//
// A witness is a readonly struct implementing this with instance members; DaryHeap is constrained to
// struct, so the calls stay direct and non-boxing.
/// <summary>The parent and first-child positions of a complete d-ary tree packed into a flat array.</summary>
public interface ICompleteTreeIndex
{
    /// <summary>How many children an interior node has, at least 2 for a binary-or-wider heap.</summary>
    int BranchingFactor { get; }

    /// <summary>Finds where a node's parent sits.</summary>
    /// <param name="index">The 0-based position of any node except the root.</param>
    /// <returns>The 0-based position of that node's parent.</returns>
    int Parent(int index);

    /// <summary>Finds where a node's first child sits, whether or not the array holds one there.</summary>
    /// <param name="index">The 0-based position of the node.</param>
    /// <returns>The 0-based position of that node's first child; later children sit at successive positions.</returns>
    int FirstChild(int index);
}
