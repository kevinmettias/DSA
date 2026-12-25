using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Transformations.LinearMaps.ChainComplexes;

namespace DSAExperimentation.Relations.Spaces.Complexes;

// The normalized chain complex of a finite simplicial set over a residue ring: degree-n chains are free on the
// nondegenerate n-simplices, and d_n is the alternating sum of the faces that are themselves nondegenerate. Leaving the
// degenerate simplices out does not change the homology in the degrees below the highest one represented, and in that
// one it is what makes the answer right: the chains that would bound the degenerate cycles there are not represented.
/// <summary>The normalized chain complex of a finite simplicial set.</summary>
/// <typeparam name="TModulus">The coefficient modulus witness.</typeparam>
public sealed class SimplicialSetChainComplex<TModulus> : IChainComplex<TModulus>
    where TModulus : struct, IModulus
{
    private const int Degenerate = -1;

    private readonly ISimplicialSet _set;
    private readonly int[][] _nondegenerate;
    private readonly int[][] _columns;

    /// <summary>Finds the nondegenerate simplices of a simplicial set.</summary>
    /// <param name="set">The finite simplicial set.</param>
    public SimplicialSetChainComplex(ISimplicialSet set)
    {
        ArgumentNullException.ThrowIfNull(set);
        _set = set;
        _nondegenerate = new int[set.Degree + 1][];
        _columns = new int[set.Degree + 1][];

        for (var degree = 0; degree <= set.Degree; degree++)
        {
            var degenerate = new HashSet<int>();

            for (var simplex = 0; degree > 0 && simplex < set.Count(degree - 1); simplex++)
            {
                degenerate.UnionWith(Enumerable.Range(0, degree).Select(index => set.Degeneracy(degree - 1, simplex, index)));
            }

            _nondegenerate[degree] = [.. Enumerable.Range(0, set.Count(degree)).Where(simplex => !degenerate.Contains(simplex))];
            _columns[degree] = Enumerable.Repeat(Degenerate, set.Count(degree)).ToArray();

            for (var column = 0; column < _nondegenerate[degree].Length; column++)
            {
                _columns[degree][_nondegenerate[degree][column]] = column;
            }
        }
    }

    /// <inheritdoc/>
    public int DegreeCount => _set.Degree + 1;

    /// <inheritdoc/>
    public int RankAt(int degree) => _nondegenerate[degree].Length;

    /// <inheritdoc/>
    public long[][] BoundaryAt(int degree)
    {
        if (degree == 0)
        {
            return [];
        }

        var modulus = TModulus.Value;
        var matrix = Enumerable.Range(0, RankAt(degree - 1)).Select(_ => new long[RankAt(degree)]).ToArray();

        for (var column = 0; column < RankAt(degree); column++)
        {
            for (var face = 0; face <= degree; face++)
            {
                var row = _columns[degree - 1][_set.Face(degree, _nondegenerate[degree][column], face)];

                if (row != Degenerate)
                {
                    matrix[row][column] = (matrix[row][column] + (face % 2 == 0 ? 1 : modulus - 1)) % modulus;
                }
            }
        }

        return matrix;
    }
}

/// <summary>Simplicial-set homology through the finite chain homology engine.</summary>
public static class SimplicialSetHomology
{
    /// <summary>The Betti numbers, over a prime field, of the space that the represented simplices generate.</summary>
    /// <typeparam name="TModulus">The prime coefficient modulus.</typeparam>
    /// <param name="set">
    /// The finite simplicial set. When it represents a larger one only up to a degree, as the nerve of a category does, the
    /// space is that one's skeleton of that dimension, so only the numbers below the highest degree are the larger one's.
    /// </param>
    /// <returns>One Betti number per represented degree.</returns>
    public static int[] BettiNumbers<TModulus>(ISimplicialSet set)
        where TModulus : struct, IPrimeModulus =>
        FiniteChainHomology.BettiNumbers<TModulus>(new SimplicialSetChainComplex<TModulus>(set));
}
