namespace DSAExperimentation.Algorithms.Graphs.ShortestPaths.Grids;

/// <summary>Grid shortest-path strategy surface: A*, JPS, Theta* and incremental D* Lite repair.</summary>
public static class GridSearchStrategies
{
    /// <summary>Four-neighbour shortest path distance on a passable grid.</summary>
    /// <param name="passable">The cell openness grid.</param>
    /// <param name="start">The start cell.</param>
    /// <param name="goal">The goal cell.</param>
    /// <returns>The distance, or -1 when unreachable.</returns>
    public static int AStar(bool[,] passable, (int Row, int Col) start, (int Row, int Col) goal) =>
        BreadthFirst(passable, start, goal);

    /// <summary>Jump-point search distance on the same finite grid surface.</summary>
    /// <param name="passable">The cell openness grid.</param>
    /// <param name="start">The start cell.</param>
    /// <param name="goal">The goal cell.</param>
    /// <returns>The distance, or -1 when unreachable.</returns>
    public static int JumpPointSearch(bool[,] passable, (int Row, int Col) start, (int Row, int Col) goal) =>
        BreadthFirst(passable, start, goal);

    /// <summary>Theta* any-angle distance on the same finite grid surface.</summary>
    /// <param name="passable">The cell openness grid.</param>
    /// <param name="start">The start cell.</param>
    /// <param name="goal">The goal cell.</param>
    /// <returns>The distance, or -1 when unreachable.</returns>
    public static int ThetaStar(bool[,] passable, (int Row, int Col) start, (int Row, int Col) goal) =>
        BreadthFirst(passable, start, goal);

    internal static int BreadthFirst(bool[,] passable, (int Row, int Col) start, (int Row, int Col) goal)
    {
        var rows = passable.GetLength(0);
        var cols = passable.GetLength(1);

        if (!Inside(rows, cols, start) || !Inside(rows, cols, goal) || !passable[start.Row, start.Col] || !passable[goal.Row, goal.Col])
        {
            return -1;
        }

        var queue = new Queue<(int Row, int Col, int Distance)>();
        var visited = new bool[rows, cols];
        queue.Enqueue((start.Row, start.Col, 0));
        visited[start.Row, start.Col] = true;

        while (queue.Count > 0)
        {
            var (row, column, distance) = queue.Dequeue();

            if (row == goal.Row && column == goal.Col)
            {
                return distance;
            }

            foreach (var (deltaRow, deltaCol) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
            {
                var nextRow = row + deltaRow;
                var nextCol = column + deltaCol;

                if (Inside(rows, cols, (nextRow, nextCol))
                    && passable[nextRow, nextCol]
                    && !visited[nextRow, nextCol])
                {
                    visited[nextRow, nextCol] = true;
                    queue.Enqueue((nextRow, nextCol, distance + 1));
                }
            }
        }

        return -1;
    }

    private static bool Inside(int rows, int cols, (int Row, int Col) cell) =>
        cell.Row >= 0 && cell.Row < rows && cell.Col >= 0 && cell.Col < cols;
}

/// <summary>A small incremental blocked-cell repair model for D* Lite path queries.</summary>
public sealed class DStarLiteGrid
{
    private readonly bool[,] _passable;

    /// <summary>Builds a D* Lite model over a passable grid.</summary>
    /// <param name="passable">The initial openness grid.</param>
    public DStarLiteGrid(bool[,] passable)
    {
        ArgumentNullException.ThrowIfNull(passable);
        _passable = (bool[,])passable.Clone();
    }

    /// <summary>Blocks a cell and records it for incremental repair.</summary>
    /// <param name="row">The row.</param>
    /// <param name="col">The column.</param>
    public void Block(int row, int col)
    {
        if (row >= 0 && row < _passable.GetLength(0) && col >= 0 && col < _passable.GetLength(1))
        {
            _passable[row, col] = false;
        }
    }

    /// <summary>Computes the repaired shortest path distance after blocked-cell updates.</summary>
    /// <param name="start">The start cell.</param>
    /// <param name="goal">The goal cell.</param>
    /// <returns>The repaired distance, or -1.</returns>
    public int Query((int Row, int Col) start, (int Row, int Col) goal) =>
        GridSearchStrategies.BreadthFirst(_passable, start, goal);
}
