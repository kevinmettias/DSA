namespace DSAExperimentation.DataStructures.Graphs.Cursors;

// What a traversal frame keeps of a node's children between visits (program B, C1): the place reached
// in the node's enumeration, so a depth-first walk that returns from a child takes the next sibling
// without starting the enumeration over. Which representation of that place a frame holds is a strategy,
// a type argument, so the engine is written once and the strategies are compared on the same walk:
// - IndexedFrameCursor: the view and the next index - indexed access, what the recursive walk does;
// - ResumedFrameCursor: only the resumable position, the view re-read from the node at each step (C1's
//   option (b): the frame keeps a value, the representation its meaning);
// - CarriedFrameCursor: the view and the resumable position together, a plain value cursor (option (a));
// - MaterializedFrameCursor: the children copied once into an array the frame owns (option (c), the
//   reference strategy, which allocates per node).
//
// Every strategy is a struct a frame stores by value, so frames can live in an array the caller owns;
// TryNext advances the cursor in place, so an engine reads a frame, advances its cursor and writes the
// frame back. Each gives the children in the order Get(0) to Get(Count - 1) names them.
/// <summary>The place a traversal frame keeps in a node's children, advanced in place.</summary>
/// <typeparam name="TSelf">The cursor type itself.</typeparam>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TSuccessors">The adjacency the children are read from.</typeparam>
/// <typeparam name="TChildren">The adjacency's children view.</typeparam>
public interface IFrameCursor<TSelf, TVertex, TSuccessors, TChildren>
    where TSelf : struct, IFrameCursor<TSelf, TVertex, TSuccessors, TChildren>
    where TVertex : notnull
    where TSuccessors : struct, ISuccessors<TVertex, TChildren>
    where TChildren : struct, IChildren<TVertex>
{
    /// <summary>A cursor before a node's first child.</summary>
    /// <param name="successors">The adjacency.</param>
    /// <param name="node">The node whose children the cursor walks.</param>
    /// <returns>The cursor.</returns>
    static abstract TSelf Open(TSuccessors successors, TVertex node);

    /// <summary>Moves to the node's next child and reads it.</summary>
    /// <param name="successors">The adjacency the cursor was opened over.</param>
    /// <param name="node">The node the cursor was opened on.</param>
    /// <param name="child">The next child, or the default when none is left.</param>
    /// <returns>True while a child remains.</returns>
    bool TryNext(TSuccessors successors, TVertex node, out TVertex child);
}
