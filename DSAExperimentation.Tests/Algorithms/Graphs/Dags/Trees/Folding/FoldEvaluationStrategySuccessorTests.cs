using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Folding;
using DSAExperimentation.Tests.Algorithms.Graphs.Folding.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Folding;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Dags.Trees.Folding;

// IFoldEvaluationStrategy's member is written on the successor chain (ARCHITECTURE.md §3.2). Handed a
// successor witness of its own - not the static adapter - each strategy folds the sample tree exactly as
// its reference-node Evaluate folds it through the static witness.
public sealed class FoldEvaluationStrategySuccessorTests
{
    // A -> [B, C, D], B -> [E, F], D -> [G] (TestTrees.NArySample)
    [Fact]
    public void Recursive_SuccessorWitness_FoldsAsTheStaticWitness()
        => Assert.Equal(
            ViaStaticWitness<RecursiveFoldEvaluation<TestNode>>(),
            ViaSuccessors<RecursiveFoldEvaluation<TestNode>>());

    [Fact]
    public void Iterative_SuccessorWitness_FoldsAsTheStaticWitness()
        => Assert.Equal(
            ViaStaticWitness<IterativeFoldEvaluation<TestNode>>(),
            ViaSuccessors<IterativeFoldEvaluation<TestNode>>());

    [Fact]
    public void BothStrategies_SuccessorWitness_CombineInChildOrder()
    {
        Assert.Equal("ABEFCDG", ViaSuccessors<RecursiveFoldEvaluation<TestNode>>());
        Assert.Equal("ABEFCDG", ViaSuccessors<IterativeFoldEvaluation<TestNode>>());
    }

    private static string ViaSuccessors<TStrategy>()
        where TStrategy : struct, IFoldEvaluationStrategy<TestNode>
        => TStrategy.Evaluate<
            ChildListSuccessors, ListChildren<TestNode>,
            NaturalChildOrder<TestNode, ListChildren<TestNode>>, ListChildren<TestNode>,
            RecordingNamesFoldAlgebra, string>(default, TestTrees.NArySample(), new RecordingNamesFoldAlgebra([]));

    private static string ViaStaticWitness<TStrategy>()
        where TStrategy : struct, IFoldEvaluationStrategy<TestNode>
        => TStrategy.Evaluate<
            StaticTreeSuccessors<TestTopology, TestNode, ListChildren<TestNode>>, ListChildren<TestNode>,
            NaturalChildOrder<TestNode, ListChildren<TestNode>>, ListChildren<TestNode>,
            RecordingNamesFoldAlgebra, string>(default, TestTrees.NArySample(), new RecordingNamesFoldAlgebra([]));

    // A successor witness written for this test, reading the same child lists TestTopology reads.
    private readonly struct ChildListSuccessors : ITreeSuccessors<TestNode, ListChildren<TestNode>>
    {
        public ListChildren<TestNode> Successors(TestNode vertex) => TestTopology.GetChildren(vertex);
    }
}
