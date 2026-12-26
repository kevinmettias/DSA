namespace DSAExperimentation.Relations.Graphs;

// A weighted relation read backwards, from its targets to its sources. For a matrix that is its transpose, and nothing is
// moved to get it: whoever needs the entries in their new places writes them down with WrittenWeights.
/// <summary>A weight matrix with its sources and targets exchanged.</summary>
/// <typeparam name="TValue">The weight each pair carries.</typeparam>
/// <typeparam name="TMatrix">How the matrix itself is held.</typeparam>
/// <param name="matrix">The matrix, read in place.</param>
public readonly struct TransposedWeights<TValue, TMatrix>(TMatrix matrix) : IWeightMatrix<TValue>
    where TMatrix : struct, IWeightMatrix<TValue>
{
    /// <inheritdoc/>
    public int SourceCount => matrix.TargetCount;

    /// <inheritdoc/>
    public int TargetCount => matrix.SourceCount;

    /// <inheritdoc/>
    public TValue Weight(int from, int to) => matrix.Weight(to, from);
}
