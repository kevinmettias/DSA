using DSAExperimentation.Products.Sequences.Arrays;
using DSAExperimentation.Products.Sequences.Circular;
using DSAExperimentation.Products.Sequences.Deques;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Positional;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Positional;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;
using DSAExperimentation.Relations.Graphs.Acyclic.Positional;
using DSAExperimentation.Relations.Graphs.Automata;
using DSAExperimentation.Relations.Graphs.Positional;
using DSAExperimentation.Relations.Orders.OrderedSets;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Experiments.Declarations;

// The instances behind the specialization matrices' refinements and restrictions, each run on the library's own types. A
// refinement that adds two laws has one instance for each, since a single one leaves the other unshown.
/// <summary>The instances that show each declared refinement and restriction to be strict.</summary>
internal static class RefinementSeparations
{
    private const int ChainLength = 15;

    // The stream a treap draws from is fixed, so its shape is the same on every run.
    private const int TreapSeed = 1;

    internal static TierSeparation Cycle { get; } = new(
        "two vertices with an edge each way",
        () => Takes(() => new PositionalGraph(2, [(0, 1, 0), (1, 0, 0)])),
        () => Takes(() => new PositionalDag(new PositionalGraph(2, [(0, 1, 0), (1, 0, 0)]))));

    internal static TierSeparation Diamond { get; } = new(
        "a diamond, whose last vertex has two parents",
        () => Takes(() => Dag(4, (0, 1, 0), (0, 2, 1), (1, 3, 0), (2, 3, 0))),
        () => Takes(() => Tree(4, (0, 1, 0), (0, 2, 1), (1, 3, 0), (2, 3, 0))));

    internal static TierSeparation TwoRoots { get; } = new(
        "two vertices without an edge, both roots",
        () => Takes(() => Dag(2)),
        () => Takes(() => Tree(2)));

    internal static TierSeparation ThreeChildren { get; } = new(
        "a root with three children",
        () => Takes(() => Tree(4, (0, 1, 0), (0, 2, 1), (0, 3, 2))),
        () => Takes(() => new PositionalBinaryTree(Tree(4, (0, 1, 0), (0, 2, 1), (0, 3, 2)))));

    internal static TierSeparation ThirdValue { get; } = new(
        "a third value where two have room",
        () =>
        {
            var sequence = new GrowableIndexedBuffer<int>();
            sequence.Add(1);
            sequence.Add(2);
            sequence.Add(3);
            return sequence.Count == 3;
        },
        () =>
        {
            var buffer = new CircularBuffer<int, BoundedCapacity>(new BoundedCapacity(2));
            return buffer.TryPushBack(1) && buffer.TryPushBack(2) && buffer.TryPushBack(3);
        });

    internal static TierSeparation NewestFirst { get; } = new(
        "the value added last, taken first",
        () =>
        {
            var deque = new Deque<int>();
            deque.PushBack(1);
            deque.PushBack(2);
            return deque.TryPopBack(out var taken) && taken == 2;
        },
        () =>
        {
            var queue = new Products.Sequences.Deques.Queues.Queue<int>();
            queue.Enqueue(1);
            queue.Enqueue(2);
            return queue.TryDequeue(out var taken) && taken == 2;
        });

    internal static TierSeparation OldestFirst { get; } = new(
        "the value added first, taken first",
        () =>
        {
            var deque = new Deque<int>();
            deque.PushBack(1);
            deque.PushBack(2);
            return deque.TryPopFront(out var taken) && taken == 1;
        },
        () =>
        {
            var stack = new Products.Sequences.Deques.Stacks.Stack<int>();
            stack.Push(1);
            stack.Push(2);
            return stack.TryPop(out var taken) && taken == 1;
        });

    internal static TierSeparation ChainOfThree { get; } = new(
        "three vertices in a line, with room left beside the second",
        () => Takes(() => Tree(3, (0, 1, 0), (1, 2, 0))),
        () => default(BinaryHeapIndex).Parent(1) == 0 && default(BinaryHeapIndex).Parent(2) == 1);

    internal static TierSeparation GreaterParent { get; } = new(
        "a parent greater than its child",
        () => Takes(() => Tree(2, (0, 1, 0))),
        () =>
        {
            var heap = new BinaryHeap<int, MinHeapOrder<int>, GrowableIndexedBuffer<int>>(new GrowableIndexedBuffer<int>());
            heap.Push(2);
            heap.Push(1);
            return heap.ElementAt(0) > heap.ElementAt(1);
        });

    internal static TierSeparation AscendingChainAgainstHeightBalance { get; } = AscendingChainAgainst(() =>
    {
        var tree = new AvlTree<int>();
        AddAscending(tree);
        return tree.Height;
    });

    internal static TierSeparation AscendingChainAgainstColours { get; } = AscendingChainAgainst(() =>
    {
        var tree = new LeftLeaningRedBlackTree<int>();
        AddAscending(tree);
        return tree.Height;
    });

    internal static TierSeparation AscendingChainAgainstPriorities { get; } = AscendingChainAgainst(() =>
    {
        var tree = new Treap<int>(new Random(TreapSeed));
        AddAscending(tree);
        return tree.Height;
    });

    internal static TierSeparation PathWithoutAKey { get; } = new(
        "a path that can be walked although no key was stored",
        () =>
        {
            var tree = new LabeledTransitionTree<char>();
            _ = tree.GetOrAddTargetFrom(LabeledTransitionTree<char>.Root, 'a');
            return tree.TryTargetFrom(LabeledTransitionTree<char>.Root, 'a', out _);
        },
        () => new RadixTrie<int>().HasPrefix("a"));

    internal static TierSeparation KeyWithoutItsSuffix { get; } = new(
        "a set of keys that holds ab and not b",
        () =>
        {
            var keys = new RadixTrie<int>();
            keys.Set("ab", 0);
            return keys.HasKey("ab") && !keys.HasKey("b");
        },
        () =>
        {
            var text = new SuffixTree("ab");
            return text.HasSubstring("ab") && !text.HasSubstring("b");
        });

    private static TierSeparation AscendingChainAgainst(Func<int> heightOf) => new(
        "fifteen values added in ascending order, each below the one before",
        () =>
        {
            var tree = new BinarySearchTree<int>();
            AddAscending(tree);
            return tree.Height == ChainLength;
        },
        () => heightOf() == ChainLength);

    private static void AddAscending(IOrderedSet<int> tree)
    {
        for (var value = 0; value < ChainLength; value++)
        {
            tree.Insert(value);
        }
    }

    private static PositionalDag Dag(int vertices, params (int From, int To, int Position)[] edges) =>
        new(new PositionalGraph(vertices, edges));

    private static PositionalRootedTree Tree(int vertices, params (int From, int To, int Position)[] edges) =>
        new(new PositionalForest(Dag(vertices, edges)));

    // The forms refuse with ArgumentException. Anything else is a fault in the instance and is let through.
    private static bool Takes(Func<object> made)
    {
        try
        {
            return made() is not null;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }
}
