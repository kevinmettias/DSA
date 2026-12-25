using DSAExperimentation.Experiments.Families.Trees;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic;

// The DAG tier's law, checked over a whole topology rather than assumed from each witness's
// construction: a depth-first walk that tracks the path it holds never re-enters a vertex on it.
public abstract class DagSuccessorsContractTests<TSuccessors, TVertex, TChildren, THooks>
    where TVertex : notnull
    where TSuccessors : struct, IDagSuccessors<TVertex, TChildren>
    where TChildren : struct, IChildren<TVertex>
    where THooks : DagSuccessorContractsConfigurations.IDagSuccessorsHooks<TSuccessors, TVertex, TChildren>
{
    private static TSuccessors Successors => THooks.Successors;

    private static IReadOnlyList<TVertex> Roots => THooks.Roots;

    [Fact]
    public void DagLaw_APathNeverReEntersAVertexItHolds() =>
        Assert.Empty(SuccessorLaws.DagViolations<TVertex, TSuccessors, TChildren>(Successors, Roots));
}
