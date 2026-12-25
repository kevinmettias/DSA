using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
using DSAExperimentation.Relations.Graphs;

namespace DSAExperimentation.Algorithms.Matrices.Maps;

// Compressed rows, as CompressedSuccessors keeps a graph: the entries that are not 0 laid end to end, row
// after row, with where each row starts. An application reads each entry once: it is one weighted step
// read backwards over the kept entries as the edges of a relation from the rows to the columns
// (WeightedStep, Program Y proof B), so the matrix pays for the entries it keeps and not for its shape.
// The rows are presented through two views of their own rather than through CompressedWeightedGraph,
// which is square and would refuse a column the matrix has no row for.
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
        MapShape.Require(Rows, Columns, vector, image);
        WeightedStep.Back<PlusTimes<double>, double, KeptEntries, KeptRows>(new(this), vector, image);
    }

    // One row's kept entries as weighted edges, read in place from the runs. The run is found once, when
    // the row is asked for, so reading an entry is two array reads and nothing else.
    private readonly struct KeptEntries(double[] values, int[] columns, int start, int count) : IEdges<int, double>
    {
        public int Count => count;

        public (double Data, int Target) Get(int index) => (values[start + index], columns[start + index]);
    }

    private readonly struct KeptRows(SparseMatrix matrix) : IWeightedSuccessors<int, KeptEntries, double>
    {
        public KeptEntries Successors(int row) =>
            new(matrix._values, matrix._columns, matrix._starts[row], matrix._starts[row + 1] - matrix._starts[row]);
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
