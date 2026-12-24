namespace DSAExperimentation.Algorithms.Search.GameSearch.CodeBreaking;

/// <summary>Knuth's rule (1976): the fewest candidates left in the worst case.</summary>
public readonly struct LargestClass : IPartitionObjective
{
    /// <inheritdoc/>
    public static double Cost(ReadOnlySpan<int> classSizes)
    {
        var largest = 0;

        foreach (var size in classSizes)
        {
            largest = Math.Max(largest, size);
        }

        return largest;
    }
}
