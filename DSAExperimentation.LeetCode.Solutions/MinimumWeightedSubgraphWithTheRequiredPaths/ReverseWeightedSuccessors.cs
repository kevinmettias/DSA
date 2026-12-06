using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using Node = DSAExperimentation.DataStructures.Graphs.Adjacency.WeightedAdjacencyNode<long>;
using Forward = DSAExperimentation.DataStructures.Graphs.Contracts.Topologies.StaticWeightedSuccessors<
    DSAExperimentation.DataStructures.Graphs.Adjacency.WeightedAdjacencyTopology<long>,
    DSAExperimentation.DataStructures.Graphs.Adjacency.WeightedAdjacencyNode<long>,
    DSAExperimentation.DataStructures.Graphs.Contracts.Ordering.ListEdges<
        DSAExperimentation.DataStructures.Graphs.Adjacency.WeightedAdjacencyNode<long>, long>,
    long>;
using Projection = DSAExperimentation.DataStructures.Graphs.Contracts.Topologies.WeightedSuccessorsAsSuccessors<
    DSAExperimentation.DataStructures.Graphs.Adjacency.WeightedAdjacencyNode<long>,
    DSAExperimentation.DataStructures.Graphs.Contracts.Topologies.StaticWeightedSuccessors<
        DSAExperimentation.DataStructures.Graphs.Adjacency.WeightedAdjacencyTopology<long>,
        DSAExperimentation.DataStructures.Graphs.Adjacency.WeightedAdjacencyNode<long>,
        DSAExperimentation.DataStructures.Graphs.Contracts.Ordering.ListEdges<
            DSAExperimentation.DataStructures.Graphs.Adjacency.WeightedAdjacencyNode<long>, long>,
        long>,
    DSAExperimentation.DataStructures.Graphs.Contracts.Ordering.ListEdges<
        DSAExperimentation.DataStructures.Graphs.Adjacency.WeightedAdjacencyNode<long>, long>,
    long>;

namespace DSAExperimentation.LeetCode.Solutions.MinimumWeightedSubgraphWithTheRequiredPaths;

// The forward graph's edges seen backwards with their weights. A vertex's successors are the
// vertices with an edge to it, read from ReversedSuccessors over the same forward relation, and an
// edge's weight is looked up in the predecessor's own forward edges, so nothing is copied: the view
// is the forward weighted value and the shared reverse relation, both already laid out.
internal readonly struct ReverseWeightedSuccessors
    : IWeightedSuccessors<Node, ReverseWeightedSuccessors.Edges, long>
{
    private readonly Forward _forward;

    private readonly ReversedSuccessors<
        Node, Projection, EdgeTargets<Node, long, ListEdges<Node, long>>, ForwardVertices> _reversed;

    private ReverseWeightedSuccessors(
        Forward forward,
        ReversedSuccessors<Node, Projection, EdgeTargets<Node, long, ListEdges<Node, long>>, ForwardVertices> reversed)
    {
        _forward = forward;
        _reversed = reversed;
    }

    // Reverses the forward nodes' relation over their own dense universe.
    public static ReverseWeightedSuccessors Build(Node[] nodes) =>
        new(default, new ReversedSuccessors<
            Node, Projection, EdgeTargets<Node, long, ListEdges<Node, long>>, ForwardVertices>(
            new Projection(default), new ForwardVertices(nodes)));

    public Edges Successors(Node vertex) => new(_forward, _reversed.Predecessors(vertex), vertex);

    // One vertex's reverse edges, computed from the predecessor view and the forward edge lists.
    internal readonly struct Edges(
        Forward forward, ListChildren<Node> parents, Node vertex) : IEdges<Node, long>
    {
        public int Count => parents.Count;

        public (long Data, Node Target) Get(int index)
        {
            var predecessor = parents.Get(index);

            return (WeightTo(predecessor), predecessor);
        }

        // The least weight any edge from the predecessor to the vertex carries, which is what the
        // reverse graph's parallel edges amount to under Dijkstra. The predecessor came from the
        // reverse relation, so at least one edge joins it to the vertex.
        private long WeightTo(Node from)
        {
            var edges = forward.Successors(from);
            var weight = long.MaxValue;

            for (var edge = 0; edge < edges.Count; edge++)
            {
                var (data, target) = edges.Get(edge);

                if (ReferenceEquals(target, vertex) && data < weight)
                {
                    weight = data;
                }
            }

            return weight;
        }
    }
}
