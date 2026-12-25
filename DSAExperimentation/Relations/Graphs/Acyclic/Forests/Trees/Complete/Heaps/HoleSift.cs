using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

// The hole sift: the moving element is held aside, the elements it passes move one level into the hole
// it leaves, and it is written once where it stops - one write per level instead of a swap's three. It
// makes SwapSift's comparisons in SwapSift's order (a child against the best so far, the held element
// standing for the node until a child beats it), so it stops at the same node and leaves the same array.
/// <summary>The sift that moves a hole instead of swapping, writing the moving element once.</summary>
public readonly struct HoleSift : IHeapMaintenance
{
    /// <inheritdoc/>
    public static void SiftUp<Element, TOrder, TTree, TStorage>(TTree tree, TStorage store, int index)
        where TOrder : struct, IHeapOrder<Element>
        where TTree : struct, ICompleteTreeIndex
        where TStorage : struct, IIndexedBuffer<Element>
    {
        var held = store.Get(index);

        while (index > 0)
        {
            var parent = tree.Parent(index);
            var above = store.Get(parent);

            if (!TOrder.HasPriority(held, above))
            {
                break;
            }

            store.Set(index, above);
            index = parent;
        }

        store.Set(index, held);
    }

    /// <inheritdoc/>
    public static void SiftDown<Element, TOrder, TTree, TStorage>(TTree tree, TStorage store, int index)
        where TOrder : struct, IHeapOrder<Element>
        where TTree : struct, ICompleteTreeIndex
        where TStorage : struct, IIndexedBuffer<Element>
    {
        var held = store.Get(index);
        var best = HeapChildren.HighestPriority<Element, TOrder, TTree, TStorage>(tree, store, index);

        while (best >= 0 && TOrder.HasPriority(store.Get(best), held))
        {
            store.Set(index, store.Get(best));
            index = best;
            best = HeapChildren.HighestPriority<Element, TOrder, TTree, TStorage>(tree, store, index);
        }

        store.Set(index, held);
    }
}
