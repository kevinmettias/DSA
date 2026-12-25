namespace DSAExperimentation.Relations.Graphs.Reachability;

// The list is made once for each vertex, so the function may compute its answer as it is read.
/// <summary>A graph given by a function that lists what is one step from a vertex.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <param name="next">What is one step from a vertex.</param>
public readonly struct ListedSuccessors<TVertex>(Func<TVertex, IEnumerable<TVertex>> next)
    : ISuccessors<TVertex, ListChildren<TVertex>>
    where TVertex : notnull
{
    private readonly Func<TVertex, IEnumerable<TVertex>> _next = next;

    /// <inheritdoc/>
    public ListChildren<TVertex> Successors(TVertex vertex) => new([.. _next(vertex)]);
}
