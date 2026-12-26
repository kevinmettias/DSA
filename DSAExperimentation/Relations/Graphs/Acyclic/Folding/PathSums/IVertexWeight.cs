namespace DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;

/// <summary>What a vertex adds to every path through it.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TValue">The value of a path.</typeparam>
public interface IVertexWeight<in TVertex, out TValue>
{
    /// <summary>The weight of one vertex.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <returns>Its weight.</returns>
    TValue Of(TVertex vertex);
}
