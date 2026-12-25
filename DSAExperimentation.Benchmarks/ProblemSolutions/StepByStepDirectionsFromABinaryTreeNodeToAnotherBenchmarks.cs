using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.LeetCode.Solutions.StepByStepDirectionsFromABinaryTreeNodeToAnother;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: both arms are
// StepByStepDirectionsFromABinaryTreeNodeToAnotherSolution's, the same methods
// StepByStepDirectionsFromABinaryTreeNodeToAnotherSolutionTests proves correct. Both
// route between the leftmost and rightmost leaf of a balanced tree - an ancestor
// at the root, the worst case for either approach - and both are handed the
// prepared nodes their hoisted overload takes, so tree construction and endpoint
// selection are charged to [GlobalSetup] rather than to the search. The tree is complete
// and its node values are 1..NodeCount, the distinct [1, n] LC 2096 promises.
public class StepByStepDirectionsFromABinaryTreeNodeToAnotherBenchmarks
{
    private BinaryTreeNode<int> _root = null!;

    private BinaryTreeNode<int> _start = null!;
    private BinaryTreeNode<int> _dest = null!;
    [Params(200, 2_000)]
    public int NodeCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        int[] levelOrder = [.. Enumerable.Range(1, NodeCount)];
        _root = BinaryTrees.Complete(levelOrder);
        _start = LeftmostLeaf(_root);
        _dest = RightmostLeaf(_root);
    }

    private static BinaryTreeNode<int> LeftmostLeaf(BinaryTreeNode<int> node)
    {
        // Descend while the node has any child, preferring the left one. The loop
        // condition is a read of the child it is about to take rather than `true`,
        // so what ends the loop is on the line that starts it.
        var next = node.Left ?? node.Right;
        while (next is not null)
        {
            node = next;
            next = node.Left ?? node.Right;
        }

        return node;
    }

    private static BinaryTreeNode<int> RightmostLeaf(BinaryTreeNode<int> node)
    {
        var next = node.Right ?? node.Left;
        while (next is not null)
        {
            node = next;
            next = node.Right ?? node.Left;
        }

        return node;
    }

    [Benchmark(Baseline = true)]
    public string DirectPathSearch() =>
        StepByStepDirectionsFromABinaryTreeNodeToAnotherSolution.GetDirectionsByPathSearch(_root, _start, _dest);

    [Benchmark]
    public string LowestCommonAncestorWithRootToLeafPaths() =>
        StepByStepDirectionsFromABinaryTreeNodeToAnotherSolution.GetDirectionsByLowestCommonAncestorPaths(
            _root, _start, _dest);
}
