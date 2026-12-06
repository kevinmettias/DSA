using DSAExperimentation.Domain.Mathematics.Lattices;
using DSAExperimentation.DataStructures.Graphs.Grids;
using DSAExperimentation.Algorithms.Graphs.ShortestPaths.Grids;
using BclQueue = System.Collections.Generic.Queue<(int Row, int Col)>;
using RepoQueue = DSAExperimentation.DataStructures.Sequences.Deques.Queues.Queue<(int Row, int Col)>;

namespace DSAExperimentation.LeetCode.Solutions.ShortestPathInBinaryMatrix;

// LeetCode 1091. Shortest Path in Binary Matrix: the number of cells on the
// shortest clear path from the top-left corner to the bottom-right corner of an
// n x n binary matrix, moving in any of the 8 king directions through 0 cells
// only, or -1 when no such path exists.
//
// Every strategy is the same single-source breadth-first sweep - the answer is the
// BFS distance to the far corner, counted in cells rather than steps, so the start
// cell sits at distance 1. The first two differ only in the FIFO frontier they drain:
// the baseline uses the BCL's Queue<T>, the composed strategy uses this repo's own
// Queue<TElement>, the same frontier RottingOranges and ZeroOneMatrix use for their
// 4-directional grid sweeps. The third hands the whole search to the grid engine: a
// board whose cells are joined by the eight octilinear steps (Grid.Steps), which
// GridChildren walks as it walks the orthogonal four.
//
// A distance of 0 means "not yet reached": real distances start at 1 for the start
// cell, so the freshly allocated distance grid already reads as unvisited and needs
// no sentinel fill.
[LeetCodeQuestion("shortest-path-in-binary-matrix", LeetCodeAnswerOrder.AsWritten)]
internal static class ShortestPathInBinaryMatrixSolution
{
    // The problem's own cell encoding: 0 is clear ground, 1 is blocked.
    private const int ClearCell = 0;

    // The textbook answer: a BCL Queue<T> as the frontier and a plain rectangular
    // int grid as the distance map, generating each of the 8 candidate moves on the
    // fly from GridDirections.Octilinear, since diagonal steps are legal in this problem. Deliberately written without this repo's primitives - it is the arm the
    // composed strategy below has to justify itself against.
    public static int ShortestPathBinaryMatrixByBclQueue(int[][] grid)
    {
        if (IsEitherCornerBlocked(grid))
        {
            return LeetCodeAnswer.None;
        }

        var field = CreateSeededField(grid);
        var frontier = new BclQueue();
        frontier.Enqueue((0, 0));

        return SweepByBclQueue(field, frontier);
    }

    // Drains the BCL frontier: each cell popped either answers (it is the far corner)
    // or expands into its 8 neighbours, so the first arrival at the far corner is the
    // shortest path by cell count.
    private static int SweepByBclQueue(PathField field, BclQueue frontier)
    {
        while (frontier.Count > 0)
        {
            var cell = frontier.Dequeue();

            if (IsFarCorner(field, cell))
            {
                return field.Distance[cell.Row, cell.Col];
            }

            foreach (var direction in GridDirections.Octilinear)
            {
                if (TryRelax(field, cell, direction, out var next))
                {
                    frontier.Enqueue(next);
                }
            }
        }

        return LeetCodeAnswer.None;
    }

    // The same sweep over this repo's own Queue<TElement>, whose TryDequeue drives
    // the loop directly instead of a separate Count check plus Dequeue.
    public static int ShortestPathBinaryMatrixByQueueFrontier(int[][] grid)
    {
        if (IsEitherCornerBlocked(grid))
        {
            return LeetCodeAnswer.None;
        }

        var field = CreateSeededField(grid);
        var frontier = new RepoQueue();
        frontier.Enqueue((0, 0));

        return SweepByRepoQueue(field, frontier);
    }

    // The identical drain over this repo's queue, whose TryDequeue supplies the cell
    // as the loop condition instead of a separate Count check.
    private static int SweepByRepoQueue(PathField field, RepoQueue frontier)
    {
        while (frontier.TryDequeue(out var cell))
        {
            if (IsFarCorner(field, cell))
            {
                return field.Distance[cell.Row, cell.Col];
            }

            foreach (var direction in GridDirections.Octilinear)
            {
                if (TryRelax(field, cell, direction, out var next))
                {
                    frontier.Enqueue(next);
                }
            }
        }

        return LeetCodeAnswer.None;
    }

    // The engine's breadth-first search over a board of the clear cells joined by the eight
    // octilinear steps. It counts the steps from corner to corner, and the answer counts the
    // cells on the path, one more.
    public static int ShortestPathBinaryMatrixByGridShortestPath(int[][] grid)
    {
        if (IsEitherCornerBlocked(grid))
        {
            return LeetCodeAnswer.None;
        }

        var board = Grid.Where(GridSize.Of(grid), new ClearCells(grid), GridDirections.Octilinear);
        var farCorner = grid.Length - 1;
        var start = board.NodeAt(0, 0);
        var target = board.NodeAt(farCorner, farCorner);
        var steps = GridShortestPath.Distance<NodePerCell>(start, target);

        if (steps is not { } stepCount)
        {
            return LeetCodeAnswer.None;
        }

        return stepCount + 1;
    }

    // LeetCode guarantees a square grid, so either corner being blocked settles the
    // answer before any search starts.
    private static bool IsEitherCornerBlocked(int[][] grid)
    {
        var n = grid.Length;

        return grid[0][0] != ClearCell || grid[n - 1][n - 1] != ClearCell;
    }

    // Allocates the distance map and marks the top-left cell as reached at
    // distance 1 - the cell count of a path that is just the start cell.
    private static PathField CreateSeededField(int[][] grid)
    {
        var distance = new int[grid.Length, grid.Length];
        distance[0, 0] = 1;

        return new PathField(grid, distance);
    }

    private static bool IsFarCorner(PathField field, (int Row, int Col) cell) =>
        cell.Row == field.Size - 1 && cell.Col == field.Size - 1;

    // Computes the neighbour one step from `cell` in `direction` and, if it is in
    // bounds, clear, and not yet reached, records its distance and reports it so the
    // caller can enqueue it. The self-contained relaxation step of both sweeps.
    private static bool TryRelax(
        PathField field, (int Row, int Col) cell, GridStep direction, out (int Row, int Col) next)
    {
        var relaxed = RelaxedStepFrom(field, cell, direction);
        next = relaxed.GetValueOrDefault();

        return relaxed.HasValue;
    }

    // The relaxed neighbour itself - the cell one step on, with its distance recorded -
    // or nothing when that step is out of bounds, blocked, or already reached, which is
    // also what leaves the caller's `next` at its default.
    private static (int Row, int Col)? RelaxedStepFrom(
        PathField field, (int Row, int Col) cell, GridStep direction)
    {
        var next = (Row: cell.Row + direction.DeltaRow, Col: cell.Col + direction.DeltaCol);

        if (!IsRelaxable(field, next.Row, next.Col))
        {
            return null;
        }

        field.Distance[next.Row, next.Col] = field.Distance[cell.Row, cell.Col] + 1;

        return next;
    }

    // A neighbour only relaxes when it lies inside the grid, is clear, and no earlier
    // step has already reached it.
    private static bool IsRelaxable(PathField field, int row, int col) =>
        !IsOutsideGrid(row, col, field.Size)
        && field.Grid[row][col] == ClearCell
        && field.Distance[row, col] == 0;

    private static bool IsOutsideGrid(int row, int col, int size) =>
        row < 0 || row >= size || col < 0 || col >= size;

    // The cells a path may cross: the problem's clear ground.
    private readonly struct ClearCells(int[][] grid) : IGridCellFilter
    {
        public bool CanEnter(int row, int col) => grid[row][col] == ClearCell;
    }

    // The read-only grid and the in-place-mutated distance map both sweeps relax
    // into - bundled so TryRelax reads one board rather than two loose arrays.
    private readonly record struct PathField(int[][] Grid, int[,] Distance)
    {
        public int Size => Grid.Length;
    }
}
