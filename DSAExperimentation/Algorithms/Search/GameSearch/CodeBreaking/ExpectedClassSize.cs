namespace DSAExperimentation.Algorithms.Search.GameSearch.CodeBreaking;

// A secret lies in a class with a chance in proportion to its size, so the mean number of candidates
// left is the sum of the squared sizes over the number of candidates, which is the same for every guess.
/// <summary>Irving's rule (1978): the fewest candidates left on average.</summary>
public readonly struct ExpectedClassSize : IPartitionObjective
{
    /// <inheritdoc/>
    public static double Cost(ReadOnlySpan<int> classSizes)
    {
        var squares = 0L;

        foreach (var size in classSizes)
        {
            squares += (long)size * size;
        }

        return squares;
    }
}
