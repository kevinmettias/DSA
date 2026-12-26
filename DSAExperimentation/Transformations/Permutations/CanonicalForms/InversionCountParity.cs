namespace DSAExperimentation.Transformations.Permutations.CanonicalForms;

// The inversion theorem's strategy: the sign is minus one raised to the number of inversions, the
// pairs of points whose images disagree with the images' order. It is the independent statement the
// cycle strategy is checked against, and costs O(n^2) comparisons with no extra storage - the direct
// form to use when a caller already reads the inversion count, or to cross-check a cycle result.
/// <summary>Decides parity by counting the inversions among the images.</summary>
public readonly struct InversionCountParity : IPermutationParity
{
    /// <summary>Finds a permutation's sign from its inversion count.</summary>
    /// <param name="permutation">The permutation.</param>
    /// <returns>+1 when even, -1 when odd.</returns>
    public int Sign(Permutation permutation) =>
        CountIn(permutation.Images) % 2 == 0 ? PermutationCycles.EvenSign : PermutationCycles.OddSign;

    /// <summary>Counts the pairs that stand in the wrong order, by comparing every pair.</summary>
    /// <param name="values">The values.</param>
    /// <returns>How many exchanges of neighbours sort them.</returns>
    internal static int CountIn(ReadOnlySpan<int> values)
    {
        var inversions = 0;

        for (var first = 0; first < values.Length; first++)
        {
            for (var second = first + 1; second < values.Length; second++)
            {
                if (values[first] > values[second])
                {
                    inversions++;
                }
            }
        }

        return inversions;
    }
}
