using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

// The child every sift descends to, written once: the first of a position's highest-priority children.
// A child replaces the best so far only when it strictly outranks it, so among equal children the first is
// taken - the rule SwapSift, HoleSift, BottomUpSift and WalkSift share, which is why from the same array they
// leave the same array. The swap and hole sifts then move down only while that child outranks the moving
// element; the bottom-up sift follows it to a leaf without asking.
internal static class HeapChildren
{
    // The first of the position's highest-priority children, or -1 when it has no child in the buffer.
    internal static int HighestPriority<Element, TOrder, TTree, TStorage>(TTree tree, TStorage store, int index)
        where TOrder : struct, IHeapOrder<Element>
        where TTree : struct, ICompleteTreeIndex
        where TStorage : struct, IIndexedBuffer<Element>
    {
        var first = tree.FirstChild(index);

        if (first >= store.Count)
        {
            return -1;
        }

        var best = first;

        for (var offset = 1; offset < tree.BranchingFactor && first + offset < store.Count; offset++)
        {
            if (TOrder.HasPriority(store.Get(first + offset), store.Get(best)))
            {
                best = first + offset;
            }
        }

        return best;
    }
}
