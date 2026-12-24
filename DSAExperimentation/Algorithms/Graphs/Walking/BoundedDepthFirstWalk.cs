using DSAExperimentation.Algorithms.Graphs.Reducing;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Cursors;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;

namespace DSAExperimentation.Algorithms.Graphs.Walking;

// DepthFirstWalk with its call stack made explicit (program C, C2) and its frames' hold on each node's
// children made a strategy (program B, C1). The recursion's frames become WalkFrame values in a stack the
// caller supplies, with a capacity the caller states; each frame keeps the node, its depth and a cursor
// in the node's children (TCursor: indexed, resumed, carried or materialized), so returning from a child
// resumes the parent's enumeration where it was rather than reading the parent's children again.
//
// It enters, exits and stops exactly as DepthFirstWalk does - Enter on the way down, Exit on the way up,
// children in their order, and an algebra that says it is done ends the walk with no further Enter or
// Exit - so the two are interchangeable wherever the stack is not a concern; the tests hold them to the
// same events. What it adds is a bound and what happens at it:
// - A node gets its frame before it is entered, so every node entered has a frame, and a node is never
//   entered without room to walk it.
// - When a child is admitted and no frame is left, the walk stops with FramesExhausted: the child is not
//   entered (though a graph-safe guard has already marked it visited), the state is the reduce so far,
//   and the stack holds the open path, root at the bottom, as it stood - the partial result.
// - Run to completion or stopped early by the algebra, the walk leaves the stack empty.
internal static class BoundedDepthFirstWalk
{
    internal static BoundedRun<TState> Walk<TVertex, TSuccessors, TChildren, TCursor, TGuard, TStep, TState, TFrames>(
        TSuccessors successors, TVertex root, TState state, TGuard guard, BoundedStack<WalkFrame<TVertex, TCursor>, TFrames> frames)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TCursor : struct, IFrameCursor<TCursor, TVertex, TSuccessors, TChildren>
        where TGuard : struct, IVisitGuard<TVertex>
        where TStep : struct, IReduceAlgebra<TVertex, TState>
        where TFrames : struct, IIndexedBuffer<WalkFrame<TVertex, TCursor>>
    {
        var stopsEarly = TStep.StopsEarly;

        if (stopsEarly && TStep.IsDone(state))
        {
            return new BoundedRun<TState>(RunOutcome.Completed, state);
        }

        if (!frames.TryPush(new WalkFrame<TVertex, TCursor>(root, 0, TCursor.Open(successors, root))))
        {
            return new BoundedRun<TState>(RunOutcome.FramesExhausted, state);
        }

        state = TStep.Enter(state, root, 0);

        if (stopsEarly && TStep.IsDone(state))
        {
            frames.Clear();
            return new BoundedRun<TState>(RunOutcome.Completed, state);
        }

        while (frames.TryPeek(out var frame))
        {
            var cursor = frame.Cursor;

            if (!cursor.TryNext(successors, frame.Node, out var child))
            {
                _ = frames.TryPop(out _);
                state = TStep.Exit(state, frame.Node, frame.Depth);
                continue;
            }

            frames.ReplaceTop(frame with { Cursor = cursor });

            if (!guard.ShouldVisit(child))
            {
                continue;
            }

            var depth = frame.Depth + 1;

            if (!frames.TryPush(new WalkFrame<TVertex, TCursor>(child, depth, TCursor.Open(successors, child))))
            {
                return new BoundedRun<TState>(RunOutcome.FramesExhausted, state);
            }

            state = TStep.Enter(state, child, depth);

            if (stopsEarly && TStep.IsDone(state))
            {
                frames.Clear();
                return new BoundedRun<TState>(RunOutcome.Completed, state);
            }
        }

        return new BoundedRun<TState>(RunOutcome.Completed, state);
    }
}
