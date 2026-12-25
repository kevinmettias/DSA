using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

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
        var leaf = index;

        // Down to a leaf along the first of each level's highest-priority children, comparing children only.
        for (var next = HeapChildren.HighestPriority<Element, TOrder, TTree, TStorage>(tree, store, leaf); next >= 0;
             next = HeapChildren.HighestPriority<Element, TOrder, TTree, TStorage>(tree, store, leaf))
        {
            leaf = next;
        }

        PlaceOnPath<Element, TOrder, TTree, TStorage>(tree, store, index, leaf);
    }

    // Puts the element at the start in its place on the path from the start down to the leaf: back up to the
    // deepest node on the path that strictly outranks it, then shift the path from the start's child down to
    // that node up one level and put the element there.
    private static void PlaceOnPath<Element, TOrder, TTree, TStorage>(TTree tree, TStorage store, int index, int leaf)
        where TOrder : struct, IHeapOrder<Element>
        where TTree : struct, ICompleteTreeIndex
        where TStorage : struct, IIndexedBuffer<Element>
    {
        var held = store.Get(index);
        var stop = leaf;

        while (stop != index && !TOrder.HasPriority(store.Get(stop), held))
        {
            stop = tree.Parent(stop);
        }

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
