using DSAExperimentation.Learning.Model;
using DSAExperimentation.LeetCode.Solutions.BalancedBinaryTree;
using DSAExperimentation.LeetCode.Solutions.BinaryTreeMaximumPathSum;
using DSAExperimentation.LeetCode.Solutions.DiameterOfBinaryTree;
using DSAExperimentation.LeetCode.Solutions.MaximumDepthOfBinaryTree;
using DSAExperimentation.LeetCode.Solutions.MinimumDepthOfBinaryTree;

namespace DSAExperimentation.Learning.Complexity;

// The folds slice's strategies under their problems' constraints (O11). A tree fold combines each node
// once after its children, the library's TreeFold contract, so a fold is linear in the nodes; its
// auxiliary space is the recursion's depth, plus FoldStack's child results for the nodes still open,
// at most two per open node in a binary tree. A strategy that recomputes a subtree's height at every
// node pays for each node once per ancestor, which is where the slice's quadratic arms come from.
internal static class FoldComplexity
{
    private const string BinaryTree = "the input is a binary tree of n nodes and height h, h at most n";

    private const string ConstantCombine = "combining a node with its children's results takes O(1)";

    private const string RecursionDepth = "the call stack is the auxiliary space, one frame per level of the path being folded";

    private static readonly ComplexityVariable Nodes = new("n", "the number of nodes");

    private static readonly ComplexityVariable Height = new("h", "the tree's height in nodes");

    internal static IReadOnlyList<ComplexityRecord> All { get; } =
    [
        new(
            typeof(MaximumDepthOfBinaryTreeSolution),
            nameof(MaximumDepthOfBinaryTreeSolution.MaxDepthByRecursion),
            "O(n)",
            ComplexityBound.WorstCase,
            "O(h)",
            [Nodes, Height],
            [BinaryTree, ConstantCombine, RecursionDepth],
            [new("one recursive visit per node", "O(n)")]),
        new(
            typeof(MaximumDepthOfBinaryTreeSolution),
            nameof(MaximumDepthOfBinaryTreeSolution.MaxDepthByTreeMetrics),
            "O(n)",
            ComplexityBound.WorstCase,
            "O(h)",
            [Nodes, Height],
            [BinaryTree, ConstantCombine, RecursionDepth],
            [
                new("TreeMetrics.Height through TreeFold's recursion, one Combine per node", "O(n)"),
                new("FoldStack, the open nodes' child results", "O(h)"),
            ]),
        new(
            typeof(MaximumDepthOfBinaryTreeSolution),
            nameof(MaximumDepthOfBinaryTreeSolution.MaxDepthByPathSum),
            "O(n)",
            ComplexityBound.WorstCase,
            "O(h)",
            [Nodes, Height],
            [BinaryTree, ConstantCombine, RecursionDepth],
            [
                new("TreeFold over the sum of paths, one Combine per node", "O(n)"),
                new("FoldStack, the open nodes' child results", "O(h)"),
            ]),
        new(
            typeof(MaximumDepthOfBinaryTreeSolution),
            nameof(MaximumDepthOfBinaryTreeSolution.MaxDepthByWrittenOutPathSum),
            "O(n)",
            ComplexityBound.WorstCase,
            "O(h)",
            [Nodes, Height],
            [BinaryTree, ConstantCombine, RecursionDepth],
            [new("the sum of paths written out for two places, one visit per node", "O(n)")]),
        new(
            typeof(MinimumDepthOfBinaryTreeSolution),
            nameof(MinimumDepthOfBinaryTreeSolution.MinDepthByBreadthFirstReduce),
            "O(m)",
            ComplexityBound.WorstCase,
            "O(w)",
            [
                new("m", "the nodes visited in level order up to the first leaf, at most n"),
                new("w", "the widest level the walk reaches, at most n"),
            ],
            [BinaryTree, "the reduce stops at the first leaf it enters", "the queue is the auxiliary space"],
            [new("Reduce.Tree in breadth-first order, unguarded at the tree tier, nodes entered", "O(m)")]),
        new(
            typeof(MinimumDepthOfBinaryTreeSolution),
            nameof(MinimumDepthOfBinaryTreeSolution.MinDepthByRecursion),
            "O(n)",
            ComplexityBound.WorstCase,
            "O(h)",
            [Nodes, Height],
            [BinaryTree, RecursionDepth],
            [new("one recursive visit per node, a one-child node descending into its child alone", "O(n)")]),
        new(
            typeof(MinimumDepthOfBinaryTreeSolution),
            nameof(MinimumDepthOfBinaryTreeSolution.MinDepthByPathSum),
            "O(n)",
            ComplexityBound.WorstCase,
            "O(h)",
            [Nodes, Height],
            [BinaryTree, ConstantCombine, RecursionDepth],
            [
                new("TreeFold over the sum of paths, one Combine per node", "O(n)"),
                new("FoldStack, the open nodes' child results", "O(h)"),
            ]),
        new(
            typeof(MinimumDepthOfBinaryTreeSolution),
            nameof(MinimumDepthOfBinaryTreeSolution.MinDepthByWrittenOutPathSum),
            "O(n)",
            ComplexityBound.WorstCase,
            "O(h)",
            [Nodes, Height],
            [BinaryTree, ConstantCombine, RecursionDepth],
            [new("the sum of paths written out for two places, one visit per node", "O(n)")]),
        new(
            typeof(BalancedBinaryTreeSolution),
            nameof(BalancedBinaryTreeSolution.IsBalancedByTopDownHeightCheck),
            "O(n d)",
            ComplexityBound.WorstCase,
            "O(h)",
            [
                Nodes,
                Height,
                new(
                    "d",
                    "the depth of the deepest node the check reaches, a node every one of whose ancestors passed; " +
                    "log n for a balanced tree, at most h"),
            ],
            [
                BinaryTree,
                RecursionDepth,
                "the check stops at the first node it reaches whose subtrees' heights differ by more than one",
            ],
            [
                new("both children's heights at each node reached, a pass over its subtree", "O(n)"),
                new("nodes whose subtree a given node lies in, among those reached", "O(d)"),
            ]),
        new(
            typeof(BalancedBinaryTreeSolution),
            nameof(BalancedBinaryTreeSolution.IsBalancedByHeightRecursion),
            "O(n)",
            ComplexityBound.WorstCase,
            "O(h)",
            [Nodes, Height],
            [BinaryTree, RecursionDepth],
            [new("one post-order visit per node, each returning its height or the unbalanced marker", "O(n)")]),
        new(
            typeof(BalancedBinaryTreeSolution),
            nameof(BalancedBinaryTreeSolution.IsBalancedByGreatestDifference),
            "O(n)",
            ComplexityBound.WorstCase,
            "O(h)",
            [Nodes, Height],
            [BinaryTree, ConstantCombine, RecursionDepth],
            [
                new("AssistedFold.KeptAside: heights folded upwards, the greatest difference kept beside the walk, one Combine per node", "O(n)"),
                new("FoldStack, the open nodes' child heights", "O(h)"),
            ]),
        new(
            typeof(DiameterOfBinaryTreeSolution),
            nameof(DiameterOfBinaryTreeSolution.DiameterByRecomputedHeightPerNode),
            "O(n h)",
            ComplexityBound.WorstCase,
            "O(h)",
            [Nodes, Height],
            [BinaryTree, RecursionDepth, "O(n log n) for a balanced tree, O(n^2) for a path"],
            [
                new("both children's heights recomputed at every node, a pass over its subtree", "O(n)"),
                new("ancestors of a node, each recomputing a height over it", "O(h)"),
            ]),
        new(
            typeof(DiameterOfBinaryTreeSolution),
            nameof(DiameterOfBinaryTreeSolution.DiameterByTreeMetricsFold),
            "O(n)",
            ComplexityBound.WorstCase,
            "O(h)",
            [Nodes, Height],
            [BinaryTree, ConstantCombine, RecursionDepth],
            [
                new("TreeMetrics.Diameter through TreeFold's recursion, one Combine per node", "O(n)"),
                new("FoldStack, the open nodes' child results", "O(h)"),
            ]),
        new(
            typeof(DiameterOfBinaryTreeSolution),
            nameof(DiameterOfBinaryTreeSolution.DiameterByPathSum),
            "O(n)",
            ComplexityBound.WorstCase,
            "O(h)",
            [Nodes, Height],
            [BinaryTree, ConstantCombine, RecursionDepth],
            [
                new("TreeFold over the sum of paths, one Combine per node", "O(n)"),
                new("FoldStack, the open nodes' child results", "O(h)"),
            ]),
        new(
            typeof(DiameterOfBinaryTreeSolution),
            nameof(DiameterOfBinaryTreeSolution.DiameterByHeightsKeptAside),
            "O(n)",
            ComplexityBound.WorstCase,
            "O(h)",
            [Nodes, Height],
            [BinaryTree, ConstantCombine, RecursionDepth],
            [
                new("AssistedFold.KeptAside: heights folded upwards, the longest path kept beside the walk, one Combine per node", "O(n)"),
                new("FoldStack, the open nodes' child results", "O(h)"),
            ]),
        new(
            typeof(DiameterOfBinaryTreeSolution),
            nameof(DiameterOfBinaryTreeSolution.DiameterByWrittenOutPathSum),
            "O(n)",
            ComplexityBound.WorstCase,
            "O(h)",
            [Nodes, Height],
            [BinaryTree, ConstantCombine, RecursionDepth],
            [new("the sum of paths written out for two places, one visit per node", "O(n)")]),
        new(
            typeof(BinaryTreeMaximumPathSumSolution),
            nameof(BinaryTreeMaximumPathSumSolution.MaxPathSumByGainRecursion),
            "O(n)",
            ComplexityBound.WorstCase,
            "O(h)",
            [Nodes, Height],
            [BinaryTree, RecursionDepth, "node values fit an int, and so does every path sum, as the statement's bounds give"],
            [new("one post-order visit per node, updating the best bent path", "O(n)")]),
        new(
            typeof(BinaryTreeMaximumPathSumSolution),
            nameof(BinaryTreeMaximumPathSumSolution.MaxPathSumByProductFold),
            "O(n)",
            ComplexityBound.WorstCase,
            "O(h)",
            [Nodes, Height],
            [BinaryTree, ConstantCombine, RecursionDepth, "node values fit an int, and so does every path sum, as the statement's bounds give"],
            [
                new("TreeFold over the binary topology, one Combine per node producing the product report", "O(n)"),
                new("FoldStack, the open nodes' child results", "O(h)"),
            ]),
        new(
            typeof(BinaryTreeMaximumPathSumSolution),
            nameof(BinaryTreeMaximumPathSumSolution.MaxPathSumByPathsKeptAside),
            "O(n)",
            ComplexityBound.WorstCase,
            "O(h)",
            [Nodes, Height],
            [BinaryTree, ConstantCombine, RecursionDepth, "node values fit an int, and so does every path sum, as the statement's bounds give"],
            [
                new("AssistedFold.KeptAside: greatest downward sums folded upwards, the best bent path kept beside the walk, one Combine per node", "O(n)"),
                new("FoldStack, the open nodes' child results", "O(h)"),
            ]),
        new(
            typeof(BinaryTreeMaximumPathSumSolution),
            nameof(BinaryTreeMaximumPathSumSolution.MaxPathSumByWrittenOutPathSum),
            "O(n)",
            ComplexityBound.WorstCase,
            "O(h)",
            [Nodes, Height],
            [BinaryTree, ConstantCombine, RecursionDepth, "node values fit an int, and so does every path sum, as the statement's bounds give"],
            [new("the sum of paths written out for two places, one visit per node", "O(n)")]),
    ];
}
