using DSAExperimentation.Relations.Graphs.Grids;

namespace DSAExperimentation.Relations.Graphs.ShortestPaths.Grids;

// Lee's routing (1961) lays one wire at a time along a shortest way through what is still free. The pins of every wire
// are kept free of the others from the start, because a wire laid over a later pin would make that one impossible. The
// order still matters: an early wire can cut the board in two, and trying other orders is left to the caller.
/// <summary>Lays wires on a board one after another, none of them crossing.</summary>
public static class MazeRouting
{
    /// <summary>Routes each wire by a shortest way around the blocked cells and the wires before it.</summary>
    /// <param name="board">The board, whose open cells may carry a wire.</param>
    /// <param name="wires">The two pins of each wire, in the order in which to lay them.</param>
    /// <returns>For each wire the cells it runs over, from pin to pin; none when no way is left for it.</returns>
    /// <exception cref="ArgumentException">Two wires share a pin.</exception>
    public static IReadOnlyList<IReadOnlyList<GridCell>> Route(Grid board, IReadOnlyList<(GridCell From, GridCell To)> wires)
    {
        ArgumentNullException.ThrowIfNull(board);
        ArgumentNullException.ThrowIfNull(wires);
        var taken = new HashSet<GridCell>();

        if (wires.SelectMany(wire => new HashSet<GridCell> { wire.From, wire.To }).Any(pin => !taken.Add(pin)))
        {
            throw new ArgumentException("Two wires share a pin.", nameof(wires));
        }

        var laid = new List<IReadOnlyList<GridCell>>(wires.Count);

        foreach (var (from, to) in wires)
        {
            var route = GridShortestPath.Path(Grid.Where(board.Size, new Free(board, taken, from, to), board.Steps), from, to);
            taken.UnionWith(route);
            laid.Add(route);
        }

        return laid;
    }

    // A wire may use its own pins, which are taken for every other.
    private readonly struct Free(Grid board, HashSet<GridCell> taken, GridCell from, GridCell to) : IGridCellFilter
    {
        private readonly Grid _board = board;
        private readonly HashSet<GridCell> _taken = taken;
        private readonly GridCell _from = from;
        private readonly GridCell _to = to;

        public bool CanEnter(int row, int col)
        {
            var cell = new GridCell(row, col);
            return _board.IsPassable(cell) && (cell == _from || cell == _to || !_taken.Contains(cell));
        }
    }
}
