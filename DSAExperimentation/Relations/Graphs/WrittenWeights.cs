namespace DSAExperimentation.Relations.Graphs;

// A weight matrix may be a rule, such as TensorWeights, or a view over something kept elsewhere. These write its entries
// down, in the three ways the library holds a table: in two dimensions, as rows, and row after row in one array.
/// <summary>Writes a weight matrix out as a table of its own.</summary>
public static class WrittenWeights
{
    /// <summary>Writes a matrix out in two dimensions.</summary>
    /// <typeparam name="TValue">The weights.</typeparam>
    /// <typeparam name="TMatrix">The matrix.</typeparam>
    /// <param name="matrix">The matrix.</param>
    /// <returns>A new array with a row for each source.</returns>
    public static TValue[,] AsTable<TValue, TMatrix>(TMatrix matrix)
        where TMatrix : struct, IWeightMatrix<TValue>
    {
        var table = new TValue[matrix.SourceCount, matrix.TargetCount];

        for (var from = 0; from < matrix.SourceCount; from++)
        {
            for (var to = 0; to < matrix.TargetCount; to++)
            {
                table[from, to] = matrix.Weight(from, to);
            }
        }

        return table;
    }

    /// <summary>Writes a matrix out as rows.</summary>
    /// <typeparam name="TValue">The weights.</typeparam>
    /// <typeparam name="TMatrix">The matrix.</typeparam>
    /// <param name="matrix">The matrix.</param>
    /// <returns>A new array for each source.</returns>
    public static TValue[][] AsRows<TValue, TMatrix>(TMatrix matrix)
        where TMatrix : struct, IWeightMatrix<TValue> =>
        [.. Enumerable.Range(0, matrix.SourceCount).Select(from => RowOf<TValue, TMatrix>(matrix, from))];

    /// <summary>Writes a matrix out row after row.</summary>
    /// <typeparam name="TValue">The weights.</typeparam>
    /// <typeparam name="TMatrix">The matrix.</typeparam>
    /// <param name="matrix">The matrix.</param>
    /// <returns>One new array.</returns>
    public static TValue[] AsRowMajor<TValue, TMatrix>(TMatrix matrix)
        where TMatrix : struct, IWeightMatrix<TValue> =>
        [.. Enumerable.Range(0, matrix.SourceCount).SelectMany(from => RowOf<TValue, TMatrix>(matrix, from))];

    private static TValue[] RowOf<TValue, TMatrix>(TMatrix matrix, int from)
        where TMatrix : struct, IWeightMatrix<TValue> =>
        [.. Enumerable.Range(0, matrix.TargetCount).Select(to => matrix.Weight(from, to))];
}
