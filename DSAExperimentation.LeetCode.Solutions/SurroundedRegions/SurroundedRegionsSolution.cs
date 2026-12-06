using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Properties;
using DSAExperimentation.DataStructures.Graphs.Grids;
using DSAExperimentation.Algorithms.Graphs.Reducing;
using DSAExperimentation.Algorithms.Graphs.Traversal.DepthFirst;

namespace DSAExperimentation.LeetCode.Solutions.SurroundedRegions;

// LeetCode 130. Surrounded Regions: flip every 'O' region that has no path
// to the border into 'X', in place.
//
// A region survives exactly when it is reachable from a border cell, so the
// puzzle inverts into "mark everything reachable from the border, then flip
// whatever wasn't marked" - one flood fill per border cell (most of which are
// no-ops on cells already 'X' or already marked) instead of a flood fill
// starting from every interior region.
//
// Three arms share that inversion and that flip: the depth-first search below, which
// walks each border region with this repo's DepthFirstTraversal over GridTopology; the
// breadth-first search above it, which drains an explicit Queue; and the value-vertex
// search, which roots the same border walks over GridCell through GridSuccessors and
// GridVertices. They write the same marker to the same cells and then share one capture
// pass, so the boards they leave are identical.
[LeetCodeQuestion("surrounded-regions", LeetCodeAnswerOrder.AsWritten, AnswersInPlace = true)]
internal static class SurroundedRegionsSolution
{
    private const char Open = 'O';
    private const char Captured = 'X';
    private const char BorderConnected = '#';

    // The explicit-queue counterpart to the depth-first capture below: the same border
    // marking and the same in-place flip, but each border start drains a Queue in FIFO
    // order instead of recursing, so a large region cannot deepen the call stack. It
    // marks the same cells with the same BorderConnected marker, so every arm must
    // leave the board identical.
    public static void SolveByBorderBreadthFirstSearch(char[][] board)
    {
        var rows = board.Length;
        var cols = board[0].Length;
        MarkBorderReachableBreadthFirst(board, rows, cols);
        CaptureUnmarked(board, rows, cols);
    }

    // The board's 'O's become a Grid, and each border 'O' roots one DepthFirstTraversal
    // walk over GridTopology. The walks share one visited set, so a region two border
    // cells reach is walked once, and the hook marks every cell a walk enters.
    public static void SolveByBorderDepthFirstSearch(char[][] board)
    {
        var rows = board.Length;
        var cols = board[0].Length;
        MarkBorderReachable(board, rows, cols);
        CaptureUnmarked(board, rows, cols);
    }

    // Border-reachable cells are left Open; every other cell becomes Captured, which
    // also turns the temporary marker back into an 'O'. The arms differ only in how
    // they mark, so this shared pass is the same for all of them.
    private static void CaptureUnmarked(char[][] board, int rows, int cols)
    {
        for (var r = 0; r < rows; r++)
        {
            for (var c = 0; c < cols; c++)
            {
                var survives = board[r][c] == BorderConnected;
                board[r][c] = survives ? Open : Captured;
            }
        }
    }

    // Every border cell is a way into a surviving region, so walking outward from
    // each of them marks exactly the 'O' cells that reach the border - the
    // complement of what the flip above captures.
    private static void MarkBorderReachable(char[][] board, int rows, int cols)
    {
        var walk = new BorderWalk(Grid.Where(new GridSize(rows, cols), new OpenCell(board)), new BorderConnectedMarker(board));

        for (var r = 0; r < rows; r++)
        {
            walk.From(r, 0);
            walk.From(r, cols - 1);
        }

        for (var c = 0; c < cols; c++)
        {
            walk.From(0, c);
            walk.From(rows - 1, c);
        }
    }

    // The value-vertex arm: the same border marking and the same shared capture pass, but each
    // border 'O' roots a walk over GridCell through GridSuccessors' adjacency and GridVertices'
    // dense universe, so no GridNode is made per step and the walks' shared visited set is the
    // dense guard's bool array. GraphFromAll walks every border root through one guard, and the
    // algebra marks each cell the walks enter on the board, exactly as the reference marker does.
    public static void SolveByCellVertices(char[][] board)
    {
        var rows = board.Length;
        var cols = board[0].Length;
        MarkBorderReachableByCells(board, rows, cols);
        CaptureUnmarked(board, rows, cols);
    }

    private static void MarkBorderReachableByCells(char[][] board, int rows, int cols)
    {
        var open = Grid.Where(new GridSize(rows, cols), new OpenCell(board));
        var roots = BorderCells(open, rows, cols);

        Reduce.GraphFromAll<
            GridSuccessors, GridVertices, GridCell, CellChildren, NaturalChildOrder<GridCell, CellChildren>, CellChildren,
            DepthFirstReduceOrder<GridCell>, BorderConnectedCells, char[][]>(
            new GridSuccessors(open), new GridVertices(open), roots, board);
    }

    // Every border cell the board's `O`s make passable, each a root of the walks. A corner is named
    // twice, and the dense guard starts it once.
    private static IEnumerable<GridCell> BorderCells(Grid open, int rows, int cols)
    {
        for (var r = 0; r < rows; r++)
        {
            if (open.IsPassable(r, 0))
            {
                yield return new GridCell(r, 0);
            }

            if (open.IsPassable(r, cols - 1))
            {
                yield return new GridCell(r, cols - 1);
            }
        }

        for (var c = 0; c < cols; c++)
        {
            if (open.IsPassable(0, c))
            {
                yield return new GridCell(0, c);
            }

            if (open.IsPassable(rows - 1, c))
            {
                yield return new GridCell(rows - 1, c);
            }
        }
    }

    // Writes the BorderConnected marker to the board as the walk enters each cell. The board is the
    // state it travels in, since a reduce algebra's members are static.
    private readonly struct BorderConnectedCells : IReduceAlgebra<GridCell, char[][]>
    {
        public static char[][] Seed => [];

        public static char[][] Enter(char[][] board, GridCell cell, int depth)
        {
            board[cell.Row][cell.Col] = BorderConnected;

            return board;
        }
    }

    // The cells a border region is made of.
    private readonly struct OpenCell(char[][] board) : IGridCellFilter
    {
        private readonly char[][] _board = board;

        public bool CanEnter(int row, int col) => _board[row][col] == Open;
    }

    // The breadth-first twin of MarkBorderReachable: the same walk over every border
    // cell, but each entry point drains a queue rather than recursing.
    private static void MarkBorderReachableBreadthFirst(char[][] board, int rows, int cols)
    {
        for (var r = 0; r < rows; r++)
        {
            MarkBorderConnectedBreadthFirst(board, (r, 0), rows, cols);
            MarkBorderConnectedBreadthFirst(board, (r, cols - 1), rows, cols);
        }

        for (var c = 0; c < cols; c++)
        {
            MarkBorderConnectedBreadthFirst(board, (0, c), rows, cols);
            MarkBorderConnectedBreadthFirst(board, (rows - 1, c), rows, cols);
        }
    }

    // Marks a start and everything reachable from it through un-marked 'O' cells,
    // claiming each such cell before it is queued so the frontier never carries a cell
    // twice. A start that is not an un-marked 'O' has nothing new behind it.
    private static void MarkBorderConnectedBreadthFirst(
        char[][] board, (int Row, int Col) start, int rows, int cols)
    {
        if (board[start.Row][start.Col] != Open)
        {
            return;
        }

        var frontier = new Queue<(int Row, int Col)>();
        board[start.Row][start.Col] = BorderConnected;
        frontier.Enqueue(start);

        while (frontier.Count > 0)
        {
            foreach (var neighbor in OpenNeighbors(board, frontier.Dequeue(), rows, cols))
            {
                board[neighbor.Row][neighbor.Col] = BorderConnected;
                frontier.Enqueue(neighbor);
            }
        }
    }

    // The four orthogonal neighbours of a cell that are still un-marked 'O's.
    private static IEnumerable<(int Row, int Col)> OpenNeighbors(
        char[][] board, (int Row, int Col) cell, int rows, int cols)
    {
        (int Row, int Col)[] next = [(cell.Row + 1, cell.Col), (cell.Row - 1, cell.Col), (cell.Row, cell.Col + 1), (cell.Row, cell.Col - 1)];

        foreach (var n in next)
        {
            if (IsInsideGrid(n.Row, n.Col, rows, cols) && board[n.Row][n.Col] == Open)
            {
                yield return n;
            }
        }
    }

    // Both coordinates have to land inside the board for a neighbour to be worth
    // visiting at all.
    private static bool IsInsideGrid(int row, int col, int rows, int cols) =>
        row >= 0 && row < rows && col >= 0 && col < cols;

    // The border walks' shared state: the open cells as a Grid, the one visited set every
    // walk adds to, and the hook that marks what they reach. A border cell that is not
    // open, or that an earlier walk already reached, starts nothing.
    private sealed class BorderWalk(Grid open, BorderConnectedMarker marker)
    {
        private readonly Grid _open = open;
        private readonly BorderConnectedMarker _marker = marker;
        private readonly HashSet<GridNode> _visited = [];

        public void From(int row, int col)
        {
            if (_open.IsPassable(row, col))
            {
                DepthFirstTraversal.WalkGraph<GridNode, GridTopology<NodePerStep>, GridChildren<NodePerStep>, BorderConnectedMarker, HashVertexSet<GridNode>>(
                    new GridNode(row, col, _open), _marker, new HashVertexSet<GridNode>(_visited));
            }
        }
    }

    // Marks each cell a border walk enters on the board itself, so the shared capture
    // pass reads the same BorderConnected marker the breadth-first arm writes.
    private readonly struct BorderConnectedMarker(char[][] board) : IDepthFirstHooks<GridNode>
    {
        private readonly char[][] _board = board;

        public void Enter(GridNode node, int depth) => _board[node.Row][node.Col] = BorderConnected;

        public void Exit(GridNode node, int depth)
        {
        }
    }
}
