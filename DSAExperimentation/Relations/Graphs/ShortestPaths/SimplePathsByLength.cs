using System.Numerics;
using DSAExperimentation.Relations.Equivalences;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Graphs.Adjacency;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.ShortestPaths;

// Yen's search. The next path in order leaves some path already listed at one of its vertices. So for each vertex of the
// path just listed, the part before it is kept, the edges that the listed paths with the same beginning take from it are
// barred, and the vertices of that beginning are too. The shortest way on from there completes a candidate, and the
// shortest candidate is the next path.
//
// A path is known by its vertices. Of several edges between the same two only the lightest counts.
/// <summary>The paths between two vertices that meet no vertex twice, the shortest first.</summary>
public static class SimplePathsByLength
{
    private const string NegativeWeightMessage = "Every weight must be zero or more.";

    /// <summary>Lists the shortest paths.</summary>
    /// <typeparam name="TWeight">The weight type.</typeparam>
    /// <param name="vertexCount">The number of vertices, numbered from zero.</param>
    /// <param name="edges">Directed edges, none with a negative weight.</param>
    /// <param name="source">Where every path starts.</param>
    /// <param name="target">Where every path ends.</param>
    /// <param name="count">The most paths to list.</param>
    /// <returns>Up to that many paths, each with its length, none shorter than the one before.</returns>
    /// <exception cref="ArgumentException">A weight is negative.</exception>
    public static IReadOnlyList<(TWeight Length, int[] Path)> Shortest<TWeight>(
        int vertexCount, IReadOnlyList<(int From, int To, TWeight Weight)> edges, int source, int target, int count)
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
    {
        ArgumentNullException.ThrowIfNull(edges);
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        if (edges.Any(edge => TWeight.IsNegative(edge.Weight)))
        {
            throw new ArgumentException(NegativeWeightMessage, nameof(edges));
        }

        var lightest = edges.GroupBy(edge => (edge.From, edge.To)).ToDictionary(group => group.Key, group => group.Min(edge => edge.Weight)!);
        var listed = new List<(TWeight Length, int[] Path)>();
        var candidates = new Heap<(int[] Node, TWeight Priority), ByPriorityOrder<int[], TWeight>>();
        var met = new HashSet<int[]>(SequenceEquality<int>.Instance);
        Propose([], source, []);

        while (listed.Count < count && candidates.TryPop(out var next))
        {
            var path = next.Node;
            listed.Add((next.Priority, path));

            for (var last = 0; last < path.Length - 1; last++)
            {
                var beginning = path[..(last + 1)];
                Propose(
                    path[..last], path[last],
                    [.. listed.Where(other => other.Path.Length > last + 1 && other.Path.AsSpan(0, last + 1).SequenceEqual(beginning))
                        .Select(other => other.Path[last + 1])]);
            }
        }

        return listed;

        // Completes a beginning by the shortest way on from a vertex, without the vertices before it and the barred ones after it.
        void Propose(int[] before, int from, HashSet<int> barred)
        {
            var open = lightest
                .Where(edge => !before.Contains(edge.Key.From) && !before.Contains(edge.Key.To) && !(edge.Key.From == from && barred.Contains(edge.Key.To)))
                .Select(edge => (edge.Key.From, edge.Key.To, edge.Value));
            var end = ShortestBetween(vertexCount, [.. open], from, target);
            int[] path = [.. before, .. end];

            if (end.Count > 0 && met.Add(path))
            {
                candidates.Push((path, path.Zip(path.Skip(1)).Aggregate(TWeight.Zero, (sum, step) => sum + lightest[step])));
            }
        }
    }

    private static IReadOnlyList<int> ShortestBetween<TWeight>(
        int vertexCount, IReadOnlyList<(int From, int To, TWeight Weight)> edges, int source, int target)
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
    {
        var vertices = new DenseRangeVertices(vertexCount);
        var distances = new DenseVertexMap<int, TWeight, DenseRangeVertices>(vertices);
        var predecessors = new HashVertexMap<int, int>();
        ShortestPath.Dijkstra<
            CompressedWeightedSuccessors<TWeight>, int, CompressedWeightedEdges<TWeight>, TWeight,
            Heap<(int Node, TWeight Priority), ByPriorityOrder<int, TWeight>>, DenseVertexMap<int, TWeight, DenseRangeVertices>,
            DenseVertexSet<int, DenseRangeVertices>, HashVertexMap<int, int>>(
            new(new(vertexCount, edges)), source, new(), distances, new(vertices), predecessors);

        return distances.TryGetValue(target, out _) ? ShortestPath.Path(predecessors.Values, source, target) : [];
    }
}
