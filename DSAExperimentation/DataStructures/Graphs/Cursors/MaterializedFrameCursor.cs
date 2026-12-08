namespace DSAExperimentation.DataStructures.Graphs.Cursors;

// The reference strategy (C1, option (c)): a node's children copied once, when its frame opens, into an
// array the frame owns, and read from it by position. It works over any children view and is stable
// against the store changing during the walk, at a cost the others do not pay: one array allocated per
// node opened, k slots held per open frame, and the copy itself costing what k reads by Get cost (over a
// hash map that is the O(k^2) the resumable cursors avoid, paid once per node). It is the comparison
// point, not a default; an engine that must allocate nothing per node takes another strategy.
/// <summary>A frame cursor that copies a node's children into its own array when it opens.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TSuccessors">The adjacency.</typeparam>
/// <typeparam name="TChildren">The adjacency's children view.</typeparam>
public struct MaterializedFrameCursor<TVertex, TSuccessors, TChildren> : IFrameCursor<MaterializedFrameCursor<TVertex, TSuccessors, TChildren>, TVertex, TSuccessors, TChildren>
    where TVertex : notnull
    where TSuccessors : struct, ISuccessors<TVertex, TChildren>
    where TChildren : struct, IChildren<TVertex>
{
    private readonly TVertex[] _children;
    private int _next;

    private MaterializedFrameCursor(TVertex[] children)
    {
        _children = children;
        _next = 0;
    }

    /// <inheritdoc/>
    public static MaterializedFrameCursor<TVertex, TSuccessors, TChildren> Open(TSuccessors successors, TVertex node)
    {
        var view = successors.Successors(node);
        var children = new TVertex[view.Count];

        for (var index = 0; index < children.Length; index++)
        {
            children[index] = view.Get(index);
        }

        return new MaterializedFrameCursor<TVertex, TSuccessors, TChildren>(children);
    }

    /// <inheritdoc/>
    public bool TryNext(TSuccessors successors, TVertex node, out TVertex child)
    {
        if (_next == _children.Length)
        {
            // presumption: allow -- child is only meaningful when this returns true, the TryGet contract.
            child = default!;
            return false;
        }

        child = _children[_next++];
        return true;
    }
}
