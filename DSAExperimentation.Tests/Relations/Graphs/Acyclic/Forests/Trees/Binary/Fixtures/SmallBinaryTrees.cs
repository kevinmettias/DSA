using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Fixtures;

// Every binary tree up to a size, by its shape: 1, 2, 5, 14, 42, 132 of them with 1 to 6 vertices. The values run through a
// short cycle with both signs, so that a sum along a path can be better cut short.
internal static class SmallBinaryTrees
{
    private static readonly int[] Values = [3, -2, 5, -7, 1, 4, -1];

    public static IEnumerable<BinaryTreeNode<int>> UpTo(int vertices) =>
        Enumerable.Range(1, vertices).SelectMany(count => Shapes(count, 0)).Select(tree => tree!);

    // The sum over all paths of the tree, found with no fold: every pair of vertices, and the vertices between them.
    public static IEnumerable<IReadOnlyList<BinaryTreeNode<int>>> PathsOf(BinaryTreeNode<int> root)
    {
        var above = new Dictionary<BinaryTreeNode<int>, BinaryTreeNode<int>[]>();
        Enter(root, []);
        var vertices = above.Keys.ToArray();

        for (var first = 0; first < vertices.Length; first++)
        {
            for (var second = first; second < vertices.Length; second++)
            {
                var (one, other) = (above[vertices[first]], above[vertices[second]]);
                var common = one.Zip(other).TakeWhile(pair => ReferenceEquals(pair.First, pair.Second)).Count();
                yield return [.. one.Skip(common).Reverse(), one[common - 1], .. other.Skip(common)];
            }
        }

        void Enter(BinaryTreeNode<int>? node, BinaryTreeNode<int>[] way)
        {
            if (node is not null)
            {
                above[node] = [.. way, node];
                Enter(node.Left, above[node]);
                Enter(node.Right, above[node]);
            }
        }
    }

    // The ways down from the root, one for each vertex.
    public static IEnumerable<IReadOnlyList<BinaryTreeNode<int>>> WaysDown(BinaryTreeNode<int> root) =>
        PathsOf(root).Where(path => ReferenceEquals(path[0], root) && IsDownward(path));

    public static bool IsLeaf(BinaryTreeNode<int> node) => node.Left is null && node.Right is null;

    private static bool IsDownward(IReadOnlyList<BinaryTreeNode<int>> path) =>
        path.Zip(path.Skip(1)).All(step => ReferenceEquals(step.First.Left, step.Second) || ReferenceEquals(step.First.Right, step.Second));

    private static IEnumerable<BinaryTreeNode<int>?> Shapes(int count, int first)
    {
        if (count == 0)
        {
            return [null];
        }

        return from left in Enumerable.Range(0, count)
               from below in Shapes(left, first + 1)
               from beside in Shapes(count - 1 - left, first + 1 + left)
               select new BinaryTreeNode<int>(Values[first % Values.Length]) { Left = below, Right = beside };
    }
}
