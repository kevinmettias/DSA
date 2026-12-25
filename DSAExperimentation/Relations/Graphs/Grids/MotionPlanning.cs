namespace DSAExperimentation.Relations.Graphs.Grids;

/// <summary>Configuration-space motion planning over a grid: obstacle inflation and shortest-path search.</summary>
public static class MotionPlanning
{
    /// <summary>Inflates obstacles by a square clearance radius in the configuration space.</summary>
    /// <param name="obstacles">The workspace obstacle grid [row, column].</param>
    /// <param name="clearance">The Chebyshev clearance radius; zero leaves the grid unchanged.</param>
    /// <returns>The configuration-space obstacle grid.</returns>
    public static bool[,] InflateObstacles(bool[,] obstacles, int clearance)
    {
        ArgumentNullException.ThrowIfNull(obstacles);
        ArgumentOutOfRangeException.ThrowIfNegative(clearance);
        if (clearance == 0)
        {
            return (bool[,])obstacles.Clone();
        }

        var rows = obstacles.GetLength(0);
        var columns = obstacles.GetLength(1);
        var inflated = new bool[rows, columns];

        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                if (!obstacles[row, column])
                {
                    continue;
                }

                for (var dr = -clearance; dr <= clearance; dr++)
                {
                    for (var dc = -clearance; dc <= clearance; dc++)
                    {
                        var targetRow = row + dr;
                        var targetColumn = column + dc;
                        if (targetRow >= 0 && targetRow < rows && targetColumn >= 0 && targetColumn < columns)
                        {
                            inflated[targetRow, targetColumn] = true;
                        }
                    }
                }
            }
        }

        return inflated;
    }

    /// <summary>Finds a shortest four-neighbour path through a free grid by breadth-first search.</summary>
    /// <param name="configurationSpace">The obstacle grid [row, column], true for blocked.</param>
    /// <param name="start">The start cell.</param>
    /// <param name="goal">The goal cell.</param>
    /// <returns>The path from start to goal, or null when unreachable.</returns>
    public static IReadOnlyList<(int Row, int Column)>? FindPath(
        bool[,] configurationSpace, (int Row, int Column) start, (int Row, int Column) goal)
    {
        ArgumentNullException.ThrowIfNull(configurationSpace);
        var rows = configurationSpace.GetLength(0);
        var columns = configurationSpace.GetLength(1);

        if (!Inside(start, rows, columns) || !Inside(goal, rows, columns)
            || configurationSpace[start.Row, start.Column] || configurationSpace[goal.Row, goal.Column])
        {
            return null;
        }

        var previous = new Dictionary<(int Row, int Column), (int Row, int Column)>();
        var queue = new Queue<(int Row, int Column)>();
        queue.Enqueue(start);
        previous[start] = start;

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (current == goal)
            {
                return Reconstruct(previous, start, goal);
            }

            foreach (var (dr, dc) in Neighbors)
            {
                var next = (Row: current.Row + dr, Column: current.Column + dc);
                if (Inside(next, rows, columns)
                    && !configurationSpace[next.Row, next.Column]
                    && !previous.ContainsKey(next))
                {
                    previous[next] = current;
                    queue.Enqueue(next);
                }
            }
        }

        return null;
    }

    private static readonly (int Dr, int Dc)[] Neighbors =
    [
        (-1, 0), (1, 0), (0, -1), (0, 1),
    ];

    private static bool Inside((int Row, int Column) cell, int rows, int columns) =>
        cell.Row >= 0 && cell.Row < rows && cell.Column >= 0 && cell.Column < columns;

    private static IReadOnlyList<(int Row, int Column)> Reconstruct(
        Dictionary<(int Row, int Column), (int Row, int Column)> previous,
        (int Row, int Column) start,
        (int Row, int Column) goal)
    {
        var path = new List<(int Row, int Column)>();

        for (var current = goal; ; current = previous[current])
        {
            path.Add(current);
            if (current == start)
            {
                break;
            }
        }

        path.Reverse();
        return path;
    }
}
