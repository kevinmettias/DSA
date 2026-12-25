using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

// The red-black steps on a node of the tests' own that keeps a size, so that a step which forgets to refresh a node it
// moved is seen. After every insertion and removal the whole tree is walked: the values rise, no right link and no two
// links in a row are red, every way down has as many black links, and each size counts its subtree.
public sealed class LeftLeaningLinksTests
{
    private const int Values = 60;
    private const int Steps = 4_000;

    private static readonly LeftLeaningLinks<Node, int, SizeKept> Links = new(Comparer<int>.Default);

    [Fact]
    public void InsertedAndRemoved_KeepEveryInvariantOfTheTree()
    {
        var random = new Random(20261225);
        var held = new SortedSet<int>();
        Node? root = null;

        for (var step = 0; step < Steps; step++)
        {
            var value = random.Next(Values);

            if (held.Contains(value) && random.Next(3) > 0)
            {
                root = Links.Removed(root!, value);
                held.Remove(value);
            }
            else
            {
                root = Links.Inserted(root, value, out var added);
                Assert.Equal(held.Add(value), added);
            }

            Assert.False(root is { IsRed: true });
            Assert.Equal(held, InOrder(root));
            _ = BlackHeightOf(root);
        }
    }

    // Every order of removal from every small tree: the borrowing steps meet each shape they have a case for.
    [Fact]
    public void Removed_InEveryOrder_EmptiesTheTree()
    {
        int[] values = [1, 2, 3, 4, 5, 6, 7];

        foreach (var order in OrdersOf(values))
        {
            var root = values.Aggregate((Node?)null, (tree, value) => Links.Inserted(tree, value, out _));
            var held = new SortedSet<int>(values);

            foreach (var value in order)
            {
                root = Links.Removed(root!, value);
                held.Remove(value);
                Assert.Equal(held, InOrder(root));
                _ = BlackHeightOf(root);
            }

            Assert.Null(root);
        }
    }

    private static IEnumerable<int> InOrder(Node? node) => node is null ? [] : [.. InOrder(node.Left), node.Value, .. InOrder(node.Right)];

    // The black links on every way down, which must agree, with the other invariants checked on the way.
    private static int BlackHeightOf(Node? node)
    {
        if (node is null)
        {
            return 0;
        }

        Assert.False(node.Right is { IsRed: true });
        Assert.False(node.IsRed && node.Left is { IsRed: true });
        Assert.Equal(1 + SizeKept.CountOf(node.Left) + SizeKept.CountOf(node.Right), node.Size);
        var below = BlackHeightOf(node.Left);
        Assert.Equal(below, BlackHeightOf(node.Right));

        return below + (node.IsRed ? 0 : 1);
    }

    private static IEnumerable<int[]> OrdersOf(int[] values) => values.Length == 0
        ? [[]]
        : values.SelectMany(first => OrdersOf([.. values.Where(value => value != first)]), (first, rest) => (int[])[first, .. rest]);

    private sealed class Node(int value) : ColoredNode<Node, int>(value)
    {
        public int Size { get; set; } = 1;
    }

    private readonly struct SizeKept : ISearchNodeKind<Node, int>
    {
        public static Node Leaf(int value) => new(value);

        public static void Refresh(Node node) => node.Size = 1 + CountOf(node.Left) + CountOf(node.Right);

        public static int CountOf(Node? node) => node?.Size ?? 0;
    }
}
