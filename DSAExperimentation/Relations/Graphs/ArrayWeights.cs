namespace DSAExperimentation.Relations.Graphs;

// A two-dimensional array read as a weight matrix, as ListEdges reads a list as one vertex's edges. The
// array is read in place and never copied, so a caller that keeps changing it sees its changes through
// this value. Its two dimensions are the sources and the targets, in that order, so a rectangular array
// is a relation between two sets of different sizes.
/// <summary>A two-dimensional array of weights, seen as a weight matrix.</summary>
/// <typeparam name="TValue">The weight each pair carries.</typeparam>
/// <param name="table">The array, read in place, whose dimensions give the source and target counts.</param>
public readonly struct ArrayWeights<TValue>(TValue[,] table) : IWeightMatrix<TValue>
{
    /// <inheritdoc/>
    public int SourceCount => table.GetLength(0);

    /// <inheritdoc/>
    public int TargetCount => table.GetLength(1);

    /// <inheritdoc/>
    public TValue Weight(int from, int to) => table[from, to];
}
