namespace DSAExperimentation.Domain.Mathematics.Topology;

// A symplectic pairing's Darboux basis e_1,f_1,...,e_n,f_n satisfies Ω(e_i,f_i)=1 with all other pairings zero.
/// <summary>The Darboux pairing law for a basis of a symplectic space.</summary>
public static class DarbouxBasis
{
    private const double Tolerance = 1e-9;

    /// <summary>Checks that the supplied 2n vectors form a symplectic Darboux basis.</summary>
    /// <typeparam name="TVector">The vector type.</typeparam>
    /// <param name="space">The symplectic space.</param>
    /// <param name="basis">The proposed basis e_1,f_1,...,e_n,f_n in that order.</param>
    /// <returns>True when the Darboux pairings hold.</returns>
    public static bool IsDarbouxBasis<TVector>(
        ISymplecticVectorSpace<TVector> space,
        IReadOnlyList<TVector> basis)
    {
        ArgumentNullException.ThrowIfNull(space);
        ArgumentNullException.ThrowIfNull(basis);

        if (basis.Count != space.Dimension)
        {
            return false;
        }

        var pairs = space.Dimension / 2;

        for (var first = 0; first < basis.Count; first++)
        {
            for (var second = 0; second < basis.Count; second++)
            {
                var expected = first % 2 == 0 && second == first + 1
                    ? 1.0
                    : first % 2 == 1 && second == first - 1 ? -1.0 : 0.0;
                var actual = space.Pair(basis[first], basis[second]);

                if (Math.Abs(actual - expected) > Tolerance)
                {
                    return false;
                }
            }
        }

        return pairs >= 0;
    }
}
