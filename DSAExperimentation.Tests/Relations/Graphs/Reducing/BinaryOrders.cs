using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Reducing;
using DSAExperimentation.Relations.Graphs.Reducing;
using DSAExperimentation.Tests.Relations.Graphs.Reducing.Fixtures;

namespace DSAExperimentation.Tests.Relations.Graphs.Reducing;

// The three orders of a binary tree read through one slots source: pre-order and post-order as the
// tree tier's depth-first Enter and Exit over SlotTreeSuccessors, in-order as the binary tier's
// InOrderSlotReduceOrder - the split P3.2 states, where only the slot order needs the binary tier.
internal static class BinaryOrders
{
    internal static List<TVertex> PreOrder<TVertex, TSlots, TSource>(TSource source, TVertex root)
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex>
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots> =>
        Reduce.Tree<
            SlotTreeSuccessors<TVertex, TSlots, TSource>, TVertex, ChildSlotsChildren<TVertex, TSlots>,
            DepthFirstReduceOrder<TVertex>, EnteredListReduceAlgebra<TVertex>, List<TVertex>>(new(source), root, []);

    internal static List<TVertex> PostOrder<TVertex, TSlots, TSource>(TSource source, TVertex root)
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex>
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots> =>
        Reduce.Tree<
            SlotTreeSuccessors<TVertex, TSlots, TSource>, TVertex, ChildSlotsChildren<TVertex, TSlots>,
            DepthFirstReduceOrder<TVertex>, ExitedListReduceAlgebra<TVertex>, List<TVertex>>(new(source), root, []);

    internal static List<TVertex> InOrder<TVertex, TSlots, TSource>(TSource source, TVertex root)
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex>
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots> =>
        Reduce.Binary<
            TSource, TVertex, TSlots, InOrderSlotReduceOrder<TVertex, TSlots>,
            EnteredListReduceAlgebra<TVertex>, List<TVertex>>(source, root, []);

    internal static int Height<TVertex, TSlots, TSource>(TSource source, TVertex root)
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex>
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots> =>
        Reduce.Binary<
            TSource, TVertex, TSlots, InOrderSlotReduceOrder<TVertex, TSlots>,
            MaxDepthReduceAlgebra<TVertex>, int>(source, root);

    // The longest path in edges, read by slot: at each node, the two subtrees' heights plus the edges
    // down to them. A test-side reference, not an order under test.
    internal static int Diameter<TVertex, TSlots, TSource>(TSource source, TVertex root)
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex>
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
    {
        var best = 0;
        HeightThroughSlots<TVertex, TSlots, TSource>(source, root, ref best);

        return best;
    }

    private static int HeightThroughSlots<TVertex, TSlots, TSource>(TSource source, TVertex node, ref int best)
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex>
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
    {
        var slots = source.SlotsOf(node);
        var left = EdgesBelow<TVertex, TSlots, TSource>(source, slots, 0, ref best);
        var right = EdgesBelow<TVertex, TSlots, TSource>(source, slots, 1, ref best);
        best = Math.Max(best, left + right);

        return Math.Max(left, right);
    }

    // The edges from a node down through one slot to the deepest node beneath it; none for an empty slot.
    private static int EdgesBelow<TVertex, TSlots, TSource>(TSource source, TSlots slots, int slot, ref int best)
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex>
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
    {
        if (!slots.HasChildIn(slot))
        {
            return 0;
        }

        return 1 + HeightThroughSlots<TVertex, TSlots, TSource>(source, SlotReads.ChildIn<TVertex, TSlots>(slots, slot), ref best);
    }
}
