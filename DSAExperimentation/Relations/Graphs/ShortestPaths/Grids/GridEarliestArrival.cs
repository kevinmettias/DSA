using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Graphs.Grids;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Graphs.Searching;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.ShortestPaths.Grids;

// The earliest second a walker leaving `start` at second 0 can stand on `target`, moving one
// orthogonal step at a time across a grid whose every cell carries a time. What a step costs depends on the
// second it leaves at, so no fixed weight says it: the edge carries the time of the cell it enters, and
// TRule prices the move (ArrivalBy). The rest is the search that takes the earliest cell first, over an open board.
// Settling cells in nondecreasing arrival order stays correct because a rule is first-in-first-out
// over the departures the search produces (IArrivalRule's laws).
//
// There are no walls and a rule never refuses a move, so every cell is reachable and the answer is
// always a number; a start or target off the grid throws.
/// <summary>Earliest-arrival search on a grid whose moves are priced by the second they leave at.</summary>
public static class GridEarliestArrival
{
    private const string OffTheGrid = "Start and target must both be cells of the grid.";
    private const string NeverSettled = "Every cell is reachable, so the target is always settled.";

    /// <summary>Finds the earliest second a walker leaving the start at second 0 reaches the target.</summary>
    /// <param name="cellTimes">
    /// Each cell's time, which TRule reads to price a move into that cell, as rows of equal length.
    /// </param>
    /// <param name="start">The cell the walker leaves at second 0.</param>
    /// <param name="target">The cell to reach.</param>
    /// <returns>
    /// The earliest second the walker stands on the target, moving one orthogonal step at a time; 0 when
    /// start is the target.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="start"/> or <paramref name="target"/> is not a cell of the grid.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// The search runs out of cells without settling the target, which cannot happen since every cell is
    /// reachable.
    /// </exception>
    public static int Time<TRule>(int[][] cellTimes, (int Row, int Col) start, (int Row, int Col) target)
        where TRule : struct, IArrivalRule
    {
        var size = GridSize.Of(cellTimes);

        if (!size.HasCell(start.Row, start.Col) || !size.HasCell(target.Row, target.Col))
        {
            throw new ArgumentOutOfRangeException(nameof(target), OffTheGrid);
        }

        var board = new Grid(size.Rows, size.Cols);
        var cells = new GridVertices(board);
        var arrivals = new DenseVertexMap<GridCell, int, GridVertices>(cells);
        var goal = new UntilVertex<GridCell, int>(new(target.Row, target.Col));
        var open = new HeapedVertices<
            GridCell, int, int, UntilVertex<GridCell, int>, LesserNumber<int>, Heap<(GridCell Node, int Priority), ByPriorityOrder<GridCell, int>>,
            DenseVertexMap<GridCell, int, GridVertices>, DenseVertexSet<GridCell, GridVertices>>(new(), goal, arrivals, new(cells));
        open.Offer(new(start.Row, start.Col), 0);

        GraphSearch.Run<
            GridCell, EnteredCells, int, int, CellTimes, ArrivalBy<TRule>,
            HeapedVertices<
                GridCell, int, int, UntilVertex<GridCell, int>, LesserNumber<int>, Heap<(GridCell Node, int Priority), ByPriorityOrder<GridCell, int>>,
                DenseVertexMap<GridCell, int, GridVertices>, DenseVertexSet<GridCell, GridVertices>>,
            UntilVertex<GridCell, int>, DiscardingVertexSink<GridCell, GridCell>>(new(board, cellTimes), default, ref open, ref goal, default);

        return arrivals.TryGetValue(new(target.Row, target.Col), out var second)
            ? second
            : throw new InvalidOperationException(NeverSettled);
    }

    // A way worth the second it arrives, by the rule that prices a move.
    private readonly struct ArrivalBy<TRule> : IWayExtension<int, int>
        where TRule : struct, IArrivalRule
    {
        public bool TryExtend(int way, int edge, out int longer)
        {
            longer = TRule.Arrive(way, edge);
            return true;
        }
    }

    // The board as a graph whose every edge carries the time of the cell it enters.
    private readonly struct CellTimes(Grid board, int[][] cellTimes) : IWeightedSuccessors<GridCell, EnteredCells, int>
    {
        public EnteredCells Successors(GridCell vertex) => new(new(board, vertex), cellTimes);
    }

    private readonly struct EnteredCells(CellChildren cells, int[][] cellTimes) : IEdges<GridCell, int>
    {
        private readonly CellChildren _cells = cells;

        public int Count => _cells.Count;

        public (int Data, GridCell Target) Get(int index)
        {
            var cell = _cells.Get(index);
            return (cellTimes[cell.Row][cell.Col], cell);
        }
    }
}
