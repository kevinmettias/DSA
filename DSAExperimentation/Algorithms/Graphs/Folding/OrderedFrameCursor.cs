using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Cursors;

namespace DSAExperimentation.Algorithms.Graphs.Folding;

// The frame cursor the memoizing tiers' ordered forms walk with (program S, S14): a vertex's children in
// TOrder's order, read by index. It composes an ordered successor view with IndexedFrameCursor, so
// FoldIteration, written over any cursor, still folds children in the order the recursion does without
// keeping a second index-advance body.
internal struct OrderedFrameCursor<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>
    : IFrameCursor<OrderedFrameCursor<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>, TVertex, TSuccessors, TChildren>
    where TVertex : notnull
    where TSuccessors : struct, ISuccessors<TVertex, TChildren>
    where TChildren : struct, IChildren<TVertex>
    where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
    where TOrderedChildren : struct, IChildren<TVertex>
{
    private readonly OrderedSuccessors _ordered;
    private IndexedFrameCursor<TVertex, OrderedSuccessors, TOrderedChildren> _cursor;

    private OrderedFrameCursor(TSuccessors successors, TVertex node)
    {
        _ordered = new(successors);
        _cursor = IndexedFrameCursor<TVertex, OrderedSuccessors, TOrderedChildren>.Open(_ordered, node);
    }

    public static OrderedFrameCursor<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren> Open(TSuccessors successors, TVertex node) =>
        new(successors, node);

    public bool TryNext(TSuccessors successors, TVertex node, out TVertex child) =>
        _cursor.TryNext(_ordered, node, out child);

    // The successor value with the child order applied, so IndexedFrameCursor reads the ordered view.
    private readonly struct OrderedSuccessors(TSuccessors successors) : ISuccessors<TVertex, TOrderedChildren>
    {
        public TOrderedChildren Successors(TVertex vertex) => TOrder.Apply(successors.Successors(vertex));
    }
}
