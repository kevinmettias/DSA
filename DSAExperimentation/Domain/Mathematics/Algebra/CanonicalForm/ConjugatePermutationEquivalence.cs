using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Domain.Mathematics.Algebra.CanonicalForm;

// The coarser relation: two permutations are equivalent when one is a relabelling of the other's
// points. The complete invariant is the cycle type - how many cycles of each length the permutation
// has, fixed points counted - so relabelling (1 2) gives (3 4) and no relabelling changes the type.
// It is the relation a puzzle's "same arrangement up to symmetry" asks, where the exact functions
// differ but the shape does not.
/// <summary>Equivalence of permutations up to relabelling the points, decided by cycle type.</summary>
public readonly struct ConjugatePermutationEquivalence : IPermutationEquivalence
{
    /// <summary>Tells whether the two permutations have the same cycle type.</summary>
    /// <param name="left">One permutation.</param>
    /// <param name="right">The other permutation.</param>
    /// <returns>true when the counts of cycles of each length agree; false otherwise.</returns>
    public bool AreEquivalent(Permutation left, Permutation right) =>
        CycleType(left).AsSpan().SequenceEqual(CycleType(right));

    // One count per cycle length, from 1 through the degree: a permutation's conjugacy class is
    // exactly these counts, so two permutations are conjugate iff the counts agree point for point.
    private static int[] CycleType(Permutation permutation)
    {
        var counts = new int[permutation.Degree + 1];

        foreach (var cycle in PermutationCycles.Of(permutation))
        {
            counts[cycle.Length]++;
        }

        return counts;
    }
}
