using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Contracts.Topologies;

// The DAG tier's law, checked over a whole topology rather than assumed from each witness's
// construction: a depth-first walk that tracks the path it holds never re-enters a vertex on it.
public abstract class DagSuccessorsContractTests<TVertex, TSuccessors, TChildren>
    where TVertex : notnull
    where TSuccessors : struct, IDagSuccessors<TVertex, TChildren>
    where TChildren : struct, IChildren<TVertex>
{
    protected abstract TSuccessors Successors { get; }

    protected abstract IReadOnlyList<TVertex> Roots { get; }

    [Fact]
    public void DagLaw_APathNeverReEntersAVertexItHolds() =>
        Assert.Empty(SuccessorLaws.DagViolations<TVertex, TSuccessors, TChildren>(Successors, Roots));
}
