using DSAExperimentation.DataStructures.Graphs;

namespace DSAExperimentation.Relations.Graphs;

// One row of a weight matrix seen as the edges leaving its source: an edge to every target, in target
// order, each asked of the matrix as it is read. A row is as many edges as there are targets however few
// of them the algebra counts, which is what makes the dense reading cost one question per pair.
/// <summary>One source's row of a weight matrix, as an edge to every target.</summary>
/// <typeparam name="TMatrix">The matrix the row is read from.</typeparam>
/// <typeparam name="TValue">The weight each edge carries.</typeparam>
/// <param name="matrix">The matrix holding the row.</param>
/// <param name="from">The source whose row this is.</param>
public readonly struct MatrixRow<TMatrix, TValue>(TMatrix matrix, int from) : IEdges<int, TValue>
    where TMatrix : struct, IWeightMatrix<TValue>
{
    /// <inheritdoc/>
    public int Count => matrix.TargetCount;

    /// <inheritdoc/>
    public (TValue Data, int Target) Get(int index) => (matrix.Weight(from, index), index);
}
