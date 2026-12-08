namespace DSAExperimentation.DataStructures.Graphs;

// A children view that can also be swept by a cursor (program B, item 2): the cursor gives the children in
// the same order as Get(0) to Get(Count - 1), so an engine may read either. Indexed access stays the
// general contract - an engine that needs a position (a resumable frame, a child-order adapter) reads Get -
// and the cursor is the specialization an engine that only sweeps can take where a view offers it.
/// <summary>A children view that a cursor can also sweep, in the same order as its indexes.</summary>
/// <typeparam name="TNode">The child type.</typeparam>
/// <typeparam name="TCursor">The cursor, which may be a ref struct.</typeparam>
public interface ICursorChildren<TNode, TCursor> : IChildren<TNode>
    where TCursor : IChildCursor<TNode>, allows ref struct
{
    /// <summary>Starts a sweep over the children.</summary>
    /// <returns>A cursor at the first child.</returns>
    TCursor Sweep();
}
