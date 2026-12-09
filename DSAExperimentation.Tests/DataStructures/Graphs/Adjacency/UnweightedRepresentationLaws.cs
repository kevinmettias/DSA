using DSAExperimentation.DataStructures.Graphs.Adjacency;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Adjacency;

// The unweighted representations, each running UnweightedRepresentationLawTests (program S): the node graph, the
// arrays per vertex, the compressed runs, the sorted edge list and the bit matrix.
public static partial class UnweightedRepresentationLaws
{
    /// <summary>The graph of adjacency nodes.</summary>
    public sealed class Nodes : UnweightedRepresentationLawTests<NodeSuccessors, NeighborChildren>
    {
        protected override NodeSuccessors Build(int vertexCount, IReadOnlyList<(int From, int To)> edges) => NodeSuccessors.Of(vertexCount, edges);
    }

    /// <summary>One array of targets per vertex.</summary>
    public sealed class ArraysPerVertex : UnweightedRepresentationLawTests<AdjacencyArraySuccessors, OffsetChildren>
    {
        protected override AdjacencyArraySuccessors Build(int vertexCount, IReadOnlyList<(int From, int To)> edges) => AdjacencyArraySuccessors.Of(vertexCount, edges);
    }

    /// <summary>The compressed runs.</summary>
    public sealed class Compressed : UnweightedRepresentationLawTests<CompressedSuccessors, OffsetChildren>
    {
        protected override CompressedSuccessors Build(int vertexCount, IReadOnlyList<(int From, int To)> edges) => CompressedSuccessors.Of(vertexCount, edges);
    }

    /// <summary>The edge list sorted by source.</summary>
    public sealed class SortedEdges : UnweightedRepresentationLawTests<SortedEdgeSuccessors, OffsetChildren>
    {
        protected override SortedEdgeSuccessors Build(int vertexCount, IReadOnlyList<(int From, int To)> edges) => SortedEdgeSuccessors.Of(edges);
    }

    /// <summary>The bit matrix.</summary>
    public sealed class BitMatrix : UnweightedRepresentationLawTests<BitMatrixSuccessors, BitRowChildren>
    {
        protected override BitMatrixSuccessors Build(int vertexCount, IReadOnlyList<(int From, int To)> edges) => BitMatrixSuccessors.Of(vertexCount, edges);
    }
}
