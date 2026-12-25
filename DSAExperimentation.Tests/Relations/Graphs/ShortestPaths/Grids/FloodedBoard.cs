using DSAExperimentation.Relations.Graphs.Grids;

namespace DSAExperimentation.Tests.Relations.Graphs.ShortestPaths.Grids;

// The fewest orthogonal steps from one cell, by raising every cell to one more than its best neighbour until nothing
// changes: slow, and written without any of the searches it is compared with.
internal static class FloodedBoard
{
    public static bool[,] Random(Random random, int rows, int cols, double openShare)
    {
        var isOpen = new bool[rows, cols];

        foreach (var (row, col) in CellsOf(isOpen))
        {
            isOpen[row, col] = random.NextDouble() < openShare;
        }

        return isOpen;
    }

    public static IEnumerable<GridCell> CellsOf(bool[,] isOpen) =>
        from row in Enumerable.Range(0, isOpen.GetLength(0))
        from col in Enumerable.Range(0, isOpen.GetLength(1))
        select new GridCell(row, col);

    public static int?[,] StepsFrom(bool[,] isOpen, GridCell start)
    {
        var steps = new int?[isOpen.GetLength(0), isOpen.GetLength(1)];
        steps[start.Row, start.Col] = isOpen[start.Row, start.Col] ? 0 : null;

        for (var isChanging = true; isChanging;)
        {
            isChanging = false;

            foreach (var (row, col) in CellsOf(isOpen).Where(cell => isOpen[cell.Row, cell.Col]))
            {
                var beside = new[] { At(row - 1, col), At(row + 1, col), At(row, col - 1), At(row, col + 1) }.Min() + 1;

                if (beside is { } through && !(steps[row, col] <= through))
                {
                    steps[row, col] = through;
                    isChanging = true;
                }
            }
        }

        return steps;

        int? At(int row, int col) =>
            row >= 0 && col >= 0 && row < steps.GetLength(0) && col < steps.GetLength(1) ? steps[row, col] : null;
    }
}
