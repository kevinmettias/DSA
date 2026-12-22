using DSAExperimentation.Domain.Mathematics.Geometry;

namespace DSAExperimentation.Algorithms.Geometry;

// Finite geometry law checks: a symplectic pairing's Darboux basis e_1,f_1,...,e_n,f_n satisfies
// Ω(e_i,f_i)=1, all other pairings zero, and a finite incidence structure is a projective plane when
// every two distinct points share exactly one line and every two distinct lines share exactly one point.
/// <summary>Verification of Darboux bases and projective-plane incidence axioms.</summary>
public static class GeometryVerification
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

    /// <summary>Checks the projective plane incidence axioms on a finite structure.</summary>
    /// <typeparam name="TPoint">The point type.</typeparam>
    /// <typeparam name="TLine">The line type.</typeparam>
    /// <param name="structure">The incidence structure.</param>
    /// <returns>True when every point pair and line pair meets uniquely.</returns>
    public static bool IsProjectivePlane<TPoint, TLine>(IIncidenceStructure<TPoint, TLine> structure)
    {
        ArgumentNullException.ThrowIfNull(structure);

        for (var first = 0; first < structure.Points.Count; first++)
        {
            for (var second = first + 1; second < structure.Points.Count; second++)
            {
                var commonLines = 0;

                foreach (var line in structure.Lines)
                {
                    if (structure.IsIncident(structure.Points[first], line)
                        && structure.IsIncident(structure.Points[second], line))
                    {
                        commonLines++;
                    }
                }

                if (commonLines != 1)
                {
                    return false;
                }
            }
        }

        for (var first = 0; first < structure.Lines.Count; first++)
        {
            for (var second = first + 1; second < structure.Lines.Count; second++)
            {
                var commonPoints = 0;

                foreach (var point in structure.Points)
                {
                    if (structure.IsIncident(point, structure.Lines[first])
                        && structure.IsIncident(point, structure.Lines[second]))
                    {
                        commonPoints++;
                    }
                }

                if (commonPoints != 1)
                {
                    return false;
                }
            }
        }

        return true;
    }
}
