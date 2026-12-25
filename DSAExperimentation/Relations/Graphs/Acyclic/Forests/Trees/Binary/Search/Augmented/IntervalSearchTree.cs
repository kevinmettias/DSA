namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

// The review's search-tree family (the architecture review of 2026-12-04) lists the interval search
// tree beside the order-statistic one: the same search tree, augmented with each subtree's largest
// end, answering "which stored interval overlaps this one" without scanning them. It is the treap's
// random-priority balance and the shared rotations plus a second augmentation, showing the two
// cross-family techniques composed.
//
// Intervals are closed - [start, end] - so two overlap when each begins no later than the other ends.
// The tree orders by start; a subtree's MaxEnd is the largest end below it, so a left subtree with
// MaxEnd below the query's start holds no overlap and is skipped whole. Duplicate starts are allowed
// and kept on the right.
//
// Insertion only: a deletion would have to repair the augmentation and the priorities, and no consumer
// has needed it, so the type states the one direction it supports. ComposedIntervalOverlaps is this tree from parts.
/// <summary>A set of closed intervals with values, answering whether any overlaps a query range.</summary>
/// <typeparam name="TValue">The value stored with each interval.</typeparam>
public sealed class IntervalSearchTree<TValue>
{
    private const string ReversedIntervalMessage = "An interval's end must not precede its start.";
    private const string ReversedQueryMessage = "A query's end must not precede its start.";

    private readonly Random _random;
    private IntervalNode? _root;
    private int _count;

    /// <summary>Creates an empty tree, drawing node priorities from a stream.</summary>
    /// <param name="random">The stream node priorities are drawn from.</param>
    public IntervalSearchTree(Random random) => _random = random;

    /// <summary>The number of intervals stored.</summary>
    public int Count => _count;

    /// <summary>Stores a value under a closed interval.</summary>
    /// <param name="start">The interval's first endpoint.</param>
    /// <param name="end">The interval's last endpoint, not before <paramref name="start"/>.</param>
    /// <param name="value">The value stored with the interval.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="end"/> is before <paramref name="start"/>.</exception>
    public void Insert(int start, int end, TValue value)
    {
        if (end < start)
        {
            throw new ArgumentOutOfRangeException(nameof(end), end, ReversedIntervalMessage);
        }

        _root = Insert(_root, new IntervalNode(start, end, value, _random.Next()));
        _count++;
    }

    /// <summary>Tells whether a closed interval overlaps any stored interval, handing one value back.</summary>
    /// <param name="start">The query interval's first endpoint.</param>
    /// <param name="end">The query interval's last endpoint, not before <paramref name="start"/>.</param>
    /// <param name="value">One overlapping interval's value when this returns true; otherwise <c>default</c>.</param>
    /// <returns>true when a stored interval overlaps the query; false otherwise.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="end"/> is before <paramref name="start"/>.</exception>
    public bool TryFindOverlap(int start, int end, out TValue value)
    {
        if (end < start)
        {
            throw new ArgumentOutOfRangeException(nameof(end), end, ReversedQueryMessage);
        }

        return TryFindOverlap(_root, start, end, out value);
    }

    // A left subtree whose largest end is below the query's start holds no overlap and is skipped
    // whole; a node starting after the query's end has no overlap in its right subtree either.
    private static bool TryFindOverlap(IntervalNode? node, int start, int end, out TValue value)
    {
        if (node is null)
        {
            value = default!;
            return false;
        }

        if (node.Left is not null && node.Left.MaxEnd >= start)
        {
            if (TryFindOverlap(node.Left, start, end, out value))
            {
                return true;
            }
        }

        if (node.Start <= end && start <= node.End)
        {
            value = node.Value;
            return true;
        }

        if (node.Start <= end)
        {
            return TryFindOverlap(node.Right, start, end, out value);
        }

        value = default!;
        return false;
    }

    // The tree written out, each interval with its value and the largest end below it, for the test that compares
    // it with the composed one.
    internal string Shape() => ShapeOf(_root);

    private static string ShapeOf(IntervalNode? node) => node is null
        ? "."
        : $"({ShapeOf(node.Left)} {node.Start}-{node.End}#{node.Value}^{node.MaxEnd} {ShapeOf(node.Right)})";

    private static int MaxEndOf(IntervalNode? node) => node?.MaxEnd ?? int.MinValue;

    private static void Refresh(IntervalNode node) =>
        node.MaxEnd = Math.Max(node.End, Math.Max(MaxEndOf(node.Left), MaxEndOf(node.Right)));

    private IntervalNode Insert(IntervalNode? node, IntervalNode added)
    {
        if (node is null)
        {
            return added;
        }

        if (added.Start < node.Start)
        {
            node.Left = Insert(node.Left, added);
        }
        else
        {
            node.Right = Insert(node.Right, added);
        }

        Refresh(node);

        if (node.Left is not null && node.Left.Priority < node.Priority)
        {
            var pivot = BinaryTreeRotations.RotateRight(node);
            Refresh(node);
            Refresh(pivot);
            return pivot;
        }

        if (node.Right is not null && node.Right.Priority < node.Priority)
        {
            var pivot = BinaryTreeRotations.RotateLeft(node);
            Refresh(node);
            Refresh(pivot);
            return pivot;
        }

        return node;
    }

    private sealed class IntervalNode(int start, int end, TValue value, int priority) : IBinaryChildLinks<IntervalNode>
    {
        public int Start { get; } = start;

        public int End { get; } = end;

        public TValue Value { get; } = value;

        public int Priority { get; } = priority;

        public int MaxEnd { get; set; } = end;

        public IntervalNode? Left { get; set; }

        public IntervalNode? Right { get; set; }
    }
}
