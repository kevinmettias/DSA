using DSAExperimentation.Experiments.Families.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The folds that a program wrote for int and linked nodes, against the same six quantities written by hand another way:
// from the list of all paths, over every binary tree with up to six vertices.
public sealed class WrittenOutPathSumsTests
{
    private const int Vertices = 6;
    private static readonly int[] Values = [3, -2, 5, -7, 1, 4, -1];

    [Fact]
    public void WrittenOutFolds_AreWhatTheListOfPathsSays()
    {
        foreach (var root in Enumerable.Range(1, Vertices).SelectMany(count => Shapes(count, 0)).Select(tree => tree!))
        {
            var down = Down(root).ToArray();
            var paths = Paths(root).ToArray();
            var height = down.Max(path => path.Length);

            Assert.Equal(down.Length, WrittenOutPathSums.Size(root));
            Assert.Equal(height, WrittenOutPathSums.Height(root));
            Assert.Equal((height, down.Length), WrittenOutPathSums.HeightAndSize(root));
            Assert.Equal(down.Where(path => path[^1] is { Left: null, Right: null }).Min(path => path.Length), WrittenOutPathSums.NearestLeaf(root));
            Assert.Equal((height, paths.Max(path => path.Length)), WrittenOutPathSums.LongestPath(root));
            Assert.Equal((down.Max(Sum), paths.Max(Sum)), WrittenOutPathSums.GreatestSum(root));
        }
    }

    [Fact]
    public void WrittenOutFolds_OfNoTree_AreNothing()
    {
        Assert.Equal((0, 0, 0), (WrittenOutPathSums.Size(null), WrittenOutPathSums.Height(null), WrittenOutPathSums.NearestLeaf(null)));
        Assert.Equal(((0, 0), (0, 0)), (WrittenOutPathSums.HeightAndSize(null), WrittenOutPathSums.LongestPath(null)));
        Assert.Equal((0, int.MinValue), WrittenOutPathSums.GreatestSum(null));
    }

    private static int Sum(BinaryTreeNode<int>[] path) => path.Sum(node => node.Value);

    private static IEnumerable<BinaryTreeNode<int>[]> Down(BinaryTreeNode<int>? node) =>
        node is null ? [] : Down(node.Left).Concat(Down(node.Right)).Select(path => (BinaryTreeNode<int>[])[node, .. path]).Prepend([node]);

    // Each path once: down from a vertex, or up out of its left side and down into its right.
    private static IEnumerable<BinaryTreeNode<int>[]> Paths(BinaryTreeNode<int>? node) =>
        node is null
            ? []
            : Down(node)
                .Concat(from left in Down(node.Left) from right in Down(node.Right) select (BinaryTreeNode<int>[])[.. left.Reverse(), node, .. right])
                .Concat(Paths(node.Left)).Concat(Paths(node.Right));

    private static IEnumerable<BinaryTreeNode<int>?> Shapes(int count, int first) =>
        count == 0
            ? [null]
            : from left in Enumerable.Range(0, count)
              from below in Shapes(left, first + 1)
              from beside in Shapes(count - 1 - left, first + 1 + left)
              select new BinaryTreeNode<int>(Values[first % Values.Length]) { Left = below, Right = beside };
}
