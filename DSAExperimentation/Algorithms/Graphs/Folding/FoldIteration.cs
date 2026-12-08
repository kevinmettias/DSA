using DSAExperimentation.DataStructures;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Cursors;

namespace DSAExperimentation.Algorithms.Graphs.Folding;

// FoldRecursion's walk with its call stack made explicit (program S, S10): the evaluation dimension the
// memoizing tiers lacked - TreeFold has its iterative strategy, DagFold and CheckedFold were recursive
// only - so a deep DAG or graph folds without overflowing the stack. A frame is what one level of the
// recursion holds: the vertex, its ordered children, the next child to fold, and where its children's
// results begin on the shared FoldStack. Children are taken depth first in TOrder, a finished vertex is
// combined over the results its children pushed, closed in the memo and its result pushed for its
// parent - exactly the recursion's sequence of TryRecall, TryOpen, Combine and Close calls, so for every
// memo policy and every pure algebra it computes what FoldRecursion computes, one Combine per vertex.
//
// No topological sort is needed, which CheckedFold's comment once assumed: reverse breadth-first
// discovery, IterativeFoldEvaluation's order, is wrong for a DAG whose edges skip levels, but the frame
// stack replays the depth-first post-order, which is a topological order of what it reaches. A memo
// policy that refuses a vertex and aborts - CycleCheckedFold on reaching a vertex still on the path -
// ends the walk at once, its partial results dropped, as the recursion unwinds; one that refused without
// aborting would hand the parent the algebra's Empty, as the recursion does.
//
// How a frame keeps its place in a vertex's children is the access dimension (program S, S14): a frame
// holds an IFrameCursor, a type argument. The memoizing tiers' ordered forms pass OrderedFrameCursor, the
// children in TOrder read by index; the cursor forms pass any cursor C1 built - a resumed or carried
// position, for a view whose index read costs O(i), such as a hashed trie's - so the walk reads each
// vertex's children in one pass rather than rank by rank.
internal static class FoldIteration
{
    internal static TResult Visit<TVertex, TSuccessors, TChildren, TCursor, TMemo, TAlgebra, TResult>(
        TVertex root, TSuccessors successors, TMemo memo, TAlgebra algebra, FoldStack<TResult> stack)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TCursor : struct, IFrameCursor<TCursor, TVertex, TSuccessors, TChildren>
        where TMemo : struct, IFoldMemo<TVertex, TResult>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
    {
        if (memo.TryRecall(root, out var recalled))
        {
            return recalled;
        }

        if (!memo.TryOpen(root))
        {
            return algebra.Empty;
        }

        var bottom = stack.Top;
        var walk = new Walk<TVertex, TCursor, TResult>(stack);
        walk.Push(new(root, TCursor.Open(successors, root), bottom));
        var result = algebra.Empty;

        while (walk.Count > 0)
        {
            var step = Advance<TVertex, TSuccessors, TChildren, TCursor, TMemo, TAlgebra, TResult>(successors, memo, algebra, walk);

            if (step == Step.Aborted)
            {
                stack.PopTo(bottom);
                return algebra.Empty;
            }

            if (step == Step.Exhausted)
            {
                result = Finish<TVertex, TCursor, TMemo, TAlgebra, TResult>(memo, algebra, walk);
            }
        }

        return result;
    }

    // Takes the top frame's next child: a finished one's result is recalled, an unopened one becomes the new
    // top frame, and one the memo refuses ends the walk if the refusal aborts, else contributes Empty. When
    // the frame has no child left, says so and changes nothing.
    private static Step Advance<TVertex, TSuccessors, TChildren, TCursor, TMemo, TAlgebra, TResult>(
        TSuccessors successors, TMemo memo, TAlgebra algebra, Walk<TVertex, TCursor, TResult> walk)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TCursor : struct, IFrameCursor<TCursor, TVertex, TSuccessors, TChildren>
        where TMemo : struct, IFoldMemo<TVertex, TResult>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
    {
        var frame = walk.Top;
        var cursor = frame.Cursor;

        if (!cursor.TryNext(successors, frame.Vertex, out var child))
        {
            return Step.Exhausted;
        }

        walk.Top = new(frame.Vertex, cursor, frame.Start);

        if (memo.TryRecall(child, out var childResult))
        {
            walk.Stack.Push(childResult);
        }
        else if (memo.TryOpen(child))
        {
            walk.Push(new(child, TCursor.Open(successors, child), walk.Stack.Top));
        }
        else if (memo.Aborted)
        {
            return Step.Aborted;
        }
        else
        {
            walk.Stack.Push(algebra.Empty);
        }

        return Step.Advanced;
    }

    // Combines the top frame's vertex over the results its children pushed, closes it in the memo, and hands
    // the result to its parent's frame, if it has one.
    private static TResult Finish<TVertex, TCursor, TMemo, TAlgebra, TResult>(
        TMemo memo, TAlgebra algebra, Walk<TVertex, TCursor, TResult> walk)
        where TVertex : notnull
        where TMemo : struct, IFoldMemo<TVertex, TResult>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
    {
        var frame = walk.Top;
        var result = algebra.Combine(frame.Vertex, walk.Stack.Since(frame.Start));
        walk.Stack.PopTo(frame.Start);
        memo.Close(frame.Vertex, result);
        walk.Pop();

        if (walk.Count > 0)
        {
            walk.Stack.Push(result);
        }

        return result;
    }

    // What taking a frame's next child came to.
    private enum Step
    {
        Advanced,
        Exhausted,
        Aborted,
    }

    // One level of the walk: the vertex, the cursor keeping its place in the vertex's children, and where the
    // children's results begin on the fold stack. Advancing replaces the frame with one holding the moved
    // cursor rather than changing it.
    private readonly struct Frame<TVertex, TCursor>(TVertex vertex, TCursor cursor, int start)
    {
        public TVertex Vertex { get; } = vertex;

        public TCursor Cursor { get; } = cursor;

        public int Start { get; } = start;
    }

    // The open frames on one growable array, with the result stack they index into.
    private sealed class Walk<TVertex, TCursor, TResult>(FoldStack<TResult> stack)
    {
        private Frame<TVertex, TCursor>[] _frames = new Frame<TVertex, TCursor>[ArrayGrowth.InitialCapacity];

        public FoldStack<TResult> Stack { get; } = stack;

        public int Count { get; private set; }

        public Frame<TVertex, TCursor> Top
        {
            get => _frames[Count - 1];
            set => _frames[Count - 1] = value;
        }

        public void Push(Frame<TVertex, TCursor> frame)
        {
            if (Count == _frames.Length)
            {
                Array.Resize(ref _frames, _frames.Length * ArrayGrowth.GrowthFactor);
            }

            _frames[Count] = frame;
            Count++;
        }

        // Drops the top frame, clearing it so the array keeps no vertex alive past its walk.
        public void Pop()
        {
            Count--;
            _frames[Count] = default;
        }
    }
}
