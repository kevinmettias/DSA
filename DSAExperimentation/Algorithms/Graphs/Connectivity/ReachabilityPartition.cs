using DSAExperimentation.Algorithms.Graphs.Reducing;
using DSAExperimentation.DataStructures.Capabilities.Partitions;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Adjacency;

namespace DSAExperimentation.Algorithms.Graphs.Connectivity;

// Partition maintenance at its most general (program S; the graph-general arm of IDisjointSets): no union-find
// structure at all, only a growing undirected graph. A union adds an edge both ways; a find walks the element's
// component with the library's guarded graph reduce and answers its least element, so the representative is
// canonical; the walk is breadth-first, so a path-shaped component costs no stack. Everything a union-find forest
// adds is absent - no parent array, no linking, no compression - and what replaces it is a walk of the whole
// component on every find: the cost the specialization removes, and the reason it exists. It answers what every
// other arm answers, because partition maintenance is reachability in the graph of unions.
/// <summary>Disjoint sets kept as the components of a graph whose edges are the unions made.</summary>
public sealed class ReachabilityPartition : IDisjointSets
{
    private readonly AdjacencyNode[] _nodes;

    /// <inheritdoc/>
    public int Count => _nodes.Length;

    /// <summary>Creates the graph with no edges, every element its own component.</summary>
    /// <param name="count">The number of elements.</param>
    public ReachabilityPartition(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        _nodes = [.. Enumerable.Range(0, count).Select(id => new AdjacencyNode(id))];
    }

    /// <inheritdoc/>
    public int Find(int element) =>
        Reduce.Graph<AdjacencyNode, AdjacencyTopology, ListChildren<AdjacencyNode>, BreadthFirstReduceOrder<AdjacencyNode>, LeastIdReduceAlgebra, int>(NodeAt(element));

    /// <inheritdoc/>
    public void Union(int first, int second)
    {
        var (from, to) = (NodeAt(first), NodeAt(second));

        if (from != to)
        {
            from.Neighbors.Add(to);
            to.Neighbors.Add(from);
        }
    }

    /// <inheritdoc/>
    public bool IsConnected(int first, int second) => Find(first) == Find(second);

    private AdjacencyNode NodeAt(int element)
    {
        if ((uint)element >= (uint)_nodes.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(element), element, DisjointSetsConstants.OutsideMessage);
        }

        return _nodes[element];
    }
}
