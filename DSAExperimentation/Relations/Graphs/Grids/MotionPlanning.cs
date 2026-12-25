using System.Collections.Immutable;
using DSAExperimentation.Relations.Spaces.Lattices;

namespace DSAExperimentation.Relations.Graphs.Grids;

// A body that keeps some clearance around itself moves among obstacles as a point moves among obstacles grown by that
// clearance. So planning a motion is two steps: grow the obstacles here, and look for a way over what is left with any
// search of a board, such as GridShortestPath, A* or ThetaStar.
/// <summary>The board on which a body with a clearance moves as a point.</summary>
public static class MotionPlanning
{
    /// <summary>Finds where the middle of a body may be.</summary>
    /// <param name="obstacles">The obstacles by row and column.</param>
    /// <param name="clearance">How many cells the body needs free on every side, corners included.</param>
    /// <returns>The board whose open cells are at least that far from every obstacle.</returns>
    public static Grid FreeSpace(bool[,] obstacles, int clearance)
    {
        ArgumentNullException.ThrowIfNull(obstacles);
        ArgumentOutOfRangeException.ThrowIfNegative(clearance);
        var workspace = new GridSize(obstacles.GetLength(0), obstacles.GetLength(1));
        return Grid.Where(workspace, new KeepsClear(obstacles, workspace, GridDirections.WithinChebyshev(clearance)));
    }

    private readonly struct KeepsClear(bool[,] obstacles, GridSize workspace, ImmutableArray<GridStep> reach) : IGridCellFilter
    {
        private readonly bool[,] _obstacles = obstacles;
        private readonly GridSize _workspace = workspace;
        private readonly ImmutableArray<GridStep> _reach = reach;

        public bool CanEnter(int row, int col)
        {
            var middle = new GridCell(row, col);
            var isClear = !_obstacles[row, col];

            foreach (var step in _reach)
            {
                var cell = middle + step;
                isClear &= !_workspace.HasCell(cell) || !_obstacles[cell.Row, cell.Col];
            }

            return isClear;
        }
    }
}
