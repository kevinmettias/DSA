namespace DSAExperimentation.DataStructures.Graphs;

// A children view whose enumeration can be suspended and resumed (program B, C1, option (b)): the place
// reached is a plain value, TState, that the caller keeps anywhere - a traversal frame in an array, a
// field - and hands back to any view of the same node to take the next child. The view keeps the state's
// meaning; the holder keeps only the value. So a depth-first walk can leave a node for a child and come
// back to the next sibling without re-reading the children before it, which indexed access over a store
// such as a hash map cannot do (its Get(i) walks i entries).
//
// Capability and lifetime are separate axes: ICursorChildren's sweep is sequential access whose cursor may
// be a ref struct, alive only on the stack; this is the same order as a value with no such limit. The
// children come in the order Get(0) to Get(Count - 1) names them. A state is good while the node's
// children are unchanged; what resuming one afterwards does is the view's to state.
/// <summary>A children view whose enumeration resumes from a stored position, in the same order as its indexes.</summary>
/// <typeparam name="TNode">The child type.</typeparam>
/// <typeparam name="TState">The stored position: a plain value, kept wherever the caller likes.</typeparam>
public interface IResumableChildren<TNode, TState> : IChildren<TNode>
    where TState : struct
{
    /// <summary>The position before the first child.</summary>
    /// <returns>A position that <see cref="TryNext"/> moves through the children.</returns>
    TState Start();

    /// <summary>Moves a stored position to the next child and reads it.</summary>
    /// <param name="state">The position, advanced in place.</param>
    /// <param name="child">The next child, or the default when none is left.</param>
    /// <returns>True while a child remains; false at the end.</returns>
    bool TryNext(ref TState state, out TNode child);
}
