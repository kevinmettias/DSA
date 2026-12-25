using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

// The treap's steps on a node of the tests' own that keeps a size. After every insertion and removal the values rise, no
// node stands below one with a larger priority, and each size counts its subtree.
public sealed class PriorityLinksTests
{
    private const int Values = 60;
    private const int Steps = 4_000;

    [Fact]
    public void InsertedAndRemoved_KeepTheOrderTheHeapAndTheSizes()
    {
        var links = new PriorityLinks<Node, int, SizeKept>(Comparer<int>.Default, new Random(20261225));
        var random = new Random(7);
        var held = new SortedSet<int>();
        Node? root = null;

        for (var step = 0; step < Steps; step++)
        {
            var value = random.Next(Values);

            if (random.Next(2) == 0)
            {
                root = links.Removed(root, value, out var removed);
                Assert.Equal(held.Remove(value), removed);
            }
            else
            {
                root = links.Inserted(root, value, out var added);
                Assert.Equal(held.Add(value), added);
            }

            Assert.Equal(held, InOrder(root));
        }
    }

    // Checks the heap and the sizes on the way.
    private static IEnumerable<int> InOrder(Node? node)
    {
        if (node is null)
        {
            return [];
        }

        Assert.True((node.Left?.Priority ?? int.MaxValue) >= node.Priority && (node.Right?.Priority ?? int.MaxValue) >= node.Priority);
        Assert.Equal(1 + SizeKept.CountOf(node.Left) + SizeKept.CountOf(node.Right), node.Size);
        return [.. InOrder(node.Left), node.Value, .. InOrder(node.Right)];
    }

    private sealed class Node(int value) : PriorityNode<Node, int>(value)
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
