using System.Numerics;
using DSAExperimentation.Relations.Graphs.Searching;

namespace DSAExperimentation.Relations.Graphs.ShortestPaths;

// A shortest path over nonnegative weights never needs a vertex twice, so the search skips the vertices already on
// its path. That leaves finitely many paths, and an unreachable target is reported once no estimate is left to raise
// the threshold to. It keeps no memory but the path, so the time can be exponential in the number of vertices; with an
// exact estimate it is not, and the path may then have as many edges as there are vertices.
/// <summary>Iterative deepening A* (IDA*) for weighted shortest paths.</summary>
public static class IdaStar
{
    /// <summary>Finds a shortest way by a depth-first search that is repeated with a higher threshold.</summary>
    /// <typeparam name="TWeighted">The graph.</typeparam>
    /// <typeparam name="TVertex">The vertices.</typeparam>
    /// <typeparam name="TEdges">The view over one vertex's edges.</typeparam>
    /// <typeparam name="TWeight">The weights, none of them negative.</typeparam>
    /// <typeparam name="TKey">The bound that the threshold is held against.</typeparam>
    /// <param name="weighted">The graph's weighted adjacency.</param>
    /// <param name="source">Where the way starts.</param>
    /// <param name="target">Where it ends.</param>
    /// <param name="key">
    /// The length of a way to a vertex and an estimate of what is left, which is not negative and not more than the vertex's
    /// distance to the target. The estimate may be any number for a vertex that cannot reach the target.
    /// </param>
    /// <returns>A shortest way, or none when the target cannot be reached.</returns>
    /// <exception cref="ArgumentException">The search met an edge with a negative weight.</exception>
    public static (TWeight Length, IReadOnlyList<TVertex> Path)? Between<TWeighted, TVertex, TEdges, TWeight, TKey>(
        TWeighted weighted, TVertex source, TVertex target, TKey key)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : struct, INumber<TWeight>
        where TKey : struct, ISearchKey<TVertex, TWeight, TWeight>
    {
        TWeight? threshold = key.KeyOf(source, TWeight.Zero);

        while (threshold is { } most)
        {
            (var way, threshold) = Within<TWeighted, TVertex, TEdges, TWeight, TKey>(weighted, source, target, key, most);

            if (way is { } found)
            {
                return found;
            }
        }

        return null;
    }

    // The way when the target is within the threshold, otherwise the least estimate beyond it if there is one.
    private static ((TWeight Length, IReadOnlyList<TVertex> Path)? Way, TWeight? Next) Within<TWeighted, TVertex, TEdges, TWeight, TKey>(
        TWeighted weighted, TVertex source, TVertex target, TKey key, TWeight threshold)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : struct, INumber<TWeight>
        where TKey : struct, ISearchKey<TVertex, TWeight, TWeight>
    {
        TWeight? next = null;
        var onPath = new HashSet<TVertex>();
        var path = new Stack<(TVertex Vertex, TWeight Cost, int Tried)>([(source, TWeight.Zero, 0)]);

        while (path.TryPop(out var at))
        {
            var (current, cost, tried) = at;

            if (tried == 0)
            {
                var total = key.KeyOf(current, cost);

                // A dead end may be given the largest number there is, and then the sum runs past it.
                if (total < cost)
                {
                    continue;
                }

                if (total > threshold)
                {
                    next = next <= total ? next : total;
                    continue;
                }

                if (EqualityComparer<TVertex>.Default.Equals(current, target))
                {
                    return ((cost, [.. path.Reverse().Select(step => step.Vertex), current]), next);
                }

                onPath.Add(current);
            }

            var edges = weighted.Successors(current);

            while (tried < edges.Count && onPath.Contains(edges.Get(tried).Target))
            {
                tried++;
            }

            if (tried == edges.Count)
            {
                onPath.Remove(current);
                continue;
            }

            var (weight, to) = edges.Get(tried);

            if (TWeight.IsNegative(weight))
            {
                throw new ArgumentException("IDA* needs weights that are not negative.", nameof(weighted));
            }

            path.Push((current, cost, tried + 1));
            path.Push((to, cost + weight, 0));
        }

        return (null, next);
    }
}
