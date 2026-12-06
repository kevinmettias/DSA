using System.Collections.Immutable;
using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

// A weighted witness over a value vertex whose adjacency is a table: vertex i's edges are row i,
// read in row order. It is the value-vertex counterpart of WeightedTopology, which carries the same
// graph with reference nodes.
internal readonly struct TableSuccessors(ImmutableArray<ImmutableArray<(int Data, TableVertex Target)>> edges)
    : IWeightedSuccessors<TableVertex, TableSuccessors.Edges, int>
{
    public Edges Successors(TableVertex vertex) => new(edges[vertex.Id]);

    internal readonly struct Edges(ImmutableArray<(int Data, TableVertex Target)> edges)
        : IEdges<TableVertex, int>
    {
        public int Count => edges.Length;

        public (int Data, TableVertex Target) Get(int index) => edges[index];
    }
}
