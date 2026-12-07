using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.Algorithms.Graphs.Walking;
using DSAExperimentation.Algorithms.Graphs.Reducing;

namespace DSAExperimentation.Algorithms.Graphs.Dags.Trees.Reducing;

// In-order over slots: the left slot's subtree, then the node, then the right slot's subtree, Enter
// firing between the two subtrees and Exit never, as InOrderReduceOrder does for the dedicated
// BinaryTreeNode. Presence is asked through HasChildIn before ChildIn is read (D35's settled shape),
// so a dense value vertex's empty slot is never followed. The stop check is chosen from the
// algebra's StopsEarly once per walk, as InOrderReduceOrder and DepthFirstReduceOrder choose it.
//
// InOrderReduceOrder stays for the class node it was written for. This one takes any slots source,
// which is what gives a value-vertex tree - a BinaryTreeForm's indices - an in-order at all. No visit
// guard: the source must present a tree (see IBinaryOrderStrategy).
/// <summary>Walks a binary tree in-order by slot - left subtree, node, right subtree - entering each node between its subtrees.</summary>
/// <typeparam name="TVertex">A node of the tree.</typeparam>
/// <typeparam name="TSlots">One node's slot view.</typeparam>
public readonly struct InOrderSlotReduceOrder<TVertex, TSlots> : IBinaryOrderStrategy<TVertex, TSlots>
    where TVertex : notnull
    where TSlots : struct, IBinaryChildSlots<TVertex>
{
    private const int LeftSlot = BinaryChildSlot.Left;

    private const int RightSlot = BinaryChildSlot.Right;

    private const string PresenceLawMessage = "An in-order walk read a slot whose HasChildIn answered true and whose ChildIn answered null.";

    static TState IBinaryOrderStrategy<TVertex, TSlots>.Evaluate<TSource, TAlgebra, TState>(
        TVertex root, TState seed, TSource source)
    {
        if (TAlgebra.StopsEarly)
        {
            return Visit<TSource, TAlgebra, TState, AlgebraStopCheck>(root, 0, seed, source);
        }

        return Visit<TSource, TAlgebra, TState, NoStopCheck>(root, 0, seed, source);
    }

    static TState IBinaryOrderStrategy<TVertex, TSlots>.EvaluateFrom<TSource, TAlgebra, TState>(
        IEnumerable<TVertex> roots, TState seed, TSource source)
    {
        if (TAlgebra.StopsEarly)
        {
            return VisitEach<TSource, TAlgebra, TState, AlgebraStopCheck>(roots, seed, source);
        }

        return VisitEach<TSource, TAlgebra, TState, NoStopCheck>(roots, seed, source);
    }

    // Each root's tree in turn, over the one state.
    private static TState VisitEach<TSource, TAlgebra, TState, TStopCheck>(
        IEnumerable<TVertex> roots, TState state, TSource source)
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
        where TAlgebra : struct, IReduceAlgebra<TVertex, TState>
        where TStopCheck : struct, IStopCheck
    {
        foreach (var root in roots)
        {
            state = Visit<TSource, TAlgebra, TState, TStopCheck>(root, 0, state, source);

            if (TStopCheck.IsEnabled && TAlgebra.IsDone(state))
            {
                return state;
            }
        }

        return state;
    }

    // The left slot's subtree, then the node, then the right slot's; a done state returns at once,
    // and each caller up the recursion checks again after its own left subtree returns. One method,
    // as InOrderReduceOrder's Visit is: a helper per section would be one more frame per level.
    private static TState Visit<TSource, TAlgebra, TState, TStopCheck>(
        TVertex node, int depth, TState state, TSource source)
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
        where TAlgebra : struct, IReduceAlgebra<TVertex, TState>
        where TStopCheck : struct, IStopCheck
    {
        var slots = source.SlotsOf(node);

        if (slots.HasChildIn(LeftSlot))
        {
            state = Visit<TSource, TAlgebra, TState, TStopCheck>(Present(slots, LeftSlot), depth + 1, state, source);

            if (TStopCheck.IsEnabled && TAlgebra.IsDone(state))
            {
                return state;
            }
        }

        state = TAlgebra.Enter(state, node, depth);

        if (TStopCheck.IsEnabled && TAlgebra.IsDone(state))
        {
            return state;
        }

        if (slots.HasChildIn(RightSlot))
        {
            return Visit<TSource, TAlgebra, TState, TStopCheck>(Present(slots, RightSlot), depth + 1, state, source);
        }

        return state;
    }

    // HasChildIn has just answered true, so the read is the child: IBinaryChildSlots' law. A witness that
    // answers null here breaks it, and the walk says so rather than skip a subtree, as
    // ChildSlotsChildren does on the same read.
    private static TVertex Present(TSlots slots, int slot) =>
        slots.ChildIn(slot) is { } child ? child : MissingChild();

    private static TVertex MissingChild() => throw new InvalidOperationException(PresenceLawMessage);
}
