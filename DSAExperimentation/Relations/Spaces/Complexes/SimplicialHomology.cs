using System.Numerics;
using DSAExperimentation.Operations.Modules;
using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Transformations.LinearMaps.ChainComplexes;

namespace DSAExperimentation.Relations.Spaces.Complexes;

// Adapter from a finite simplicial complex to U4's IChainComplex: degree-d basis vectors are the
// (d+1)-vertex faces, and the boundary column of a simplex omits each vertex in turn with the
// alternating sign (-1)^i modulo the coefficient modulus. SimplicialHomology reuses U4's
// FiniteChainHomology to compute orders and Betti numbers without reimplementing elimination.
/// <summary>A finite simplicial chain complex over a residue or prime ring.</summary>
/// <typeparam name="TModulus">The coefficient modulus witness.</typeparam>
public sealed class SimplicialChainComplex<TModulus> : IChainComplex<TModulus>
    where TModulus : struct, IModulus
{
    private readonly int[][][] _facesByDegree;

    /// <summary>Builds the chain complex of a finite simplicial complex.</summary>
    /// <param name="complex">The simplicial complex.</param>
    public SimplicialChainComplex(ISimplicialComplex complex)
    {
        ArgumentNullException.ThrowIfNull(complex);
        var dimension = complex.Faces.Count == 0 ? -1 : complex.Faces.Max(face => face.Length) - 1;
        DegreeCount = Math.Max(0, dimension + 1);
        _facesByDegree = new int[DegreeCount][][];

        for (var degree = 0; degree < DegreeCount; degree++)
        {
            _facesByDegree[degree] = [.. complex.Faces.Where(face => face.Length == degree + 1)];
        }
    }

    /// <inheritdoc/>
    public int DegreeCount { get; }

    /// <inheritdoc/>
    public int RankAt(int degree) => _facesByDegree[degree].Length;

    /// <inheritdoc/>
    public long[][] BoundaryAt(int degree)
    {
        var columns = RankAt(degree);

        if (degree == 0 || columns == 0)
        {
            return [];
        }

        return
        [
            .. SimplicialHomology.SignedBoundary(_facesByDegree[degree - 1], _facesByDegree[degree])
                .Select(row => row.Select(sign => sign < 0 ? TModulus.Value - 1 : sign).ToArray()),
        ];
    }
}

/// <summary>Simplicial homology via U4's finite chain homology engine.</summary>
public static class SimplicialHomology
{
    /// <summary>The Betti numbers of a finite simplicial complex over a prime field.</summary>
    /// <typeparam name="TModulus">The prime coefficient modulus.</typeparam>
    /// <param name="complex">The simplicial complex.</param>
    /// <returns>One Betti number per degree.</returns>
    public static int[] BettiNumbers<TModulus>(ISimplicialComplex complex)
        where TModulus : struct, IPrimeModulus =>
        FiniteChainHomology.BettiNumbers<TModulus>(new SimplicialChainComplex<TModulus>(complex));

    // In degree d the group is what the boundary sends to 0, modulo the boundaries of the faces one dimension up. Nothing
    // outside the first part has a multiple in it, so it is as if all d-faces were generators and those boundaries the
    // relations, less one free part for each dimension that the boundary out of degree d reaches.
    /// <summary>The homology groups with whole coefficients, from which those with any others follow.</summary>
    /// <param name="complex">The simplicial complex.</param>
    /// <returns>One group per degree.</returns>
    public static AbelianInvariants[] IntegerGroups(ISimplicialComplex complex)
    {
        ArgumentNullException.ThrowIfNull(complex);
        var degrees = complex.Faces.Count == 0 ? 0 : complex.Faces.Max(face => face.Length);
        int[][][] faces = [.. Enumerable.Range(1, degrees + 1).Select(size => complex.Faces.Where(face => face.Length == size).ToArray())];
        AbelianInvariants[] quotients =
        [
            .. Enumerable.Range(0, degrees).Select(degree =>
            {
                var boundary = SignedBoundary(faces[degree], faces[degree + 1]);
                return AbelianInvariants.OfRelations(
                    [.. Enumerable.Range(0, faces[degree + 1].Length).Select(column => boundary.Select(row => (BigInteger)row[column]).ToArray())],
                    faces[degree].Length);
            }),
        ];

        // The boundary into degree d - 1 has as many independent columns as its quotient has fewer free parts than faces.
        return
        [
            .. quotients.Select((quotient, degree) => degree == 0
                ? quotient
                : quotient with { Rank = quotient.Rank - (faces[degree - 1].Length - quotients[degree - 1].Rank) }),
        ];
    }

    /// <summary>What each face of one dimension contributes to the boundary of each face of the next.</summary>
    /// <param name="faces">The faces, which give the rows.</param>
    /// <param name="cofaces">The faces with one more vertex, which give the columns; their own faces are among the others.</param>
    /// <returns>1 or -1 where leaving out an even or odd vertex of the column's face gives the row's, and otherwise 0.</returns>
    internal static long[][] SignedBoundary(int[][] faces, int[][] cofaces)
    {
        var rows = faces.Index().ToDictionary(entry => string.Join(",", entry.Item), entry => entry.Index, StringComparer.Ordinal);
        long[][] matrix = [.. faces.Select(_ => new long[cofaces.Length])];

        for (var column = 0; column < cofaces.Length; column++)
        {
            for (var omitted = 0; omitted < cofaces[column].Length; omitted++)
            {
                var face = cofaces[column].Where((_, place) => place != omitted);
                matrix[rows[string.Join(",", face)]][column] = omitted % 2 == 0 ? 1 : -1;
            }
        }

        return matrix;
    }
}
