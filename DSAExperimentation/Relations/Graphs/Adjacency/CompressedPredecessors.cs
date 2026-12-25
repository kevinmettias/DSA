using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;

namespace DSAExperimentation.Relations.Graphs.Adjacency;

// The compressed reverse relation (program S; the dedicated arm of IPredecessors): over the integer vertices 0 to n - 1,
// every edge's source laid out in one array grouped by target, a target's run located by offsets - two passes over the
// edges to build, counting each target's predecessors and then placing them, and one array read to answer, where
// ReversedSuccessors keeps a list per vertex. The reverse of CompressedWeightedGraph's own layout, answering with the
// OffsetChildren slice every array-and-index witness returns.
/// <summary>The predecessors of integer vertices, every edge's source in one array grouped by target.</summary>
public readonly struct CompressedPredecessors : IPredecessors<int, OffsetChildren>
{
    private readonly int[] _offsets;
    private readonly int[] _sources;

    // The arrays Of builds; only Of builds them, since a constructor cannot take its type parameters.
    private CompressedPredecessors(int[] offsets, int[] sources)
    {
        _offsets = offsets;
        _sources = sources;
    }

    /// <summary>Reverses a successor relation over the vertices 0 to vertexCount - 1.</summary>
    /// <typeparam name="TSuccessors">The forward relation.</typeparam>
    /// <typeparam name="TChildren">The forward relation's children view.</typeparam>
    /// <param name="successors">The forward relation.</param>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <returns>The reverse relation.</returns>
    public static CompressedPredecessors Of<TSuccessors, TChildren>(TSuccessors successors, int vertexCount)
        where TSuccessors : struct, ISuccessors<int, TChildren>
        where TChildren : struct, IChildren<int>
    {
        var offsets = new int[vertexCount + 1];

        for (var from = 0; from < vertexCount; from++)
        {
            var children = successors.Successors(from);

            for (var child = 0; child < children.Count; child++)
            {
                offsets[children.Get(child) + 1]++;
            }
        }

        for (var vertex = 0; vertex < vertexCount; vertex++)
        {
            offsets[vertex + 1] += offsets[vertex];
        }

        return new(offsets, SourcesOf<TSuccessors, TChildren>(successors, offsets));
    }

    // Each edge's source placed at the next free slot of its target's run.
    private static int[] SourcesOf<TSuccessors, TChildren>(TSuccessors successors, int[] offsets)
        where TSuccessors : struct, ISuccessors<int, TChildren>
        where TChildren : struct, IChildren<int>
    {
        var vertexCount = offsets.Length - 1;
        var sources = new int[offsets[vertexCount]];
        int[] next = [.. offsets[..vertexCount]];

        for (var from = 0; from < vertexCount; from++)
        {
            var children = successors.Successors(from);

            for (var child = 0; child < children.Count; child++)
            {
                sources[next[children.Get(child)]++] = from;
            }
        }

        return sources;
    }

    /// <inheritdoc/>
    public OffsetChildren Predecessors(int vertex) => new(_sources, _offsets[vertex], _offsets[vertex + 1] - _offsets[vertex]);
}
