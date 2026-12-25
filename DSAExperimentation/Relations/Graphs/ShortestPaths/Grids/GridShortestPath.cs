using DSAExperimentation.Relations.Graphs.Grids;

namespace DSAExperimentation.Relations.Graphs.ShortestPaths.Grids;

// BreadthFirstDistances.To fixed to the grid's node, topology and children: one target's distance,
// from a breadth-first search that stops at the target rather than mapping the whole board. Its
// value-vertex form fixes the same call to the board's GridCell and dense GridVertices, so the walk
// keeps no node per cell and its visited set is a bool array keyed by the cell's own rank.
/// <summary>Counts the fewest moves along a grid's steps between two of its cells, routing around its walls.</summary>
public static class GridShortestPath
{
    /// <summary>Counts the fewest moves along the grid's steps, each onto a passable cell, from one cell to another.</summary>
    /// <typeparam name="TNodes">Which node the search is handed for each cell it reaches.</typeparam>
    /// <param name="start">The cell the path begins on.</param>
    /// <param name="target">The cell the path ends on, in the same grid as <paramref name="start"/>.</param>
    /// <returns>
    /// The number of moves, 0 when the two cells are the same, or <c>null</c> when no path reaches <paramref
    /// name="target"/>.
    /// </returns>
    public static int? Distance<TNodes>(GridNode start, GridNode target)
        where TNodes : struct, IGridNodeSource
        => BreadthFirstDistances.To<GridNode, GridTopology<TNodes>, GridChildren<TNodes>>(start, target);

    // The board's value-vertex specialization: the same search over GridCell and GridVertices, forwarded
    // to the universe To. A start the board's universe does not rank - a wall or an off-board cell - is
    // answered without entering the guard, which cannot be entered at rank -1: 0 when it is also the
    // target, null otherwise. A starting cell that is open is searched exactly as the node form searches it.
    /// <summary>Counts the fewest moves along the grid's steps, each onto a passable cell, between two cell coordinates.</summary>
    /// <param name="grid">The board both cells are on.</param>
    /// <param name="start">The cell the path begins on.</param>
    /// <param name="target">The cell the path ends on.</param>
    /// <returns>
    /// The number of moves, 0 when the two cells are the same, or <c>null</c> when no path reaches <paramref
    /// name="target"/> or <paramref name="start"/> is not an open cell of the board.
    /// </returns>
    public static int? Distance(Grid grid, GridCell start, GridCell target)
    {
        var vertices = new GridVertices(grid);

        if (vertices.IndexOf(start) < 0)
        {
            return start == target ? 0 : null;
        }

        return BreadthFirstDistances.To<GridSuccessors, GridVertices, GridCell, CellChildren>(
            new GridSuccessors(grid), vertices, start, target);
    }

    /// <summary>Finds a way of the fewest moves along the grid's steps between two cells.</summary>
    /// <param name="grid">The board both cells are on.</param>
    /// <param name="start">The cell the path begins on.</param>
    /// <param name="target">The cell the path ends on.</param>
    /// <returns>The cells from start to target, or none when no path leads there over open cells.</returns>
    public static IReadOnlyList<GridCell> Path(Grid grid, GridCell start, GridCell target)
    {
        ArgumentNullException.ThrowIfNull(grid);

        return grid.IsPassable(start)
            ? BreadthFirstPath.Between<GridSuccessors, GridCell, CellChildren>(new GridSuccessors(grid), start, target)
            : [];
    }
}
