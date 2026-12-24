namespace DSAExperimentation.Algorithms.Matrices.Maps;

// Compressed rows, as CompressedSuccessors keeps a graph: the entries that are not 0 laid end to end, row
// after row, with where each row starts. An application reads each entry once.
/// <summary>A matrix of which only the entries that are not 0 are kept.</summary>
public sealed class SparseMatrix : ILinearMap
{
    private readonly int[] _starts;
    private readonly int[] _columns;
    private readonly double[] _values;

    /// <inheritdoc/>
    public int Rows => _starts.Length - 1;

    /// <inheritdoc/>
    public int Columns { get; }

    /// <summary>How many entries are kept.</summary>
    public int EntryCount => _values.Length;

    private SparseMatrix(int columnCount, int[] starts, int[] columns, double[] values) =>
        (Columns, _starts, _columns, _values) = (columnCount, starts, columns, values);

    /// <summary>Builds a matrix from its entries, in any order; entries at one place are added up.</summary>
    /// <param name="rows">The number of rows.</param>
    /// <param name="columns">The number of columns.</param>
    /// <param name="entries">The entries that are not 0.</param>
    /// <returns>The matrix.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An entry lies outside the matrix.</exception>
    public static SparseMatrix Of(int rows, int columns, IEnumerable<(int Row, int Column, double Value)> entries)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(rows);
        ArgumentOutOfRangeException.ThrowIfNegative(columns);
        ArgumentNullException.ThrowIfNull(entries);
        var kept = entries
            .GroupBy(entry => (entry.Row, entry.Column), entry => entry.Value)
            .Select(place => (place.Key.Row, place.Key.Column, Value: place.Sum()))
            .Where(entry => entry.Value != 0)
            .OrderBy(entry => entry.Row)
            .ThenBy(entry => entry.Column)
            .ToArray();
        var starts = new int[rows + 1];

        foreach (var (row, column, _) in kept)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)row, (uint)rows, nameof(entries));
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)column, (uint)columns, nameof(entries));
            starts[row + 1]++;
        }

        for (var row = 0; row < rows; row++)
        {
            starts[row + 1] += starts[row];
        }

        return new(columns, starts, [.. kept.Select(entry => entry.Column)], [.. kept.Select(entry => entry.Value)]);
    }

    /// <inheritdoc/>
    public void Apply(ReadOnlySpan<double> vector, Span<double> image)
    {
        for (var row = 0; row < Rows; row++)
        {
            var sum = 0.0;

            for (var index = _starts[row]; index < _starts[row + 1]; index++)
            {
                sum += _values[index] * vector[_columns[index]];
            }

            image[row] = sum;
        }
    }

    /// <summary>Reads the diagonal.</summary>
    /// <returns>As many entries as the shorter side, 0 where none is kept.</returns>
    public double[] Diagonal()
    {
        var diagonal = new double[Math.Min(Rows, Columns)];

        for (var row = 0; row < diagonal.Length; row++)
        {
            var index = Array.BinarySearch(_columns, _starts[row], _starts[row + 1] - _starts[row], row);
            diagonal[row] = index >= 0 ? _values[index] : 0;
        }

        return diagonal;
    }
}
