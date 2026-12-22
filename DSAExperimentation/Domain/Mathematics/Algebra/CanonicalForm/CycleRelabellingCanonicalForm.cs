using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Domain.Mathematics.Algebra.CanonicalForm;

// The relabelling strategy: decompose the permutation into cycles, order them by length and then by
// their smallest point, and relabel the points in that order - the first cycle's points 0, 1, ...,
// the next cycle's next, and so on. Two conjugates have the same multiset of cycle lengths, so the
// relabelled images depend only on the lengths and the representatives agree.
/// <summary>Relabels the points cycle by cycle, in a canonical cycle order.</summary>
public readonly struct CycleRelabellingCanonicalForm : IPermutationCanonicalForm
{
    /// <summary>Finds the representative by relabelling the input's cycles.</summary>
    /// <param name="permutation">The permutation.</param>
    /// <returns>The canonical permutation, conjugate-equivalent to the input.</returns>
    public Permutation Canonical(Permutation permutation)
    {
        var cycles = PermutationCycles.Of(permutation)
            .OrderBy(cycle => cycle.Length)
            .ThenBy(cycle => cycle[0]);
        var images = new int[permutation.Degree];
        var nextLabel = 0;

        foreach (var cycle in cycles)
        {
            var start = nextLabel;

            for (var offset = 0; offset < cycle.Length; offset++)
            {
                images[start + offset] = start + ((offset + 1) % cycle.Length);
            }

            nextLabel += cycle.Length;
        }

        return Permutation.FromImages(images);
    }
}
