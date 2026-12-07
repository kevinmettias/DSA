using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Folding;
using DSAExperimentation.Tests.Algorithms.Graphs.Folding.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Folding;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Dags.Trees.Folding;

// Evaluate is called directly, the static witness carried by StaticTreeSuccessors as TreeFold carries
// it, rather than through TreeFold.Fold, which only adds the null-root check in front of it.
public sealed partial class IterativeFoldEvaluationTests
{
    // Far deeper than the default one-megabyte stack holds frames for, so a fold that
    // recursed once per level would overflow before reaching the bottom.
    private const int DeeperThanTheCallStack = 100_000;

    // A -> [B, C, D], B -> [E, F], D -> [G] (TestTrees.NArySample)
    //
    // The bottom-up pass walks nodes in reverse discovery order, but each node's children
    // still reach Combine in the order the child-order witness gave them.
    [Fact]
    public void Evaluate_CombinesEachNodeWithItsChildrenInChildOrder()
        => Assert.Equal("ABEFCDG", Evaluate(TestTrees.NArySample(), []));

    [Fact]
    public void Evaluate_ReversedChildOrder_ReachesCombineReversed()
        => Assert.Equal("ADGCBFE", EvaluateReversed(TestTrees.NArySample(), []));

    // Nodes are discovered breadth-first - A, B, C, D, E, F, G - and combined in reverse, so
    // every child is combined before its parent without a call stack. Combine order is the
    // one place an impure algebra could tell this strategy from the recursive one.
    [Fact]
    public void Evaluate_CombinesInReverseBreadthFirstOrder()
    {
        var combined = new List<string>();

        Evaluate(TestTrees.NArySample(), combined);

        Assert.Equal(["G", "F", "E", "D", "C", "B", "A"], combined);
    }

    [Fact]
    public void Evaluate_ChainDeeperThanTheCallStack_FoldsWithoutOverflowing()
    {
        var root = Chain(DeeperThanTheCallStack);

        var count = IterativeFoldEvaluation<TestNode>.Evaluate<
            StaticTreeSuccessors<TestTopology, TestNode, ListChildren<TestNode>>, ListChildren<TestNode>,
            NaturalChildOrder<TestNode, ListChildren<TestNode>>, ListChildren<TestNode>,
            CountNodesFoldAlgebra, int>(default, root, default);

        Assert.Equal(DeeperThanTheCallStack, count);
    }

    private static string Evaluate(TestNode root, List<string> combined)
        => IterativeFoldEvaluation<TestNode>.Evaluate<
            StaticTreeSuccessors<TestTopology, TestNode, ListChildren<TestNode>>, ListChildren<TestNode>,
            NaturalChildOrder<TestNode, ListChildren<TestNode>>, ListChildren<TestNode>,
            RecordingNamesFoldAlgebra, string>(default, root, new RecordingNamesFoldAlgebra(combined));

    private static string EvaluateReversed(TestNode root, List<string> combined)
        => IterativeFoldEvaluation<TestNode>.Evaluate<
            StaticTreeSuccessors<TestTopology, TestNode, ListChildren<TestNode>>, ListChildren<TestNode>,
            ReverseChildOrder<TestNode, ListChildren<TestNode>>, ReversedChildren<TestNode, ListChildren<TestNode>>,
            RecordingNamesFoldAlgebra, string>(default, root, new RecordingNamesFoldAlgebra(combined));

    // A single path of the given length: every node has exactly one child but the last.
    private static TestNode Chain(int length)
    {
        var root = new TestNode("0");
        var tail = root;

        for (var i = 1; i < length; i++)
        {
            var next = new TestNode(i.ToString());
            tail.Children.Add(next);
            tail = next;
        }

        return root;
    }
}
