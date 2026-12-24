using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

namespace DSAExperimentation.Algorithms.Graphs.Paths;

// The algebraic path problem: given each direct edge's value in a matrix (Zero where there is no edge,
// One on the diagonal), find for every pair the Add over all paths of the Multiply along each path.
// Floyd-Warshall solves it for every semiring with idempotent Add at once: refine the matrix through each candidate
// intermediate vertex k, cell (i, j) taking Add(cell, Multiply(i->k, k->j)). Over min-plus that is
// shortest paths (AllPairsShortestPaths runs on this), over max-min the widest paths, over or-and
// reachability.
//
// The constraint asks for idempotent Add because a path can be met more than once: with sums, the empty path
// from a vertex to itself would count twice. The matrix must also have no cycle that improves a path -
// Add(One, c) is One for every cycle value c - which holds for max-min and or-and always and for min-plus
// when no cycle is negative (a negative cycle leaves a negative diagonal behind, which AllPairsShortestPaths
// checks). A row whose (i, k) cell
// is Zero is skipped: Zero annihilates Multiply and is Add's identity, so the row could not change.
/// <summary>Closes a matrix of edge values over a semiring: every pair's best path value, by Floyd-Warshall.</summary>
public static class AlgebraicPathClosure
{
    private const string NotSquareMessage = "The matrix must be square: one row and one column per vertex.";

    /// <summary>Refines a matrix of direct edge values in place into every pair's best path value.</summary>
    /// <param name="matrix">
    /// A square matrix: each cell the value of the direct edge from its row's vertex to its column's (<c>Zero</c>
    /// when there is none) and <c>One</c> on the diagonal; on return, each cell the best value over all paths. No
    /// cycle may improve a path: adding its value to <c>One</c> must give <c>One</c>.
    /// </param>
    /// <exception cref="ArgumentException"><paramref name="matrix"/> is not square.</exception>
    public static void Close<TSemiring, Element>(Element[,] matrix)
        where TSemiring : struct, IIdempotentSemiring<Element>
    {
        var count = matrix.GetLength(0);

        if (matrix.GetLength(1) != count)
        {
            throw new ArgumentException(NotSquareMessage, nameof(matrix));
        }

        for (var k = 0; k < count; k++)
        {
            for (var i = 0; i < count; i++)
            {
                var throughK = matrix[i, k];

                if (EqualityComparer<Element>.Default.Equals(throughK, TSemiring.Zero))
                {
                    continue;
                }

                for (var j = 0; j < count; j++)
                {
                    matrix[i, j] = TSemiring.Add(matrix[i, j], TSemiring.Multiply(throughK, matrix[k, j]));
                }
            }
        }
    }
}
