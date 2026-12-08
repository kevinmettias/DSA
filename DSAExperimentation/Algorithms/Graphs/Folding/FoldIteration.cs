using DSAExperimentation.DataStructures;
using DSAExperimentation.DataStructures.Graphs;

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
internal static class FoldIteration
{
    internal static TResult Visit<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, TMemo, TAlgebra, TResult>(
        TVertex root, TSuccessors successors, TMemo memo, TAlgebra algebra, FoldStack<TResult> stack)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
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
        var walk = new Walk<TVertex, TOrderedChildren, TResult>(stack);
        walk.Push(new(root, TOrder.Apply(successors.Successors(root)), bottom, 0));
        var result = algebra.Empty;

        while (walk.Count > 0)
        {
            if (walk.Top.Next < walk.Top.Children.Count)
            {
                if (!TryAdvance<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, TMemo, TAlgebra, TResult>(successors, memo, algebra, walk))
                {
                    stack.PopTo(bottom);
                    return algebra.Empty;
                }
            }
            else
            {
                result = Finish<TVertex, TOrderedChildren, TMemo, TAlgebra, TResult>(memo, algebra, walk);
            }
        }

        return result;
    }

    // Takes the top frame's next child: a finished one's result is recalled, an unopened one becomes the new
    // top frame, and one the memo refuses ends the walk if the refusal aborts, else contributes Empty. False
    // means the walk aborted.
    private static bool TryAdvance<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, TMemo, TAlgebra, TResult>(
        TSuccessors successors, TMemo memo, TAlgebra algebra, Walk<TVertex, TOrderedChildren, TResult> walk)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TMemo : struct, IFoldMemo<TVertex, TResult>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
    {
        var frame = walk.Top;
        var child = frame.Children.Get(frame.Next);
        walk.Top = frame.Advanced();

        if (memo.TryRecall(child, out var childResult))
        {
            walk.Stack.Push(childResult);
        }
        else if (memo.TryOpen(child))
        {
            walk.Push(new(child, TOrder.Apply(successors.Successors(child)), walk.Stack.Top, 0));
        }
        else if (memo.Aborted)
        {
            return false;
        }
        else
        {
            walk.Stack.Push(algebra.Empty);
        }

        return true;
    }

    // Combines the top frame's vertex over the results its children pushed, closes it in the memo, and hands
    // the result to its parent's frame, if it has one.
    private static TResult Finish<TVertex, TOrderedChildren, TMemo, TAlgebra, TResult>(
        TMemo memo, TAlgebra algebra, Walk<TVertex, TOrderedChildren, TResult> walk)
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

    // One level of the walk: the vertex, its children in TOrder, where their results begin on the fold
    // stack, and the next child to fold. Advancing replaces the frame rather than changing it.
    private readonly struct Frame<TVertex, TOrderedChildren>(TVertex vertex, TOrderedChildren children, int start, int next)
    {
        public TVertex Vertex { get; } = vertex;

        public TOrderedChildren Children { get; } = children;

        public int Start { get; } = start;

        public int Next { get; } = next;

        public Frame<TVertex, TOrderedChildren> Advanced() => new(Vertex, Children, Start, Next + 1);
    }

    // The open frames on one growable array, with the result stack they index into.
    private sealed class Walk<TVertex, TOrderedChildren, TResult>(FoldStack<TResult> stack)
    {
        private Frame<TVertex, TOrderedChildren>[] _frames = new Frame<TVertex, TOrderedChildren>[ArrayGrowth.InitialCapacity];

        public FoldStack<TResult> Stack { get; } = stack;

        public int Count { get; private set; }

        public Frame<TVertex, TOrderedChildren> Top
        {
            get => _frames[Count - 1];
            set => _frames[Count - 1] = value;
        }

        public void Push(Frame<TVertex, TOrderedChildren> frame)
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
