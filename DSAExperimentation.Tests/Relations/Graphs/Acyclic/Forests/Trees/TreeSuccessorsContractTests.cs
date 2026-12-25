using DSAExperimentation.Experiments.Families.Trees;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees;

// The tree tier's law on top of the DAG law: one incoming edge per non-root, none per root, and a
// walk from the roots that reaches every reachable vertex exactly once. Stated as a law, not as
// agreement with another witness.
public abstract class TreeSuccessorsContractTests<TSuccessors, TVertex, TChildren, THooks>
    : DagSuccessorsContractTests<TSuccessors, TVertex, TChildren, THooks>
    where TVertex : notnull
    where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
    where TChildren : struct, IChildren<TVertex>
    where THooks : TreeSuccessorContractsConfigurations.ITreeSuccessorsHooks<TSuccessors, TVertex, TChildren>
{
    private static TSuccessors Successors => THooks.Successors;

    private static IReadOnlyList<TVertex> Roots => THooks.Roots;

    [Fact]
    public void TreeLaw_EveryNonRootHasOneParentAndEveryVertexIsReachedOnce() =>
        Assert.Empty(SuccessorLaws.TreeViolations<TVertex, TSuccessors, TChildren>(Successors, Roots));
}
