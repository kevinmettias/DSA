using DSAExperimentation.DataStructures;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;

// The d-ary heap's complete tree as an instance topology (AR2.1): a position's children are the
// BranchingFactor positions from TTree.FirstChild, cut at the buffer's count, computed at each call. No
// child table is stored, so nothing is rebuilt when the heap changes, and the arithmetic gives every
// position one parent - the tree tier is construction-preserved within the positions below the count
// (ARCHITECTURE.md §21.7).
//
// The witness reads the buffer live, not as a snapshot: both buffer witnesses share their count across
// copies, so after a push or a pop it answers for the heap as it now is. That makes it right after a
// mutation, not during one - a walk that pushes or pops while it runs reads a tree changing under it,
// and what it computes is not defined. A position at or past the count has no children.
//
// Near the int limit a first child past int.MaxValue cannot be a position below the count, so a
// position whose first child would overflow has none, found before the arithmetic can overflow.
// Internal, as the heap's storage is; DaryHeap hands it out through Successors.
/// <summary>A d-ary heap's complete tree, as its positions' children computed from the branching factor.</summary>
/// <typeparam name="Element">The heap's element type.</typeparam>
/// <typeparam name="TTree">The heap's complete-tree index witness.</typeparam>
/// <typeparam name="TStorage">The heap's buffer.</typeparam>
/// <param name="tree">The heap's complete-tree index, which fixes the branching factor.</param>
/// <param name="storage">The heap's buffer, whose count is read at each call.</param>
[Represents(typeof(DaryHeap<,,,>), "complete d-ary tree")]
internal readonly struct DaryHeapSuccessors<Element, TTree, TStorage>(TTree tree, TStorage storage)
    : ITreeSuccessors<int, IndexRangeChildren>
    where TTree : struct, ICompleteTreeIndex
    where TStorage : struct, IIndexedBuffer<Element>
{
    /// <inheritdoc/>
    public IndexRangeChildren Successors(int vertex)
    {
        var count = storage.Count;
        var branching = tree.BranchingFactor;

        if (vertex < 0 || vertex >= count || vertex > (int.MaxValue - 1) / branching)
        {
            return new IndexRangeChildren(0, 0);
        }

        var first = tree.FirstChild(vertex);

        return new IndexRangeChildren(first, Math.Max(0, Math.Min(branching, count - first)));
    }
}
