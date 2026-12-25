using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Graphs.Grids;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Graphs.Searching;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.ShortestPaths.Grids;

// Theta*. The search goes from cell to cell as A* does, but a way remembers its last corner. When the next cell can be seen
// from that corner, the way goes there in a straight line and forgets the cells between; otherwise it turns where it is. So
// what a way is worth is more than a number, and one more edge does more than add, which is all this search changes.
//
// The path is clear and is no longer than the one from cell to cell, but it need not be the shortest: a corner is kept only
// from the best way to the cell before.
/// <summary>A short path across a board that may run at any angle.</summary>
public static class AnyAngleSearch
{
    /// <summary>Finds a path from one open cell to another.</summary>
    /// <param name="grid">The board, whose steps say which cells the search goes between.</param>
    /// <param name="start">Where the path starts.</param>
    /// <param name="target">Where it ends.</param>
    /// <returns>The path, or null when either cell is blocked or no path joins them.</returns>
    public static AnyAnglePath? Between(Grid grid, GridCell start, GridCell target)
    {
        ArgumentNullException.ThrowIfNull(grid);

        if (!grid.IsPassable(start.Row, start.Col) || !grid.IsPassable(target.Row, target.Col))
        {
            return null;
        }

        var cells = new GridVertices(grid);
        var ways = new DenseVertexMap<GridCell, Way, GridVertices>(cells);
        var toTarget = new Toward(target);
        var open = new HeapedVertices<
            GridCell, Way, double, Toward, Shorter, Heap<(GridCell Node, double Priority), ByPriorityOrder<GridCell, double>>,
            DenseVertexMap<GridCell, Way, GridVertices>, DenseVertexSet<GridCell, GridVertices>>(new(), toTarget, ways, new(cells));
        open.Offer(start, new(start, 0, 0));

        GraphSearch.Run<
            GridCell, Moves, (GridCell From, GridCell To), Way, Board, Straightened,
            HeapedVertices<
                GridCell, Way, double, Toward, Shorter, Heap<(GridCell Node, double Priority), ByPriorityOrder<GridCell, double>>,
                DenseVertexMap<GridCell, Way, GridVertices>, DenseVertexSet<GridCell, GridVertices>>,
            Toward, DiscardingVertexSink<GridCell, GridCell>>(new(grid), new(grid), ref open, ref toTarget, default);

        if (!ways.TryGetValue(target, out _))
        {
            return null;
        }

        var corners = new List<GridCell> { target };
        var length = 0.0;

        // The way to a corner may have improved after the search went on from it, so the length is that of the lines themselves.
        while (corners[^1] != start && ways.TryGetValue(corners[^1], out var way))
        {
            length += Apart(corners[^1], way.Corner);
            corners.Add(way.Corner);
        }

        corners.Reverse();
        return new(length, corners);
    }

    private static double Apart(GridCell one, GridCell other) =>
        double.Hypot(one.Row - other.Row, one.Col - other.Col);

    // A way to a cell: its last corner, the length up to that corner, and the whole length.
    private readonly record struct Way(GridCell Corner, double LengthToCorner, double Length)
    {
        public Way StraightTo(GridCell cell) => this with { Length = LengthToCorner + Apart(Corner, cell) };
    }

    private readonly struct Shorter : IHeapOrder<Way>
    {
        public static bool HasPriority(Way candidate, Way incumbent) => candidate.Length < incumbent.Length;
    }

    private readonly struct Straightened(Grid grid) : IWayExtension<Way, (GridCell From, GridCell To)>
    {
        public bool TryExtend(Way way, (GridCell From, GridCell To) edge, out Way longer)
        {
            if (LineOfSight.IsClear(grid, way.Corner, edge.To))
            {
                longer = way.StraightTo(edge.To);
                return true;
            }

            longer = new Way(edge.From, way.Length, way.Length).StraightTo(edge.To);
            return LineOfSight.IsClear(grid, edge.From, edge.To);
        }
    }

    private readonly struct Toward(GridCell target) : ISearchKey<GridCell, Way, double>, ISearchVisitor<GridCell, Way>
    {
        private readonly GridCell _target = target;

        public double KeyOf(GridCell vertex, Way value) => value.Length + Apart(vertex, _target);

        public bool Visit(GridCell vertex, Way value) => vertex != _target;
    }

    // The board as a graph whose every edge says which cells it joins.
    private readonly struct Board(Grid grid) : IWeightedSuccessors<GridCell, Moves, (GridCell From, GridCell To)>
    {
        public Moves Successors(GridCell vertex) => new(vertex, new(grid, vertex));
    }

    private readonly struct Moves(GridCell from, CellChildren cells) : IEdges<GridCell, (GridCell From, GridCell To)>
    {
        private readonly GridCell _from = from;
        private readonly CellChildren _cells = cells;

        public int Count => _cells.Count;

        public ((GridCell From, GridCell To) Data, GridCell Target) Get(int index)
        {
            var cell = _cells.Get(index);
            return ((_from, cell), cell);
        }
    }
}
