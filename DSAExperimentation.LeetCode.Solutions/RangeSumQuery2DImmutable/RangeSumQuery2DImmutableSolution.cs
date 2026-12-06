using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.DataStructures.Sequences.Aggregates;

namespace DSAExperimentation.LeetCode.Solutions.RangeSumQuery2DImmutable;

// LeetCode 304. Range Sum Query 2D - Immutable: given an immutable matrix, answer repeated
// SumRegion(row1, col1, row2, col2) queries; LeetCode requires SumRegion in O(1).
//
// This is a design problem - LeetCode's own shape is a stateful object (a constructor plus a
// SumRegion operation), not a single return value - the same shape MinStackSolution and
// LRUCacheSolution use for their own design problems. Three strategies, by how much SumRegion
// pays: the baseline rescans every cell of the region; the row Fenwick trees - one of this repo's
// own FenwickTree<int, Addition<int>> per row, the move RangeFenwickTree.cs makes with two -
// pay O(log cols) per covered row, which is the right shape only if the matrix could change
// (LC 308); and this repo's MatrixPrefixSums answers in four lookups, the O(1) LeetCode asks for,
// because the matrix never changes. Each strategy is a factory taking LeetCode's constructor input, the
// object the catalog harness replays LeetCode's call scripts on (ARCHITECTURE 17.13); C's matrixRowSize and
// matrixColSize, which the snapshot lists beside the matrix, are never passed by a script.
[LeetCodeQuestion("range-sum-query-2d-immutable", LeetCodeAnswerOrder.AsWritten)]
internal static class RangeSumQuery2DImmutableSolution
{
    // The textbook baseline this composition has to justify itself against: no preprocessing at
    // all, just an O(rows*cols) scan of the raw matrix per SumRegion call.
    public static INumMatrix CreateByBruteForceCellScan(int[][] matrix) => new BruteForceCellScanMatrix(matrix);

    // One FenwickTree per row, built once so each SumRegion call afterward walks only the covered
    // rows and does an O(log cols) query per row.
    public static INumMatrix CreateByRowFenwickTree(int[][] matrix) => new RowFenwickTreeMatrix(matrix);

    // The O(1) answer LeetCode asks for: a table of every top-left rectangle's sum, built once, so a
    // region is its bottom-right rectangle minus the two strips beside it plus the corner they both
    // removed.
    public static INumMatrix CreateByPrefixSums(int[][] matrix) => new PrefixSumMatrix(matrix);

    // The matrix as given; every query sums every cell of its region.
    private sealed class BruteForceCellScanMatrix(int[][] matrix) : INumMatrix
    {
        public int SumRegion(int row1, int col1, int row2, int col2)
        {
            var total = 0;

            for (var row = row1; row <= row2; row++)
            {
                for (var col = col1; col <= col2; col++)
                {
                    total += matrix[row][col];
                }
            }

            return total;
        }
    }

    // A Fenwick tree per row, built once; every query asks each covered row's tree.
    private sealed class RowFenwickTreeMatrix : INumMatrix
    {
        private readonly FenwickTree<int, Addition<int>>[] _rows;

        public RowFenwickTreeMatrix(int[][] matrix) =>
            _rows = matrix.Select(row => new FenwickTree<int, Addition<int>>(row)).ToArray();

        public int SumRegion(int row1, int col1, int row2, int col2)
        {
            var total = 0;

            for (var row = row1; row <= row2; row++)
            {
                total += _rows[row].Query(col1, col2);
            }

            return total;
        }
    }

    // MatrixPrefixSums holds the table. LeetCode's bounds keep every sum under 200 * 200 * 10^4, inside an int.
    private sealed class PrefixSumMatrix(int[][] matrix) : INumMatrix
    {
        private readonly MatrixPrefixSums<int, Addition<int>> _sums = new(matrix);

        public int SumRegion(int row1, int col1, int row2, int col2) => _sums.Query(row1, col1, row2, col2);
    }
}
