using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;

namespace DSAExperimentation.Relations.Graphs.Adjacency;

// Successors compressed into two arrays (program S; the dedicated arm of the unweighted representations, the CSR form):
// every vertex's targets laid end to end in one array and each vertex's start in another, so a vertex's successors are
// a slice found by two reads - what knowing the graph will not change buys, against the arrays that each vertex owns.
/// <summary>Successors laid end to end in one array, each vertex's run found by its offset.</summary>
/// <param name="offsets">Where each vertex's run begins, with one more entry for the end of the last.</param>
/// <param name="targets">Every vertex's targets, run after run.</param>
public readonly struct CompressedSuccessors(int[] offsets, int[] targets) : ISuccessors<int, OffsetChildren>
{
    /// <inheritdoc/>
    public OffsetChildren Successors(int vertex) => new(targets, offsets[vertex], offsets[vertex + 1] - offsets[vertex]);

    /// <summary>Builds the runs of a vertex count and a directed edge list by counting, each run in edge order.</summary>
    /// <param name="vertexCount">The number of vertices, numbered from zero.</param>
    /// <param name="edges">Each edge's source and target.</param>
    /// <returns>The compressed successors.</returns>
    public static CompressedSuccessors Of(int vertexCount, IReadOnlyList<(int From, int To)> edges)
    {
        ArgumentNullException.ThrowIfNull(edges);
        var offsets = new int[vertexCount + 1];

        foreach (var (from, _) in edges)
        {
            offsets[from + 1]++;
        }

        for (var vertex = 0; vertex < vertexCount; vertex++)
        {
            offsets[vertex + 1] += offsets[vertex];
        }

        var next = offsets[..vertexCount];
        var targets = new int[edges.Count];

        foreach (var (from, to) in edges)
        {
            targets[next[from]++] = to;
        }

        return new CompressedSuccessors(offsets, targets);
    }
}
