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
        var frames = new Frames<TVertex, TOrderedChildren>();
        frames.Push(new(root, TOrder.Apply(successors.Successors(root)), bottom));

        while (true)
        {
            ref var frame = ref frames.Top;

            if (frame.Next < frame.Children.Count)
            {
                var child = frame.Children.Get(frame.Next);
                frame.Next++;

                if (memo.TryRecall(child, out var childResult))
                {
                    stack.Push(childResult);
                }
                else if (memo.TryOpen(child))
                {
                    // The push may move the frames, so the reference above is not used again this turn.
                    frames.Push(new(child, TOrder.Apply(successors.Successors(child)), stack.Top));
                }
                else if (memo.Aborted)
                {
                    stack.PopTo(bottom);
                    return algebra.Empty;
                }
                else
                {
                    stack.Push(algebra.Empty);
                }

                continue;
            }

            var vertex = frame.Vertex;
            var result = algebra.Combine(vertex, stack.Since(frame.Start));
            stack.PopTo(frame.Start);
            memo.Close(vertex, result);
            frames.Pop();

            if (frames.Count == 0)
            {
                return result;
            }

            stack.Push(result);
        }
    }

    // One level of the walk: the vertex, its children in TOrder, the next to fold, and where their results
    // begin on the fold stack.
    private struct Frame<TVertex, TOrderedChildren>(TVertex vertex, TOrderedChildren children, int start)
    {
        public readonly TVertex Vertex = vertex;
        public readonly TOrderedChildren Children = children;
        public readonly int Start = start;
        public int Next;
    }

    // The open frames, on one growable array read by reference, so advancing a frame's child cursor
    // writes it in place.
    private sealed class Frames<TVertex, TOrderedChildren>
    {
        private Frame<TVertex, TOrderedChildren>[] _items = new Frame<TVertex, TOrderedChildren>[ArrayGrowth.InitialCapacity];

        public int Count { get; private set; }

        public ref Frame<TVertex, TOrderedChildren> Top => ref _items[Count - 1];

        public void Push(Frame<TVertex, TOrderedChildren> frame)
        {
            if (Count == _items.Length)
            {
                Array.Resize(ref _items, _items.Length * ArrayGrowth.GrowthFactor);
            }

            _items[Count] = frame;
            Count++;
        }

        // Drops the top frame, clearing it so the array keeps no vertex alive past its walk.
        public void Pop()
        {
            Count--;
            _items[Count] = default;
        }
    }
}
