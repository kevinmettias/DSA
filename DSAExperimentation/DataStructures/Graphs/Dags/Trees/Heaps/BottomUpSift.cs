using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Sequences.Arrays;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

// Floyd's bottom-up sift down (Floyd 1964; Wegener's bottom-up heapsort): first descend to a leaf along the
// highest-priority children, comparing only children with each other, then climb back up from that leaf
// to where the moving element belongs, and shift the path above it up one level. An element popped from
// the root usually belongs near the bottom, so the climb is short and each level of the descent costs d - 1
// comparisons instead of d. Sift up is the hole sift's: there is nothing to save going up.
//
// It leaves SwapSift's array. The descent takes the same child at each level (the first of the
// highest-priority children), and along that path priorities only fall, so the nodes that strictly
// outrank the moving element are a prefix of it: the climb stops at the last of them, where SwapSift's
// descent would have stopped.
/// <summary>Floyd's bottom-up sift: descend to a leaf comparing children only, then climb back to the element's place.</summary>
public readonly struct BottomUpSift : IHeapMaintenance
{
    /// <inheritdoc/>
    public static void SiftUp<Element, TOrder, TTree, TStorage>(TTree tree, TStorage store, int index)
        where TOrder : struct, IHeapOrder<Element>
        where TTree : struct, ICompleteTreeIndex
        where TStorage : struct, IIndexedBuffer<Element>
        => HoleSift.SiftUp<Element, TOrder, TTree, TStorage>(tree, store, index);

    /// <inheritdoc/>
    public static void SiftDown<Element, TOrder, TTree, TStorage>(TTree tree, TStorage store, int index)
        where TOrder : struct, IHeapOrder<Element>
        where TTree : struct, ICompleteTreeIndex
        where TStorage : struct, IIndexedBuffer<Element>
    {
        var held = store.Get(index);
        var leaf = index;

        // Down to a leaf along the first of each level's highest-priority children.
        while (true)
        {
            var first = tree.FirstChild(leaf);

            if (first >= store.Count)
            {
                break;
            }

            var best = first;

            for (var offset = 1; offset < tree.BranchingFactor; offset++)
            {
                var child = first + offset;

                if (child >= store.Count)
                {
                    break;
                }

                if (TOrder.HasPriority(store.Get(child), store.Get(best)))
                {
                    best = child;
                }
            }

            leaf = best;
        }

        // Back up to the deepest node on the path that strictly outranks the held element.
        var stop = leaf;

        while (stop != index && !TOrder.HasPriority(store.Get(stop), held))
        {
            stop = tree.Parent(stop);
        }

        // Shift the path from the start's child down to the stop up one level, and put the element there.
        var carried = held;

        while (stop != index)
        {
            var displaced = store.Get(stop);
            store.Set(stop, carried);
            carried = displaced;
            stop = tree.Parent(stop);
        }

        store.Set(index, carried);
    }
}
