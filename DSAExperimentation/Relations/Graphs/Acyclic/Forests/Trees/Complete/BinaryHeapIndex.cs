namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;

// The d = 2 configuration of ICompleteTreeIndex. It exists beside the existing HeapArrayIndex rather
// than replacing it: HeapArrayIndex is the public static arithmetic a caller walking any
// heap-numbered binary tree shares, while this witness is the shape argument DaryHeap is generic
// over. The two must agree on binary positions, which DaryHeapTests checks by making a binary
// DaryHeap answer exactly what Heap answers.
/// <summary>The complete binary tree's positions, as a shape witness for a d-ary heap.</summary>
public readonly struct BinaryHeapIndex : ICompleteTreeIndex
{
    /// <summary>A binary tree always has two children per interior node.</summary>
    public int BranchingFactor => 2;

    /// <summary>Finds where a node's parent sits in a binary tree.</summary>
    /// <param name="index">The 0-based position of any node except the root.</param>
    /// <returns>The 0-based position of that node's parent.</returns>
    public int Parent(int index) => (index - 1) / 2;

    /// <summary>Finds where a node's left child sits in a binary tree.</summary>
    /// <param name="index">The 0-based position of the node.</param>
    /// <returns>The 0-based position of that node's left child.</returns>
    public int FirstChild(int index) => (2 * index) + 1;
}
