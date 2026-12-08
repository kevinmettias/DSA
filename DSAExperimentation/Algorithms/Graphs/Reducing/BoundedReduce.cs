using DSAExperimentation.Algorithms.Graphs.Walking;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Cursors;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;

namespace DSAExperimentation.Algorithms.Graphs.Reducing;

// The depth-first reduce under bounded execution (program C, C2's first consumer; program B, C1's first
// consumer): Reduce.Tree's and Reduce.Graph's depth-first order with the call stack replaced by a stack of
// frames the caller supplies and bounds, and each frame's hold on its node's children chosen as a cursor
// strategy. It is a second strategy beside the recursive reduce, not its replacement: the recursive form
// keeps its call stack, this one keeps a caller's buffer, and both enter and exit the same nodes in the
// same order.
//
// Resources, each the caller's: the frames (a BoundedStack over any IIndexedBuffer, its capacity the
// bound on depth), the visited set for a graph walk (any IVertexSet, which accumulates as Reduce.Graph's
// does), and the state. Exhaustion is an outcome, not an exception: FramesExhausted reports that a node
// needed a frame past the capacity, with the reduce so far and the open path left on the stack. A run
// that completes, or that the algebra stops early, leaves the stack empty for reuse.
//
// Allocation: over a fixed buffer and a frame cursor that keeps a view or a position (indexed, resumed,
// carried), the walk allocates nothing of its own per node; the materialized cursor allocates a child array
// per node by design, and the adjacency and the algebra allocate what they allocate.
/// <summary>The depth-first reduce over a caller-supplied, bounded stack of frames, reporting exhaustion as an outcome.</summary>
public static class BoundedReduce
{
    /// <summary>Reduces a tree depth-first from a root, every node entered once, over a bounded stack of frames.</summary>
    /// <param name="successors">The tree's adjacency.</param>
    /// <param name="root">The node the walk starts from.</param>
    /// <param name="seed">The state the reduce starts from.</param>
    /// <param name="frames">An empty stack of frames; its capacity bounds the depth the walk can reach.</param>
    /// <returns>Completed with the reduced state, or FramesExhausted with the reduce so far and the open path on the stack.</returns>
    public static BoundedRun<TState> DepthFirstTree<TSuccessors, TVertex, TChildren, TCursor, TAlgebra, TState, TFrames>(
        TSuccessors successors, TVertex root, TState seed, BoundedStack<WalkFrame<TVertex, TCursor>, TFrames> frames)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TCursor : struct, IFrameCursor<TCursor, TVertex, TSuccessors, TChildren>
        where TAlgebra : struct, IReduceAlgebra<TVertex, TState>
        where TFrames : struct, IIndexedBuffer<WalkFrame<TVertex, TCursor>>
        => BoundedDepthFirstWalk.Walk<TVertex, TSuccessors, TChildren, TCursor, UnguardedVisit<TVertex>, TAlgebra, TState, TFrames>(
            successors, root, seed, default, frames);

    /// <summary>Reduces a graph depth-first from a root, each vertex entered once, over a bounded stack of frames.</summary>
    /// <param name="successors">The graph's adjacency.</param>
    /// <param name="root">The vertex the walk starts from.</param>
    /// <param name="seed">The state the reduce starts from.</param>
    /// <param name="visited">The vertices already walked, which the walk extends; a vertex in it is not entered.</param>
    /// <param name="frames">An empty stack of frames; its capacity bounds the depth the walk can reach.</param>
    /// <returns>Completed with the reduced state, or FramesExhausted with the reduce so far and the open path on the stack.</returns>
    public static BoundedRun<TState> DepthFirstGraph<TSuccessors, TVertex, TChildren, TCursor, TAlgebra, TState, TVisited, TFrames>(
        TSuccessors successors, TVertex root, TState seed, TVisited visited, BoundedStack<WalkFrame<TVertex, TCursor>, TFrames> frames)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TCursor : struct, IFrameCursor<TCursor, TVertex, TSuccessors, TChildren>
        where TAlgebra : struct, IReduceAlgebra<TVertex, TState>
        where TVisited : struct, IVertexSet<TVertex>
        where TFrames : struct, IIndexedBuffer<WalkFrame<TVertex, TCursor>>
    {
        if (!visited.Add(root))
        {
            return new BoundedRun<TState>(RunOutcome.Completed, seed);
        }

        return BoundedDepthFirstWalk.Walk<TVertex, TSuccessors, TChildren, TCursor, SetVisitGuard<TVertex, TVisited>, TAlgebra, TState, TFrames>(
            successors, root, seed, new SetVisitGuard<TVertex, TVisited>(visited), frames);
    }
}
