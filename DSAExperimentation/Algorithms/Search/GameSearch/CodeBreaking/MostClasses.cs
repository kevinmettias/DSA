namespace DSAExperimentation.Algorithms.Search.GameSearch.CodeBreaking;

/// <summary>Kooi's rule (2005): the most different answers.</summary>
public readonly struct MostClasses : IPartitionObjective
{
    /// <inheritdoc/>
    public static double Cost(ReadOnlySpan<int> classSizes)
    {
        var classes = 0;

        foreach (var size in classSizes)
        {
            classes += size > 0 ? 1 : 0;
        }

        return -classes;
    }
}
