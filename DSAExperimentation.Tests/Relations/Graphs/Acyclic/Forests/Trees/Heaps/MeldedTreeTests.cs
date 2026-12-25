using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Heaps;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Heaps;

// What every heap over MeldedTree has from it, whatever its merge is. A sorted chain is a heap-ordered tree in which each
// node has one child, and merging two of them is one step of a merge sort, which no heap of the library does.
public sealed class MeldedTreeTests
{
    [Fact]
    public void ATree_OverAnyMerge_IsAPriorityQueue()
    {
        var tree = Of(5, 1, 4, 1, 3);

        Assert.Equal(5, tree.Count);
        Assert.True(tree.TryPeek(out var least));
        Assert.Equal(1, least);
        Assert.Equal([1, 1, 3, 4, 5], Drained(ref tree));
        Assert.Equal(0, tree.Count);
        Assert.False(tree.TryPeek(out _));
        Assert.False(tree.TryPop(out _));
    }

    [Fact]
    public void TakeFrom_MovesEverythingAndLeavesTheOtherReadyForUse()
    {
        var (tree, other) = (Of(4, 2), Of(3, 1, 5));

        tree.TakeFrom(ref other);

        Assert.Equal(5, tree.Count);
        Assert.Equal(0, other.Count);
        Assert.Null(other.Root);
        other.Push(9);
        Assert.Equal([9], Drained(ref other));
        Assert.Equal([1, 2, 3, 4, 5], Drained(ref tree));
    }

    // The merge comes before anything is changed, so one that throws has changed nothing.
    [Fact]
    public void AMergeThatThrows_LeavesTheTreesAsTheyWere()
    {
        var (tree, other) = (Of(2, 1), Of(SortedChains.Refused));
        var root = tree.Root;

        Assert.Throws<InvalidOperationException>(() => tree.Push(SortedChains.Refused));
        Assert.Throws<InvalidOperationException>(() => tree.TakeFrom(ref other));

        Assert.Same(root, tree.Root);
        Assert.Equal((2, 1), (tree.Count, other.Count));
        Assert.Equal([1, 2], Drained(ref tree));
    }

    private static MeldedTree<int, Link, SortedChains> Of(params int[] items)
    {
        var tree = new MeldedTree<int, Link, SortedChains>(default);

        foreach (var item in items)
        {
            tree.Push(item);
        }

        return tree;
    }

    private static List<int> Drained(ref MeldedTree<int, Link, SortedChains> tree)
    {
        List<int> drained = [];

        while (tree.TryPop(out var item))
        {
            drained.Add(item);
        }

        return drained;
    }

    private sealed class Link(int value)
    {
        public int Value { get; } = value;

        public Link? Next { get; set; }
    }

    private readonly struct SortedChains : ITreeMeld<Link, int>
    {
        internal const int Refused = -1;

        public static Link NodeOf(int value) => new(value);

        public static int ValueOf(Link node) => node.Value;

        public Link? Merge(Link? first, Link? second)
        {
            if (first is null || second is null)
            {
                return first ?? second;
            }

            if (first.Value == Refused || second.Value == Refused)
            {
                throw new InvalidOperationException("This element refuses to be compared.");
            }

            if (second.Value < first.Value)
            {
                (first, second) = (second, first);
            }

            first.Next = Merge(first.Next, second);
            return first;
        }

        public Link? WithoutRoot(Link root) => root.Next;
    }
}
