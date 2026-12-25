namespace DSAExperimentation.Relations.Graphs.Searching;

/// <summary>A vertex's successors, each one step away.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TChildren">The view over the successors.</typeparam>
/// <param name="children">The successors.</param>
public readonly struct CountedStepEdges<TVertex, TChildren>(TChildren children) : IEdges<TVertex, int>
    where TChildren : struct, IChildren<TVertex>
{
    private const int OneStep = 1;

    private readonly TChildren _children = children;

    /// <inheritdoc/>
    public int Count => _children.Count;

    /// <inheritdoc/>
    public (int Data, TVertex Target) Get(int index) => (OneStep, _children.Get(index));
}
