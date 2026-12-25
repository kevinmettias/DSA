namespace DSAExperimentation.Relations.Graphs;

// One array holding every weight, row after row: the pair (from, to) lies at from * TargetCount + to.
// It is the layout a matrix has when it is written out as a flat list, as the electroweak generators
// are, and the one a caller reaches for when the rows are never handled on their own. The array is read
// in place and never copied; its length must be exactly the two counts multiplied, which is checked when
// the view is made, because a list one entry short is a matrix that silently loses its last pair.
/// <summary>One array of weights, row after row, seen as a weight matrix.</summary>
/// <typeparam name="TValue">The weight each pair carries.</typeparam>
public readonly struct StridedWeights<TValue> : IWeightMatrix<TValue>
{
    private readonly TValue[] _entries;

    /// <summary>Reads one array, row after row, as a relation of the given shape.</summary>
    /// <param name="entries">The weights, read in place, row after row.</param>
    /// <param name="sourceCount">How many sources the relation has, and so how many rows.</param>
    /// <param name="targetCount">How many targets the relation has, and so how long each row is.</param>
    /// <exception cref="ArgumentNullException">The array is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Either count is negative.</exception>
    /// <exception cref="ArgumentException">The array does not hold one weight for every pair.</exception>
    public StridedWeights(TValue[] entries, int sourceCount, int targetCount)
    {
        ArgumentNullException.ThrowIfNull(entries);
        ArgumentOutOfRangeException.ThrowIfNegative(sourceCount);
        ArgumentOutOfRangeException.ThrowIfNegative(targetCount);

        if (entries.Length != sourceCount * targetCount)
        {
            throw new ArgumentException(
                $"There must be one weight for each of the {sourceCount} sources' {targetCount} targets.", nameof(entries));
        }

        (_entries, SourceCount, TargetCount) = (entries, sourceCount, targetCount);
    }

    /// <inheritdoc/>
    public int SourceCount { get; }

    /// <inheritdoc/>
    public int TargetCount { get; }

    /// <inheritdoc/>
    public TValue Weight(int from, int to) => _entries[(from * TargetCount) + to];
}
