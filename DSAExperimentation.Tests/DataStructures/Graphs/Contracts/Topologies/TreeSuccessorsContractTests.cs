using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Contracts.Topologies;

// The tree tier's law on top of the DAG law: one incoming edge per non-root, none per root, and a
// walk from the roots that reaches every reachable vertex exactly once. Stated as a law, not as
// agreement with another witness.
public abstract class TreeSuccessorsContractTests<TVertex, TSuccessors, TChildren>
    : DagSuccessorsContractTests<TVertex, TSuccessors, TChildren>
    where TVertex : notnull
    where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
    where TChildren : struct, IChildren<TVertex>
{
    [Fact]
    public void TreeLaw_EveryNonRootHasOneParentAndEveryVertexIsReachedOnce() =>
        Assert.Empty(SuccessorLaws.TreeViolations<TVertex, TSuccessors, TChildren>(Successors, Roots));
}
