using DSAExperimentation.Operations.Monoids.Groups;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Joins.Earlier;
using DSAExperimentation.Relations.Joins.Stretches;
using DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Fixtures;

namespace DSAExperimentation.Tests.Relations.Joins.Stretches;

using Total = TotalInGroup<BinaryTreeNode<int>, int, Addition<int>, NodeValue>;

public sealed class StretchesInTreesTests
{
    private const int Vertices = 6;

    // A stretch of a way down is a path down from some vertex, and the fixtures list those without a table.
    [Fact]
    public void Below_EverySmallTree_CountsThePathsDownWithATotal()
    {
        foreach (var root in SmallBinaryTrees.UpTo(Vertices))
        {
            var totals = PathsDownFromAnywhere(root).Select(path => path.Sum(node => node.Value)).ToArray();

            foreach (var total in Enumerable.Range(-8, 17))
            {
                Assert.Equal(totals.Count(sum => sum == total), Count(root, total, new ListedPositions<int, int, PlusTimes<int>>()));
                Assert.Equal(totals.Count(sum => sum == total), Count(root, total, new SummedPositions<int, int, PlusTimes<int>, HashVertexMap<int, int>>(new())));
            }
        }
    }

    [Fact]
    public void Below_NoTree_FindsNothing() =>
        Assert.Equal(0, Count(null, 0, new ListedPositions<int, int, PlusTimes<int>>()));

    // A line is a tree in which no way parts, and there the walk over the tree and the one along the line are the same.
    [Fact]
    public void Below_ALine_IsTheSumAlongIt()
    {
        int[] values = [1, -1, 2, 0, -2, 1];
        var line = values.Reverse().Aggregate((BinaryTreeNode<int>?)null, (below, value) => new(value) { Right = below });
        var nodes = new List<BinaryTreeNode<int>>();

        for (var node = line; node is not null; node = node.Right)
        {
            nodes.Add(node);
        }

        Assert.All(Enumerable.Range(-3, 7), total => Assert.Equal(
            Sum(total, new ListedPositions<int, int, PlusTimes<int>>()).Along(nodes.ToArray()),
            Count(line, total, new ListedPositions<int, int, PlusTimes<int>>())));
    }

    private static int Count<TEarlier>(BinaryTreeNode<int>? root, int total, TEarlier earlier)
        where TEarlier : IEarlierPositions<int, int> =>
        StretchesInTrees.Below<
            BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>, int, int, PlusTimes<int>, Total, OneEach<int, PlusTimes<int>>, TEarlier>(
            root, Sum(total, earlier));

    private static StretchSum<BinaryTreeNode<int>, int, int, PlusTimes<int>, Total, OneEach<int, PlusTimes<int>>, TEarlier> Sum<TEarlier>(int total, TEarlier earlier)
        where TEarlier : IEarlierPositions<int, int> => new(new(total, default), default, earlier);

    private static IEnumerable<IReadOnlyList<BinaryTreeNode<int>>> PathsDownFromAnywhere(BinaryTreeNode<int>? node) =>
        node is null ? [] : SmallBinaryTrees.WaysDown(node).Concat(PathsDownFromAnywhere(node.Left)).Concat(PathsDownFromAnywhere(node.Right));
}
