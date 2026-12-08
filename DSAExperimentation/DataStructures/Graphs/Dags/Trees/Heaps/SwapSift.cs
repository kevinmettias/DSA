using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Sequences.Arrays;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

// The textbook sift, as DaryHeap writes it: the moving element is swapped with its parent, or with its
// highest-priority child, one level at a time. Three writes per level. A child replaces the best so far
// only when it strictly outranks it, so among equal children the first is taken - the rule every
// strategy here shares, which is why they leave the same array.
/// <summary>The sift that swaps the moving element one level at a time.</summary>
public readonly struct SwapSift : IHeapMaintenance
{
    /// <inheritdoc/>
    public static void SiftUp<Element, TOrder, TTree, TStorage>(TTree tree, TStorage store, int index)
        where TOrder : struct, IHeapOrder<Element>
        where TTree : struct, ICompleteTreeIndex
        where TStorage : struct, IIndexedBuffer<Element>
    {
        while (index > 0)
        {
            var parent = tree.Parent(index);

            if (!TOrder.HasPriority(store.Get(index), store.Get(parent)))
            {
                return;
            }

            Swap<Element, TStorage>(store, index, parent);
            index = parent;
        }
    }

    /// <inheritdoc/>
    public static void SiftDown<Element, TOrder, TTree, TStorage>(TTree tree, TStorage store, int index)
        where TOrder : struct, IHeapOrder<Element>
        where TTree : struct, ICompleteTreeIndex
        where TStorage : struct, IIndexedBuffer<Element>
    {
        while (true)
        {
            var best = index;
            var first = tree.FirstChild(index);

            for (var offset = 0; offset < tree.BranchingFactor; offset++)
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

            if (best == index)
            {
                return;
            }

            Swap<Element, TStorage>(store, index, best);
            index = best;
        }
    }

    private static void Swap<Element, TStorage>(TStorage store, int first, int second)
        where TStorage : struct, IIndexedBuffer<Element>
    {
        var held = store.Get(first);
        store.Set(first, store.Get(second));
        store.Set(second, held);
    }
}
