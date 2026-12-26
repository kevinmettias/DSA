namespace DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;

/// <summary>A vertex that is a number weighs what it is.</summary>
/// <typeparam name="TValue">The number type.</typeparam>
public readonly struct OwnValue<TValue> : IVertexWeight<TValue, TValue>
{
    /// <inheritdoc/>
    public TValue Of(TValue vertex) => vertex;
}
