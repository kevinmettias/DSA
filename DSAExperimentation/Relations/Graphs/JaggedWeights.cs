namespace DSAExperimentation.Relations.Graphs;

// An array of rows read as a weight matrix, which is how most of the repository's matrices are written
// down: TValue[][] rather than TValue[,]. Two things a jagged array cannot say are settled here once
// instead of by whatever reads the rows. An array with no rows cannot say how wide it is, so the number
// of targets is given rather than read from the first row; and an array with rows of different lengths
// is not a matrix at all, so every row is measured against that number when the view is made. The rows
// are read in place and never copied.
/// <summary>An array of rows of weights, each as long as the relation has targets, seen as a weight matrix.</summary>
/// <typeparam name="TValue">The weight each pair carries.</typeparam>
public readonly struct JaggedWeights<TValue> : IWeightMatrix<TValue>
{
    private readonly TValue[][] _rows;

    /// <summary>Reads an array of rows as a relation with the given number of targets.</summary>
    /// <param name="rows">The rows, read in place, one per source.</param>
    /// <param name="targetCount">How many targets the relation has, and so how long every row is.</param>
    /// <exception cref="ArgumentNullException">The array is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The target count is negative.</exception>
    /// <exception cref="ArgumentException">A row is null or holds a different number of weights.</exception>
    public JaggedWeights(TValue[][] rows, int targetCount)
    {
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentOutOfRangeException.ThrowIfNegative(targetCount);

        for (var row = 0; row < rows.Length; row++)
        {
            if (rows[row] is not { } entries || entries.Length != targetCount)
            {
                throw new ArgumentException($"Row {row} must hold {targetCount} weights, one for each target.", nameof(rows));
            }
        }

        (_rows, TargetCount) = (rows, targetCount);
    }

    /// <inheritdoc/>
    public int SourceCount => _rows.Length;

    /// <inheritdoc/>
    public int TargetCount { get; }

    /// <inheritdoc/>
    public TValue Weight(int from, int to) => _rows[from][to];
}
