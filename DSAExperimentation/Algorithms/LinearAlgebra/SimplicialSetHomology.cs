using DSAExperimentation.Domain.Mathematics.Algebra.Homology;
using DSAExperimentation.Domain.Mathematics.Categories;
using DSAExperimentation.Domain.Mathematics.Modular;

namespace DSAExperimentation.Algorithms.LinearAlgebra;

// The alternating-face chain complex of a finite simplicial set over a residue ring: degree-n
// chains are free on the n-simplices and d_n is the alternating sum of faces. Homology and Betti
// numbers reuse U4's FiniteChainHomology/ResidueRingLinearSystem without new elimination.
/// <summary>The finite simplicial chain complex of an ISimplicialSet.</summary>
/// <typeparam name="TModulus">The coefficient modulus witness.</typeparam>
public sealed class SimplicialSetChainComplex<TModulus>(ISimplicialSet set) : IChainComplex<TModulus>
    where TModulus : struct, IModulus
{
    private readonly ISimplicialSet _set = set ?? throw new ArgumentNullException(nameof(set));

    /// <inheritdoc/>
    public int DegreeCount => _set.Degree + 1;

    /// <inheritdoc/>
    public int RankAt(int degree) => _set.Count(degree);

    /// <inheritdoc/>
    public long[][] BoundaryAt(int degree)
    {
        if (degree == 0)
        {
            return [];
        }

        var rows = RankAt(degree - 1);
        var columns = RankAt(degree);
        var modulus = TModulus.Value;
        var matrix = new long[rows][];

        for (var row = 0; row < rows; row++)
        {
            matrix[row] = new long[columns];
        }

        for (var column = 0; column < columns; column++)
        {
            for (var face = 0; face <= degree; face++)
            {
                var row = _set.Face(degree, column, face);
                var sign = face % 2 == 0 ? 1 : modulus - 1;
                matrix[row][column] = (matrix[row][column] + sign) % modulus;
            }
        }

        return matrix;
    }
}

/// <summary>Simplicial-set homology through U4's finite chain homology engine.</summary>
public static class SimplicialSetHomology
{
    /// <summary>The Betti numbers of a finite simplicial set over a prime field.</summary>
    /// <typeparam name="TModulus">The prime coefficient modulus.</typeparam>
    /// <param name="set">The finite simplicial set.</param>
    /// <returns>One Betti number per represented degree.</returns>
    public static int[] BettiNumbers<TModulus>(ISimplicialSet set)
        where TModulus : struct, IPrimeModulus =>
        FiniteChainHomology.BettiNumbers<TModulus>(new SimplicialSetChainComplex<TModulus>(set));
}
