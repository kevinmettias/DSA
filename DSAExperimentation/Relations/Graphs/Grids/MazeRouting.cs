namespace DSAExperimentation.Relations.Graphs.Grids;

/// <summary>Lee's maze routing as breadth-first shortest-path search on a grid.</summary>
public static class MazeRouting
{
    /// <summary>Routes a grid path avoiding blocked cells.</summary>
    /// <param name="blocked">The routing grid, true for blocked cells.</param>
    /// <param name="start">The source cell.</param>
    /// <param name="goal">The target cell.</param>
    /// <returns>A shortest path, or null when unroutable.</returns>
    public static IReadOnlyList<(int Row, int Column)>? Route(
        bool[,] blocked, (int Row, int Column) start, (int Row, int Column) goal) =>
        MotionPlanning.FindPath(blocked, start, goal);
}
