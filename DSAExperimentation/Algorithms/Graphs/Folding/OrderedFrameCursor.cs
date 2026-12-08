using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Cursors;

namespace DSAExperimentation.Algorithms.Graphs.Folding;

// The frame cursor the memoizing tiers' ordered forms walk with (program S, S14): a vertex's children in
// TOrder's order, read by index - IndexedFrameCursor with the child order applied first, so FoldIteration,
// written over any cursor, still folds children in the order the recursion does.
internal struct OrderedFrameCursor<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>
    : IFrameCursor<OrderedFrameCursor<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>, TVertex, TSuccessors, TChildren>
    where TVertex : notnull
    where TSuccessors : struct, ISuccessors<TVertex, TChildren>
    where TChildren : struct, IChildren<TVertex>
    where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
    where TOrderedChildren : struct, IChildren<TVertex>
{
    private readonly TOrderedChildren _children;
    private int _next;

    private OrderedFrameCursor(TOrderedChildren children) => _children = children;

    public static OrderedFrameCursor<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren> Open(TSuccessors successors, TVertex node) =>
        new(TOrder.Apply(successors.Successors(node)));

    public bool TryNext(TSuccessors successors, TVertex node, out TVertex child)
    {
        if (_next == _children.Count)
        {
            child = default!;
            return false;
        }

        child = _children.Get(_next);
        _next++;
        return true;
    }
}
