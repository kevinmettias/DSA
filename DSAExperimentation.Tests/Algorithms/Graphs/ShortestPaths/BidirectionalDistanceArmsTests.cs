using DSAExperimentation.Algorithms.Graphs.ShortestPaths;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Adjacency;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.Tests.DataStructures.Graphs;

namespace DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths;

// Bidirectional search, the consumer IPredecessors is written for, run over every reverse arm on seeded undirected
// graphs: the compressed runs, the symmetric relation's own successors and the scan each give every sampled pair the
// distance the reversal into lists gives.
public sealed partial class BidirectionalDistanceArmsTests
{
    private const int Seed = 77;
    private const int Graphs = 10;
    private const int VertexCount = 40;
    private const int EdgesPerVertex = 1;
    private const int Pairs = 20;

    [Fact]
    public void Between_UnderEveryReverseArm_AgreesWithTheReversal()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < Graphs; graph++)
        {
            var successors = PredecessorGraphs.Undirected(random, VertexCount, EdgesPerVertex);
            var reversal = new ReversedSuccessors<int, WeightedSuccessorsAsSuccessors<int, CompressedWeightedSuccessors<int>, CompressedWeightedEdges<int>, int>, EdgeTargets<int, int, CompressedWeightedEdges<int>>, DenseRangeVertices>(successors, new(VertexCount));
            var compressed = CompressedPredecessors.Of<WeightedSuccessorsAsSuccessors<int, CompressedWeightedSuccessors<int>, CompressedWeightedEdges<int>, int>, EdgeTargets<int, int, CompressedWeightedEdges<int>>>(successors, VertexCount);

            for (var pair = 0; pair < Pairs; pair++)
            {
                var (source, target) = (random.Next(VertexCount), random.Next(VertexCount));
                var expected = BidirectionalDistance.Between<WeightedSuccessorsAsSuccessors<int, CompressedWeightedSuccessors<int>, CompressedWeightedEdges<int>, int>, ReversedSuccessors<int, WeightedSuccessorsAsSuccessors<int, CompressedWeightedSuccessors<int>, CompressedWeightedEdges<int>, int>, EdgeTargets<int, int, CompressedWeightedEdges<int>>, DenseRangeVertices>, int, EdgeTargets<int, int, CompressedWeightedEdges<int>>, ListChildren<int>>(successors, reversal, source, target);

                Assert.Equal(
                    (expected, expected, expected),
                    (BidirectionalDistance.Between<WeightedSuccessorsAsSuccessors<int, CompressedWeightedSuccessors<int>, CompressedWeightedEdges<int>, int>, CompressedPredecessors, int, EdgeTargets<int, int, CompressedWeightedEdges<int>>, OffsetChildren>(successors, compressed, source, target),
                     BidirectionalDistance.Between<WeightedSuccessorsAsSuccessors<int, CompressedWeightedSuccessors<int>, CompressedWeightedEdges<int>, int>, SuccessorsAsPredecessors<int, WeightedSuccessorsAsSuccessors<int, CompressedWeightedSuccessors<int>, CompressedWeightedEdges<int>, int>, EdgeTargets<int, int, CompressedWeightedEdges<int>>>, int, EdgeTargets<int, int, CompressedWeightedEdges<int>>, EdgeTargets<int, int, CompressedWeightedEdges<int>>>(successors, new(successors), source, target),
                     BidirectionalDistance.Between<WeightedSuccessorsAsSuccessors<int, CompressedWeightedSuccessors<int>, CompressedWeightedEdges<int>, int>, ScannedPredecessors<WeightedSuccessorsAsSuccessors<int, CompressedWeightedSuccessors<int>, CompressedWeightedEdges<int>, int>, EdgeTargets<int, int, CompressedWeightedEdges<int>>>, int, EdgeTargets<int, int, CompressedWeightedEdges<int>>, ListChildren<int>>(successors, new(successors, VertexCount), source, target)));
            }
        }
    }
}
