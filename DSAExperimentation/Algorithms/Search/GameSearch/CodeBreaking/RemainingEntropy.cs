namespace DSAExperimentation.Algorithms.Search.GameSearch.CodeBreaking;

// The answer's entropy is log2 N less the mean of log2 n over the secrets, n the size of a secret's
// class, so the most informative guess leaves the least of that mean; dividing by N changes no choice.
// The sizes are added up in order of size, so two splits into the same sizes cost exactly the same and a
// tie stays a tie.
/// <summary>Neuwirth's rule (1982): the most information gained from the answer.</summary>
public readonly struct RemainingEntropy : IPartitionObjective
{
    /// <inheritdoc/>
    public static double Cost(ReadOnlySpan<int> classSizes)
    {
        var sorted = classSizes.ToArray();
        Array.Sort(sorted);
        var remaining = 0.0;

        foreach (var size in sorted)
        {
            remaining += size > 1 ? size * Math.Log2(size) : 0;
        }

        return remaining;
    }
}
