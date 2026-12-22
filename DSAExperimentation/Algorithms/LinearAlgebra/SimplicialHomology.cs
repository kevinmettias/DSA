using DSAExperimentation.Domain.Mathematics.Algebra.Homology;
using DSAExperimentation.Domain.Mathematics.Modular;

namespace DSAExperimentation.Algorithms.LinearAlgebra;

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
    private readonly Dictionary<string, int>[] _indicesByDegree;

    /// <summary>Builds the chain complex of a finite simplicial complex.</summary>
    /// <param name="complex">The simplicial complex.</param>
    public SimplicialChainComplex(ISimplicialComplex complex)
    {
        ArgumentNullException.ThrowIfNull(complex);
        var dimension = complex.Faces.Count == 0 ? -1 : complex.Faces.Max(face => face.Length) - 1;
        DegreeCount = Math.Max(0, dimension + 1);
        _facesByDegree = new int[DegreeCount][][];
        _indicesByDegree = new Dictionary<string, int>[DegreeCount];

        for (var degree = 0; degree < DegreeCount; degree++)
        {
            var faces = complex.Faces.Where(face => face.Length == degree + 1).ToArray();
            _facesByDegree[degree] = faces;
            _indicesByDegree[degree] = new Dictionary<string, int>(StringComparer.Ordinal);

            for (var index = 0; index < faces.Length; index++)
            {
                _indicesByDegree[degree][Key(faces[index])] = index;
            }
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

        var rows = RankAt(degree - 1);
        var modulus = TModulus.Value;
        var matrix = new long[rows][];

        for (var row = 0; row < rows; row++)
        {
            matrix[row] = new long[columns];
        }

        for (var column = 0; column < columns; column++)
        {
            var face = _facesByDegree[degree][column];

            for (var omitted = 0; omitted < face.Length; omitted++)
            {
                var boundaryFace = new int[face.Length - 1];
                var write = 0;

                for (var vertex = 0; vertex < face.Length; vertex++)
                {
                    if (vertex != omitted)
                    {
                        boundaryFace[write++] = face[vertex];
                    }
                }

                var row = _indicesByDegree[degree - 1][Key(boundaryFace)];
                var sign = omitted % 2 == 0 ? 1 : modulus - 1;
                matrix[row][column] = (matrix[row][column] + sign) % modulus;
            }
        }

        return matrix;
    }

    private static string Key(IEnumerable<int> face) => string.Join(",", face);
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
}
