using DSAExperimentation.Algorithms.Sequences.Searching;

namespace DSAExperimentation.LeetCode.Solutions.SearchA2DMatrixII;

// LeetCode 240. Search a 2D Matrix II: each row is independently sorted
// ascending (unlike LC 74, rows are not chained end-to-start), so the whole
// matrix is not one sorted run and per-row binary search is the strongest
// generic-primitive composition available. The staircase walk is the
// specialized O(rows+cols) corner search this problem is famous for - it
// beats per-row binary search asymptotically, the same lesson FloydWarshall
// teaches in the shortest-path cluster: a general primitive is not always
// the asymptotically optimal tool.
[LeetCodeQuestion("search-a-2d-matrix-ii", LeetCodeAnswerOrder.AsWritten, Promise = typeof(SearchA2DMatrixIIPromise))]
internal static class SearchA2DMatrixIISolution
{
    // The textbook baseline: check every cell. Deliberately written without
    // this repo's primitives - it is the arm the other two strategies
    // justify themselves against.
    public static bool HasTargetByFullScan(int[][] matrix, int target)
    {
        foreach (var row in matrix)
        {
            foreach (var value in row)
            {
                if (value == target)
                {
                    return true;
                }
            }
        }

        return false;
    }

    // Each row is independently sorted ascending, so this repo's own
    // BinarySearch.Find over each row's array finds a target
    // within one row in O(log cols) - O(rows * log cols) overall.
    public static bool HasTargetByPerRowBinarySearch(int[][] matrix, int target)
    {
        foreach (var row in matrix)
        {
            if (BinarySearch.Find(row, target) is not null)
            {
                return true;
            }
        }

        return false;
    }

    // The specialized O(rows+cols) corner walk: start at the top-right
    // corner, step left when the current value is too big (eliminating that
    // column - everything below it in this column is even bigger), step
    // down when it's too small (eliminating that row).
    [StrategyRoles(StrategyRole.Interview)]
    public static bool HasTargetByStaircaseSearch(int[][] matrix, int target)
    {
        if (matrix.Length == 0)
        {
            return false;
        }

        var row = 0;
        var col = matrix[0].Length - 1;

        while (row < matrix.Length && col >= 0)
        {
            var current = matrix[row][col];

            if (current == target)
            {
                return true;
            }

            (row, col) = StepFromCorner(row, col, current, target);
        }

        return false;
    }

    // The stepping rule at the corner: a value above the target eliminates its column, since
    // everything below it in that column is even bigger, and one below eliminates its row, so
    // each step retires a whole row or column and neither pointer ever backtracks.
    private static (int Row, int Col) StepFromCorner(int row, int col, int current, int target)
    {
        if (current > target)
        {
            return (row, col - 1);
        }

        return (row + 1, col);
    }
}
