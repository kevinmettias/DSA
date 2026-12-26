using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Recursion.Recurrences;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Traversal.BreadthFirst;
using DSAExperimentation.Relations.Graphs.Traversal.BreadthFirst;
using RepoQueue = DSAExperimentation.Products.Sequences.Deques.Queues.Queue<
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.BinaryTreeNode<int>>;

namespace DSAExperimentation.LeetCode.Solutions.CompleteBinaryTreeInserter;

// LeetCode 919. Complete Binary Tree Inserter: a design problem - LeetCode's own
// shape is a stateful object seeded with the root of a complete binary tree,
// exposing an Insert operation that appends a value in the next left-to-right slot
// and returns the value of the node it was attached to, plus a Root accessor - the
// same design-problem shape KthLargestElementInAStreamSolution uses for LC 703.
//
// ICompleteBinaryTreeInserter is bespoke to this problem alone - no other LeetCode
// entry shares an "attach into the next open slot, return the parent" contract - so
// it stays here rather than in the library.
[LeetCodeQuestion("complete-binary-tree-inserter", LeetCodeAnswerOrder.AsWritten, Calls = typeof(CompleteBinaryTreeInserterCalls))]
internal static class CompleteBinaryTreeInserterSolution
{
    // The textbook baseline this composition has to justify itself against: keep no
    // incremental state at all and re-walk the whole tree from the root on every
    // single Insert (a hand-rolled BCL Queue BFS, O(current size) per call).
    // Deliberately written without this repo's primitives.
    [RewritesInput]
    public static ICompleteBinaryTreeInserter CreateByBfsRescan(BinaryTreeNode<int> root) =>
        new BfsRescanInserter(root);

    // The composed answer: seed a candidate queue of "nodes with room for one more
    // child" once, by walking the existing tree level order via this repo's own
    // LevelGroupedBreadthFirstTraversal (PopulatingNextRightPointersInEachNode's own
    // precedent for that walk) and filtering to nodes missing a Left or Right child.
    // Every Insert is then served off that queue in amortized O(1) with no re-walk,
    // held in this repo's own Queue<T> (aliased per ARCHITECTURE.md §10.3, since a
    // bare "Queue" reference resolves to the enclosing namespace segment before any
    // using directive).
    [RewritesInput]
    public static ICompleteBinaryTreeInserter CreateByIncompleteQueue(BinaryTreeNode<int> root) =>
        new IncompleteQueueInserter(root);

    // The answer that keeps one number. In a complete tree a node's place in reading order says the way to it, by the
    // arithmetic of a heap in an array, so the next free place follows from how many nodes there are. That number is the
    // sum over the ways down with every weight 1. Where the part below a node is perfect it follows from the height, and
    // elsewhere it is worked out from the parts below, so only one way down is looked at. It takes O(log² n) to begin
    // and O(log n) for each Insert, and it keeps no nodes.
    [RewritesInput]
    public static ICompleteBinaryTreeInserter CreateByCount(BinaryTreeNode<int> root) =>
        new CountInserter(root);

    private sealed class BfsRescanInserter(BinaryTreeNode<int> root) : ICompleteBinaryTreeInserter
    {
        public BinaryTreeNode<int> Root { get; } = root;

        public int Insert(int value)
        {
            var node = new BinaryTreeNode<int>(value);
            var parent = FindFirstOpenParent();

            if (parent is null)
            {
                return Root.Value;
            }

            if (parent.Left is null)
            {
                parent.Left = node;
                return parent.Value;
            }

            parent.Right = node;
            return parent.Value;
        }

        // A level-order walk for the first node with a free child slot - Left is
        // preferred over Right - or null once the walk falls off the leaves. The
        // walk only reads the tree, so finding the parent and attaching to it can
        // be separate steps.
        private BinaryTreeNode<int>? FindFirstOpenParent()
        {
            var queue = new Queue<BinaryTreeNode<int>>();
            queue.Enqueue(Root);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                if (current.Left is null || current.Right is null)
                {
                    return current;
                }

                queue.Enqueue(current.Left);
                queue.Enqueue(current.Right);
            }

            return null;
        }
    }

    private sealed class IncompleteQueueInserter : ICompleteBinaryTreeInserter
    {
        private readonly RepoQueue _incomplete = new();

        public BinaryTreeNode<int> Root { get; }

        public IncompleteQueueInserter(BinaryTreeNode<int> root)
        {
            Root = root;

            var levels = new List<List<BinaryTreeNode<int>>>();
            LevelGroupedBreadthFirstTraversal.Walk<
                BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>,
                LevelHooks>(root, new LevelHooks(levels));

            foreach (var level in levels)
            {
                foreach (var node in level)
                {
                    if (node.Left is null || node.Right is null)
                    {
                        _incomplete.Enqueue(node);
                    }
                }
            }
        }

        // The new node has two open slots of its own, so it joins the back of the
        // candidate queue; the parent leaves the front once both of its slots are
        // filled.
        public int Insert(int value)
        {
            var node = new BinaryTreeNode<int>(value);
            _incomplete.TryPeek(out var parent);

            if (parent.Left is null)
            {
                parent.Left = node;
            }
            else
            {
                parent.Right = node;
                _incomplete.TryDequeue(out _);
            }

            _incomplete.Enqueue(node);
            return parent.Value;
        }
    }

    private sealed class CountInserter(BinaryTreeNode<int> root) : ICompleteBinaryTreeInserter
    {
        private static readonly BinaryHeapIndex Places = default;

        private int _count = CountOf(root);

        public BinaryTreeNode<int> Root { get; } = root;

        public int Insert(int value)
        {
            var node = new BinaryTreeNode<int>(value);
            var place = _count++;
            var parent = NodeAt(Places.Parent(place));

            if (IsFirstChild(place))
            {
                parent.Left = node;
            }
            else
            {
                parent.Right = node;
            }

            return parent.Value;
        }

        private static int CountOf(BinaryTreeNode<int> root)
        {
            var oneEach = new EqualWeight<BinaryTreeNode<int>, int>(1);
            var fromBelow = new TwoSlotFoldRecurrence<
                BinaryTreeSlotsSource<int>, BinaryTreeNode<int>, BinaryTreeSlots<int>,
                DownwardPathSumAlgebra<BinaryTreeNode<int>, PlusTimes<int>, int, EqualWeight<BinaryTreeNode<int>, int>>, int>(
                default, new(oneEach));
            var counting = new ShortcutRecurrence<
                BinaryTreeNode<int>, int,
                PerfectPathSums<BinaryTreeSlotsSource<int>, BinaryTreeNode<int>, BinaryTreeSlots<int>, PlusTimes<int>, int>>(
                new(default, oneEach), fromBelow);

            return counting.Replay(root, counting);
        }

        private static bool IsFirstChild(int place) => place == Places.FirstChild(Places.Parent(place));

        private BinaryTreeNode<int> NodeAt(int place)
        {
            if (place == 0)
            {
                return Root;
            }

            var parent = NodeAt(Places.Parent(place));

            return IsFirstChild(place) ? parent.Left! : parent.Right!;
        }
    }

    // A witness for this problem alone: buffers each depth's nodes so the seeding
    // pass can scan them in level order for open child slots.
    private readonly struct LevelHooks(List<List<BinaryTreeNode<int>>> levels) : ILevelGroupedHooks<BinaryTreeNode<int>>
    {
        public void OnLevel(IReadOnlyList<BinaryTreeNode<int>> level, int depth) => levels.Add(level.ToList());
    }
}
