namespace DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;

/// <summary>The same weight for every vertex. With a weight of one step, the length of a path is its number of vertices.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TValue">The value of a path.</typeparam>
/// <param name="weight">The weight.</param>
public readonly struct EqualWeight<TVertex, TValue>(TValue weight) : IVertexWeight<TVertex, TValue>
{
    /// <inheritdoc/>
    public TValue Of(TVertex vertex) => weight;
}
