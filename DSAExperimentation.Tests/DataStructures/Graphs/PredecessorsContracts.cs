using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Adjacency;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;

namespace DSAExperimentation.Tests.DataStructures.Graphs;

// The reverse relation's configurations, each running PredecessorsContractTests (program S): the reversal into lists,
// the compressed runs, the symmetric relation's own successors and the scan.
public static partial class PredecessorsContracts
{
    /// <summary>The reversal into one list per vertex.</summary>
    public sealed class Reversed : PredecessorsContractTests<ReversedSuccessors<int, PredecessorGraphs.UndirectedSuccessors, EdgeTargets<int, int, CompressedWeightedEdges<int>>, DenseRangeVertices>, ListChildren<int>>
    {
        protected override ReversedSuccessors<int, PredecessorGraphs.UndirectedSuccessors, EdgeTargets<int, int, CompressedWeightedEdges<int>>, DenseRangeVertices> Create(PredecessorGraphs.UndirectedSuccessors successors, int vertexCount) =>
            new(successors, new DenseRangeVertices(vertexCount));
    }

    /// <summary>The compressed runs.</summary>
    public sealed class Compressed : PredecessorsContractTests<CompressedPredecessors, OffsetChildren>
    {
        protected override CompressedPredecessors Create(PredecessorGraphs.UndirectedSuccessors successors, int vertexCount) =>
            CompressedPredecessors.Of<PredecessorGraphs.UndirectedSuccessors, EdgeTargets<int, int, CompressedWeightedEdges<int>>>(successors, vertexCount);
    }

    /// <summary>The symmetric relation's own successors.</summary>
    public sealed class Symmetric : PredecessorsContractTests<SuccessorsAsPredecessors<int, PredecessorGraphs.UndirectedSuccessors, EdgeTargets<int, int, CompressedWeightedEdges<int>>>, EdgeTargets<int, int, CompressedWeightedEdges<int>>>
    {
        protected override SuccessorsAsPredecessors<int, PredecessorGraphs.UndirectedSuccessors, EdgeTargets<int, int, CompressedWeightedEdges<int>>> Create(PredecessorGraphs.UndirectedSuccessors successors, int vertexCount) =>
            new(successors);
    }

    /// <summary>The scan of every edge at each question.</summary>
    public sealed class Scanned : PredecessorsContractTests<ScannedPredecessors<PredecessorGraphs.UndirectedSuccessors, EdgeTargets<int, int, CompressedWeightedEdges<int>>>, ListChildren<int>>
    {
        protected override ScannedPredecessors<PredecessorGraphs.UndirectedSuccessors, EdgeTargets<int, int, CompressedWeightedEdges<int>>> Create(PredecessorGraphs.UndirectedSuccessors successors, int vertexCount) =>
            new(successors, vertexCount);
    }
}
