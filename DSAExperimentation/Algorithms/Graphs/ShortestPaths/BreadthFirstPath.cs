using DSAExperimentation.DataStructures.Graphs;

namespace DSAExperimentation.Algorithms.Graphs.ShortestPaths;

// The path itself, where BreadthFirstDistances answers how long it is. The search records the vertex that first reached
// each other one; the first to reach the target does so along a path of the fewest edges, and ShortestPath.Path reads
// that path back. Among paths of equal length it takes the one whose vertices come first in the successors' order.
/// <summary>A path of the fewest edges from a source to a target, by breadth-first search.</summary>
public static class BreadthFirstPath
{
    /// <summary>Finds a path of the fewest edges.</summary>
    /// <typeparam name="TSuccessors">The graph's adjacency.</typeparam>
    /// <typeparam name="TVertex">The vertex type.</typeparam>
    /// <typeparam name="TChildren">A vertex's successors.</typeparam>
    /// <param name="successors">The graph's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="source">The vertex the path starts at.</param>
    /// <param name="target">The vertex the path ends at.</param>
    /// <returns>The path's vertices, both ends included, or none when the target is unreachable.</returns>
    public static IReadOnlyList<TVertex> Between<TSuccessors, TVertex, TChildren>(
        TSuccessors successors, TVertex source, TVertex target)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
    {
        if (EqualityComparer<TVertex>.Default.Equals(source, target))
        {
            return [source];
        }

        var reached = new HashSet<TVertex> { source };
        var predecessors = new Dictionary<TVertex, TVertex>();
        var frontier = new Queue<TVertex>([source]);

        while (frontier.TryDequeue(out var vertex))
        {
            var children = successors.Successors(vertex);

            for (var index = 0; index < children.Count; index++)
            {
                var child = children.Get(index);

                if (!reached.Add(child))
                {
                    continue;
                }

                predecessors.Add(child, vertex);

                if (EqualityComparer<TVertex>.Default.Equals(child, target))
                {
                    return ShortestPath.Path(predecessors, source, target);
                }

                frontier.Enqueue(child);
            }
        }

        return [];
    }
}
