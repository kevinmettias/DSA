using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.LeetCode.Solutions.DiameterOfBinaryTree;

// LeetCode 543. Diameter of Binary Tree: the longest path between any two nodes,
// measured in edges.
//
// The naive baseline recomputes the height of both subtrees from scratch at every
// node - O(n) work times n nodes, O(n^2) overall. The composed strategy is exactly
// this repo's own TreeMetrics.Diameter: DiameterAlgebra tracks, per node, the two
// tallest child heights (the best path THROUGH that node) alongside the best
// diameter seen in any subtree so far, via one bottom-up TreeFold pass - O(n).
//
// TreeMetrics.Diameter hands height and diameter up together. The diameter is only ever
// compared, never looked into, so it need not travel: the heights alone are folded and the
// greatest sum of two of them is kept beside the walk. That is the `ref best` of the usual
// answer, and 110 is the same with the two heights subtracted.
//
// The last two take the sum over all paths of the tree, where adding two paths keeps the
// longer and each vertex on a path counts one. It is 124's sum with every value one, and
// a path has one edge less than it has vertices.
[LeetCodeQuestion("diameter-of-binary-tree", LeetCodeAnswerOrder.AsWritten)]
internal static class DiameterOfBinaryTreeSolution
{
    // The textbook answer: plain recursion over BinaryTreeNode<int>, recomputing
    // height from scratch for every node visited. Deliberately written without
    // this repo's fold machinery - it is the arm the composed solution below has
    // to justify itself against.
    [StrategyRoles(StrategyRole.Reference)]
    public static int DiameterByRecomputedHeightPerNode(BinaryTreeNode<int> root)
        => DiameterVia(root).Diameter;

    // This repo's own bottom-up fold: DiameterAlgebra computes height and the best
    // diameter-through-this-node together in a single TreeFold pass.
    public static int DiameterByTreeMetricsFold(BinaryTreeNode<int> root)
        => TreeMetrics.Diameter<
            BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>>(root);

    // The heights go up, and the longest path stays beside them.
    public static int DiameterByHeightsKeptAside(BinaryTreeNode<int> root)
        => AssistedFold.KeptAside<
            BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>,
            int, int, HeightAlgebra<BinaryTreeNode<int>>, HeightsTogether, Maximum<int>>(root, default, default).Total;

    // The general sum over the paths anywhere in a tree.
    public static int DiameterByPathSum(BinaryTreeNode<int> root)
        => TreeFold.Fold<
            BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>,
            PathSumAlgebra<BinaryTreeNode<int>, MaxPlus<int>, int, EqualWeight<BinaryTreeNode<int>, int>>, PathSums<int>>(root, new(new(1))).Anywhere - 1;

    // The same sum, written out by a program for a vertex with two places.
    [StrategyRoles(StrategyRole.Specialized)]
    public static int DiameterByWrittenOutPathSum(BinaryTreeNode<int> root)
        => BinaryPathSum.Anywhere<
            BinaryTreeSlotsSource<int>, BinaryTreeNode<int>, BinaryTreeSlots<int>, MaxPlus<int>, int, EqualWeight<BinaryTreeNode<int>, int>>(
            default, root, new(1)).Anywhere - 1;

    // The edges of the longest path that turns at the vertex: down to the deepest leaf on either side.
    private readonly struct HeightsTogether : IVertexShare<BinaryTreeNode<int>, int, int>
    {
        public int Of(BinaryTreeNode<int> vertex, int help, ReadOnlySpan<int> childHelps)
        {
            var edges = 0;

            foreach (var height in childHelps)
            {
                edges += height;
            }

            return edges;
        }
    }

    private static (int Height, int Diameter) DiameterVia(BinaryTreeNode<int>? node)
    {
        if (node is null)
        {
            return (0, 0);
        }

        var childHeights = (Left: Height(node.Left), Right: Height(node.Right));
        var childDiameters = ChildDiameters(node);

        return CombineNodeMeasurements(childHeights, childDiameters);
    }

    // The two child diameters, each recomputed from scratch at every node visited -
    // that repeat is exactly what makes this arm O(n^2) overall.
    private static (int Left, int Right) ChildDiameters(BinaryTreeNode<int> node)
    {
        var (_, leftDiameter) = DiameterVia(node.Left);
        var (_, rightDiameter) = DiameterVia(node.Right);

        return (leftDiameter, rightDiameter);
    }

    // One node's measurement from its children's: the taller child carries the height,
    // and the widest of the path through this node and the two child diameters is the
    // best diameter seen at or below it.
    private static (int Height, int Diameter) CombineNodeMeasurements(
        (int Left, int Right) childHeights, (int Left, int Right) childDiameters)
    {
        var diameterThroughNode = childHeights.Left + childHeights.Right;
        var bestChildDiameter = Math.Max(childDiameters.Left, childDiameters.Right);
        var diameter = Math.Max(diameterThroughNode, bestChildDiameter);

        return (1 + Math.Max(childHeights.Left, childHeights.Right), diameter);
    }

    private static int Height(BinaryTreeNode<int>? node)
        => node is null ? 0 : NodeHeight(node);

    // The node's own level on top of its taller subtree.
    private static int NodeHeight(BinaryTreeNode<int> node)
        => 1 + Math.Max(Height(node.Left), Height(node.Right));
}
