using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

// A finite group of permutations acts on the vectors indexed by the points it permutes, and that representation splits
// into one part per irreducible. The operator (dim V / |G|) sum over g of chi(g) g, for the character chi of the
// irreducible V, projects onto V's part: it is idempotent, it commutes with the group, and the operators of all the
// irreducibles add up to the identity. The character must be real, which is the case where chi(g) is chi of g's inverse.
/// <summary>Projects a vector onto one irreducible part of a permutation representation.</summary>
public static class CharacterProjection
{
    private const string NoElements = "A group has at least its identity.";

    /// <summary>Applies the projection operator of an irreducible character.</summary>
    /// <param name="group">Every element of the group, each once.</param>
    /// <param name="character">The irreducible's real character; its value at the identity is the dimension.</param>
    /// <param name="vector">The vector, one coordinate per point the group permutes.</param>
    /// <returns>The vector's part in the irreducible's isotypic component.</returns>
    /// <exception cref="ArgumentException">
    /// The group is empty, or an element's degree is not the vector's length.
    /// </exception>
    public static double[] Project(IReadOnlyList<Permutation> group, Func<Permutation, int> character, IReadOnlyList<double> vector)
    {
        ArgumentNullException.ThrowIfNull(group);
        ArgumentNullException.ThrowIfNull(character);
        ArgumentNullException.ThrowIfNull(vector);

        if (group.Count == 0)
        {
            throw new ArgumentException(NoElements, nameof(group));
        }

        double[] coordinates = [.. vector];
        var scale = (double)character(Permutation.Identity(coordinates.Length)) / group.Count;
        var projected = new double[coordinates.Length];

        foreach (var element in group)
        {
            var weight = scale * character(element);
            var moved = element.Apply<double>(coordinates);

            for (var point = 0; point < projected.Length; point++)
            {
                projected[point] += weight * moved[point];
            }
        }

        return projected;
    }
}
