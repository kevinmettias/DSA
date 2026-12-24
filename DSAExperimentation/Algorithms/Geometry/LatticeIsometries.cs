using DSAExperimentation.Domain.Mathematics.Algebra.Modules;
using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Algorithms.Geometry;

// Two bases give the same lattice, turned or mirrored, when one lattice holds vectors with the other
// basis's lengths and products. The search sends the basis vectors one at a time to a vector of the right
// length that has the right products with those already sent, so a wrong start is dropped at once (Plesken
// and Souvignier, 1997, without their further invariants). When the two lattices are one, the maps found are
// its symmetries about a point, a finite group.
/// <summary>Finds the maps of one lattice onto another that keep every length and angle.</summary>
public static class LatticeIsometries
{
    /// <summary>Finds the maps from one lattice onto another, one at a time.</summary>
    /// <param name="source">The products of the first lattice's basis vectors, at most eight.</param>
    /// <param name="target">The products of the second's, as many.</param>
    /// <returns>Each map by where it sends the first basis, in coordinates of the second; none when the lattices differ.</returns>
    public static IEnumerable<int[][]> Between(long[,] source, long[,] target)
    {
        ArgumentOutOfRangeException.ThrowIfNotEqual(target.GetLength(0), source.GetLength(0));

        var lengths = Enumerable.Range(0, source.GetLength(0)).Select(index => source[index, index]).ToArray();
        var byLength = lengths.Distinct().ToDictionary(length => length, length => ShortVectors.OfSquaredLength(target, length));

        // Every map found has the same determinant but for its sign, and one that is not a unit sends the
        // lattice onto a part of the other.
        return Extend(source, target, [.. lengths.Select(length => byLength[length])], new int[lengths.Length][], 0)
            .TakeWhile(map => Math.Abs(CountingComplexity.Determinant(map)) == 1);
    }

    /// <summary>Counts a lattice's symmetries about a point, the inversion always among them.</summary>
    /// <param name="gram">The products of its basis vectors.</param>
    /// <returns>The order of its symmetry group: 48 for the cubic lattice.</returns>
    public static int SymmetryCount(long[,] gram) => Between(gram, gram).Count();

    private static IEnumerable<int[][]> Extend(long[,] source, long[,] target, List<int[]>[] candidates, int[][] images, int next)
    {
        if (next == images.Length)
        {
            yield return [.. images];
            yield break;
        }

        foreach (var candidate in candidates[next])
        {
            var agrees = Enumerable.Range(0, next).All(sent => GramMatrix.Product(target, images[sent], candidate) == source[sent, next]);

            if (!agrees)
            {
                continue;
            }

            images[next] = candidate;

            foreach (var map in Extend(source, target, candidates, images, next + 1))
            {
                yield return map;
            }
        }
    }
}
