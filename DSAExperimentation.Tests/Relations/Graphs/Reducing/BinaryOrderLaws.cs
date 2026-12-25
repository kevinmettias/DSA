using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Tests.Relations.Graphs.Reducing.Fixtures;

namespace DSAExperimentation.Tests.Relations.Graphs.Reducing;

// The binary orders' laws, stated over a sequence and the slots it was read from, each returning its
// violations so the suite asserts none and the negative tests assert some (§21.5: laws, not agreement
// with another walk). A node's position against its two slot subtrees is the whole of each order:
// pre-order puts the node before both subtrees, post-order after both, in-order between them, and
// every order puts the left slot's subtree before the right slot's.
internal static class BinaryOrderLaws
{
    internal static List<string> PermutationViolations<TVertex>(IReadOnlyList<TVertex> sequence, int nodeCount)
        where TVertex : notnull
    {
        var violations = new List<string>();

        if (sequence.Count != nodeCount)
        {
            violations.Add($"the order visited {sequence.Count} nodes of {nodeCount}");
        }

        var distinct = sequence.Distinct().Count();

        if (distinct != sequence.Count)
        {
            violations.Add($"the order visited {sequence.Count - distinct} node(s) twice");
        }

        return violations;
    }

    internal static List<string> PreOrderViolations<TVertex, TSlots, TSource>(
        IReadOnlyList<TVertex> sequence, TSource source)
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex>
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots> =>
        PlacementViolations<TVertex, TSlots, TSource>(sequence, source, NodePlacement.BeforeBoth);

    internal static List<string> InOrderViolations<TVertex, TSlots, TSource>(
        IReadOnlyList<TVertex> sequence, TSource source)
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex>
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots> =>
        PlacementViolations<TVertex, TSlots, TSource>(sequence, source, NodePlacement.Between);

    internal static List<string> PostOrderViolations<TVertex, TSlots, TSource>(
        IReadOnlyList<TVertex> sequence, TSource source)
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex>
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots> =>
        PlacementViolations<TVertex, TSlots, TSource>(sequence, source, NodePlacement.AfterBoth);

    internal static List<string> SearchOrderViolations(IReadOnlyList<int> values)
    {
        var violations = new List<string>();

        for (var position = 1; position < values.Count; position++)
        {
            if (values[position] < values[position - 1])
            {
                violations.Add($"{values[position]} follows {values[position - 1]} in a search tree's in-order");
            }
        }

        return violations;
    }

    private static List<string> PlacementViolations<TVertex, TSlots, TSource>(
        IReadOnlyList<TVertex> sequence, TSource source, NodePlacement placement)
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex>
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
    {
        var positions = new Dictionary<TVertex, int>();

        for (var position = 0; position < sequence.Count; position++)
        {
            positions.TryAdd(sequence[position], position);
        }

        var violations = new List<string>();

        foreach (var node in sequence)
        {
            var slots = source.SlotsOf(node);
            var left = SubtreePositions<TVertex, TSlots, TSource>(source, slots, 0, positions);
            var right = SubtreePositions<TVertex, TSlots, TSource>(source, slots, 1, positions);
            var at = positions[node];

            if (IsLeftSubtreeAfterRight(left, right))
            {
                violations.Add($"a node at {at} has a left-subtree node after a right-subtree node");
            }

            if (!IsPlaced(at, left, right, placement))
            {
                violations.Add($"a node at {at} is not placed {placement} its subtrees");
            }
        }

        return violations;
    }

    private static bool IsLeftSubtreeAfterRight(List<int> left, List<int> right) =>
        left.Count > 0 && right.Count > 0 && left.Max() > right.Min();

    // The positions a slot's subtree holds; none for an empty slot.
    private static List<int> SubtreePositions<TVertex, TSlots, TSource>(
        TSource source, TSlots slots, int slot, Dictionary<TVertex, int> positions)
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex>
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
    {
        if (!slots.HasChildIn(slot))
        {
            return [];
        }

        return Positions<TVertex, TSlots, TSource>(source, SlotReads.ChildIn<TVertex, TSlots>(slots, slot), positions);
    }

    private static bool IsPlaced(int at, List<int> left, List<int> right, NodePlacement placement) => placement switch
    {
        NodePlacement.BeforeBoth => left.All(p => p > at) && right.All(p => p > at),
        NodePlacement.Between => left.All(p => p < at) && right.All(p => p > at),
        _ => left.All(p => p < at) && right.All(p => p < at),
    };

    // Every position a subtree's nodes hold, read by slot; a node the sequence missed holds none, which
    // the permutation law reports.
    private static List<int> Positions<TVertex, TSlots, TSource>(
        TSource source, TVertex root, Dictionary<TVertex, int> positions)
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex>
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
    {
        var found = new List<int>();
        var pending = new Stack<TVertex>();
        pending.Push(root);

        while (pending.Count > 0)
        {
            var node = pending.Pop();

            if (positions.TryGetValue(node, out var position))
            {
                found.Add(position);
            }

            var slots = source.SlotsOf(node);

            for (var slot = 0; slot < 2; slot++)
            {
                if (slots.HasChildIn(slot))
                {
                    pending.Push(SlotReads.ChildIn<TVertex, TSlots>(slots, slot));
                }
            }
        }

        return found;
    }

    private enum NodePlacement
    {
        BeforeBoth,
        Between,
        AfterBoth,
    }
}
