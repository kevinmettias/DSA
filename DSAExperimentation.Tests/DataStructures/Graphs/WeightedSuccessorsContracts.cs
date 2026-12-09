using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Adjacency;

namespace DSAExperimentation.Tests.DataStructures.Graphs;

// The weighted successors' integer-vertex configurations, each running WeightedSuccessorsContractTests (program
// S): the adjacency array of growable lists and the compressed runs.
public static partial class WeightedSuccessorsContracts
{
    /// <summary>One list of weighted out-edges per vertex.</summary>
    public sealed class AdjacencyArray : WeightedSuccessorsContractTests<WeightedAdjacencyArray<int>, ListEdges<int, int>>
    {
        protected override WeightedAdjacencyArray<int> Build(int vertexCount, IReadOnlyList<(int From, int To, int Weight)> edges)
        {
            var adjacency = Enumerable.Range(0, vertexCount).Select(_ => new List<(int Weight, int Target)>()).ToArray();

            foreach (var (from, to, weight) in edges)
            {
                adjacency[from].Add((weight, to));
            }

            return new(adjacency);
        }
    }

    /// <summary>The compressed runs.</summary>
    public sealed class Compressed : WeightedSuccessorsContractTests<CompressedWeightedSuccessors<int>, CompressedWeightedEdges<int>>
    {
        protected override CompressedWeightedSuccessors<int> Build(int vertexCount, IReadOnlyList<(int From, int To, int Weight)> edges) =>
            new(new CompressedWeightedGraph<int>(vertexCount, edges));
    }
}
