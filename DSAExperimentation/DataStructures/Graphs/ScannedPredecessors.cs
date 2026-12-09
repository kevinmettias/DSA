namespace DSAExperimentation.DataStructures.Graphs;

// The problem-minimal reverse relation (program S, rung 7; IPredecessors): nothing built - each question scans every
// vertex's successors for edges into the asked vertex, O(V + E) a call where the built reversals answer in O(1). What
// wins when predecessors are asked of only a vertex or two.
/// <summary>The predecessors of integer vertices, found by scanning every edge at each question.</summary>
/// <typeparam name="TSuccessors">The forward relation.</typeparam>
/// <typeparam name="TChildren">Its children view.</typeparam>
/// <param name="successors">The forward relation.</param>
/// <param name="vertexCount">The number of vertices, 0 to vertexCount - 1.</param>
public readonly struct ScannedPredecessors<TSuccessors, TChildren>(TSuccessors successors, int vertexCount) : IPredecessors<int, ListChildren<int>>
    where TSuccessors : struct, ISuccessors<int, TChildren>
    where TChildren : struct, IChildren<int>
{
    /// <inheritdoc/>
    public ListChildren<int> Predecessors(int vertex)
    {
        var sources = new List<int>();

        for (var from = 0; from < vertexCount; from++)
        {
            var children = successors.Successors(from);

            for (var child = 0; child < children.Count; child++)
            {
                if (children.Get(child) == vertex)
                {
                    sources.Add(from);
                }
            }
        }

        return new(sources);
    }
}
