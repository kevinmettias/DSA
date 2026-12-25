using DSAExperimentation.DataStructures.Graphs;

namespace DSAExperimentation.Relations.Graphs;

// A weight matrix seen as weighted successors, so that a computation written for the edges of a graph can
// be run over a table of every pair. It holds the matrix and makes a row when asked, which costs nothing:
// the row is a struct over the same matrix. How many sources and targets the table has is the matrix's own
// to say, and the step is told it separately, because a graph read edge by edge cannot say it.
/// <summary>A table of weights, seen as the weighted edges leaving each source.</summary>
/// <typeparam name="TMatrix">The matrix read as edges.</typeparam>
/// <typeparam name="TValue">The weight each edge carries.</typeparam>
/// <param name="matrix">The table of weights.</param>
public readonly struct DenseWeights<TMatrix, TValue>(TMatrix matrix)
    : IWeightedSuccessors<int, MatrixRow<TMatrix, TValue>, TValue>
    where TMatrix : struct, IWeightMatrix<TValue>
{
    /// <inheritdoc/>
    public MatrixRow<TMatrix, TValue> Successors(int vertex) => new(matrix, vertex);
}
