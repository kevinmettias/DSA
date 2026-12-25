namespace DSAExperimentation.Relations.Graphs.Searching;

// UnitWeights gives every edge a semiring's One, which leaves a way as it was. Here an edge is one step more, so the sum over
// a way is its length.
/// <summary>A graph without weights as the graph whose every edge counts one step.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TChildren">The view over one vertex's successors.</typeparam>
/// <typeparam name="TSuccessors">The graph.</typeparam>
/// <param name="successors">The graph.</param>
public readonly struct CountedSteps<TVertex, TChildren, TSuccessors>(TSuccessors successors)
    : IWeightedSuccessors<TVertex, CountedStepEdges<TVertex, TChildren>, int>
    where TVertex : notnull
    where TChildren : struct, IChildren<TVertex>
    where TSuccessors : ISuccessors<TVertex, TChildren>
{
    private readonly TSuccessors _successors = successors;

    /// <inheritdoc/>
    public CountedStepEdges<TVertex, TChildren> Successors(TVertex vertex) => new(_successors.Successors(vertex));
}
