using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;

/// <summary>One vertex where a walk may end, and no other: "the empty way" there, and "no way" everywhere else.</summary>
/// <typeparam name="TSemiring">Adds up walks, and multiplies along one.</typeparam>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TValue">The value of a walk.</typeparam>
/// <param name="end">The vertex.</param>
public readonly struct OnlyEnd<TSemiring, TVertex, TValue>(TVertex end) : IVertexWeight<TVertex, TValue>
    where TSemiring : struct, ISemiringOperations<TValue>
    where TVertex : notnull
{
    /// <inheritdoc/>
    public TValue Of(TVertex vertex) => EqualityComparer<TVertex>.Default.Equals(vertex, end) ? TSemiring.One : TSemiring.Zero;
}
