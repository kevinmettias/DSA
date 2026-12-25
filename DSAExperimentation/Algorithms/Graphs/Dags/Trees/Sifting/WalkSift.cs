using DSAExperimentation.Algorithms.Graphs.Traversal.TopDown;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Algorithms.Graphs.Dags.Trees.Sifting;

// The general top-down walk as a heap maintenance (program S, S2's last strategy): sifting up is a walk
// from the moved position over a path whose one successor is the parent while the element there is
// outranked by the moving one; sifting down is a walk over a path whose one successor is the
// highest-priority child while it outranks the moving one; each Descend swaps the two positions. It is
// HeapByTopology's derivation, which S1 found welded to binary arity and HeapArray, made a strategy over
// any complete tree and buffer: the children come from DaryHeapSuccessors, the tree's own witness, and the
// parent from the tree's index, so ComposedHeap swaps it against SwapSift, HoleSift and BottomUpSift with
// shape, storage and order held equal.
//
// It walks the same path SwapSift does - a child replaces the best so far only when it strictly
// outranks it, so among equal children the first is taken - and so leaves the same array; it differs in
// the walk's own machinery per sift, which is the cost the comparison is for. Filed in Algorithms, beside
// HeapByTopology, because it composes an Algorithms engine (ARCHITECTURE 13.5's tier override); the
// contract it keeps is DataStructures' IHeapMaintenance.
/// <summary>The sift as the general top-down walk over a one-successor path, swapping at each step.</summary>
public readonly struct WalkSift : IHeapMaintenance
{
    /// <inheritdoc/>
    public static void SiftUp<Element, TOrder, TTree, TStorage>(TTree tree, TStorage store, int index)
        where TOrder : struct, IHeapOrder<Element>
        where TTree : struct, ICompleteTreeIndex
        where TStorage : struct, IIndexedBuffer<Element>
        => TopDownTraversal.Walk<UpPath<Element, TOrder, TTree, TStorage>, int, IndexRangeChildren, SwapHooks<Element, TStorage>, TStorage>(
            new UpPath<Element, TOrder, TTree, TStorage>(tree, store), index, store);

    /// <inheritdoc/>
    public static void SiftDown<Element, TOrder, TTree, TStorage>(TTree tree, TStorage store, int index)
        where TOrder : struct, IHeapOrder<Element>
        where TTree : struct, ICompleteTreeIndex
        where TStorage : struct, IIndexedBuffer<Element>
        => TopDownTraversal.Walk<DownPath<Element, TOrder, TTree, TStorage>, int, IndexRangeChildren, SwapHooks<Element, TStorage>, TStorage>(
            new DownPath<Element, TOrder, TTree, TStorage>(new DaryHeapSuccessors<Element, TTree, TStorage>(tree, store), store), index, store);

    // A position's one successor is its parent while the element there is outranked by the one at the
    // position; computed when the walk reaches the position, after the step into it has swapped.
    // Realization (ARCHITECTURE.md §21.7): construction-preserved - every step goes to a strictly
    // smaller parent index, so the path cannot cycle or have two parents.
    private readonly struct UpPath<Element, TOrder, TTree, TStorage>(TTree tree, TStorage store)
        : ITreeSuccessors<int, IndexRangeChildren>
        where TOrder : struct, IHeapOrder<Element>
        where TTree : struct, ICompleteTreeIndex
        where TStorage : struct, IIndexedBuffer<Element>
    {
        IndexRangeChildren ISuccessors<int, IndexRangeChildren>.Successors(int vertex)
        {
            if (vertex == 0)
            {
                return new IndexRangeChildren(0, 0);
            }

            var parent = tree.Parent(vertex);

            return TOrder.HasPriority(store.Get(vertex), store.Get(parent))
                ? new IndexRangeChildren(parent, 1)
                : new IndexRangeChildren(0, 0);
        }
    }

    // A position's one successor is its highest-priority child, the first among equals, while it outranks
    // the element at the position; the children are the tree witness's, read live.
    // Realization (ARCHITECTURE.md §21.7): construction-preserved - every step goes to a strictly
    // larger child index, so the path cannot cycle or have two parents.
    private readonly struct DownPath<Element, TOrder, TTree, TStorage>(
        DaryHeapSuccessors<Element, TTree, TStorage> children, TStorage store)
        : ITreeSuccessors<int, IndexRangeChildren>
        where TOrder : struct, IHeapOrder<Element>
        where TTree : struct, ICompleteTreeIndex
        where TStorage : struct, IIndexedBuffer<Element>
    {
        IndexRangeChildren ISuccessors<int, IndexRangeChildren>.Successors(int vertex)
        {
            var range = children.Successors(vertex);
            var best = vertex;

            for (var position = 0; position < range.Count; position++)
            {
                var child = range.Get(position);

                if (TOrder.HasPriority(store.Get(child), store.Get(best)))
                {
                    best = child;
                }
            }

            return best == vertex ? new IndexRangeChildren(0, 0) : new IndexRangeChildren(best, 1);
        }
    }

    // Each step swaps the position the walk leaves with the one it enters; the buffer travels as the
    // state, and a visit has nothing to do.
    private readonly struct SwapHooks<Element, TStorage> : ITopDownHooks<int, TStorage>
        where TStorage : struct, IIndexedBuffer<Element>
    {
        static void ITopDownHooks<int, TStorage>.Visit(int node, TStorage state, int depth, NodePosition position)
        {
        }

        static TStorage ITopDownHooks<int, TStorage>.Descend(int parent, TStorage parentState, int child)
        {
            var held = parentState.Get(parent);
            parentState.Set(parent, parentState.Get(child));
            parentState.Set(child, held);

            return parentState;
        }
    }
}
