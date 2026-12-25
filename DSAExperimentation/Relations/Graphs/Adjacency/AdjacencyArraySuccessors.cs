using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;

namespace DSAExperimentation.Relations.Graphs.Adjacency;

// Successors as an array of arrays (program S; the unweighted representations' list arm): one int array of targets per
// vertex, read as a whole-array slice - a pointer to each vertex's own array, then its ints in place.
/// <summary>Successors kept as one array of targets per vertex.</summary>
/// <param name="targets">Each vertex's targets.</param>
public readonly struct AdjacencyArraySuccessors(int[][] targets) : ISuccessors<int, OffsetChildren>
{
    /// <inheritdoc/>
    public OffsetChildren Successors(int vertex) => new(targets[vertex], 0, targets[vertex].Length);

    /// <summary>Builds the arrays of a vertex count and a directed edge list, each vertex's targets in edge order.</summary>
    /// <param name="vertexCount">The number of vertices, numbered from zero.</param>
    /// <param name="edges">Each edge's source and target.</param>
    /// <returns>The successors over one array per vertex.</returns>
    public static AdjacencyArraySuccessors Of(int vertexCount, IReadOnlyList<(int From, int To)> edges)
    {
        ArgumentNullException.ThrowIfNull(edges);
        var lists = Enumerable.Range(0, vertexCount).Select(_ => new List<int>()).ToArray();

        foreach (var (from, to) in edges)
        {
            lists[from].Add(to);
        }

        return new AdjacencyArraySuccessors([.. lists.Select(list => list.ToArray())]);
    }
}
