using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Graphs.Grids;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Graphs.Searching;
using DSAExperimentation.Relations.Orders.PriorityQueues;
using DSAExperimentation.Relations.Spaces.Lattices;

namespace DSAExperimentation.Relations.Graphs.ShortestPaths.Grids;

// A* over the straight runs of the board (JumpPoints) in place of its single steps. The search is the same one; the graph
// has fewer vertices, and finding its edges costs a scan of the board.
/// <summary>The fewest steps between two cells, found over straight runs.</summary>
public static class JumpPointSearch
{
    private const string OtherStepsMessage = "Jump points are those of a board whose cells are joined by the four orthogonal steps.";

    /// <summary>Finds the fewest orthogonal steps from one open cell to another.</summary>
    /// <param name="grid">The board.</param>
    /// <param name="start">Where the path starts.</param>
    /// <param name="target">Where it ends.</param>
    /// <returns>The number of steps, or null when either cell is blocked or no path joins them.</returns>
    /// <exception cref="ArgumentException">The board's cells are joined by other steps.</exception>
    public static int? Distance(Grid grid, GridCell start, GridCell target)
    {
        ArgumentNullException.ThrowIfNull(grid);

        if (!grid.Steps.AsSpan().SequenceEqual(GridDirections.Orthogonal.AsSpan()))
        {
            throw new ArgumentException(OtherStepsMessage, nameof(grid));
        }

        if (!grid.IsPassable(start.Row, start.Col) || !grid.IsPassable(target.Row, target.Col))
        {
            return null;
        }

        var arrival = new Arrival(target);
        var open = new HeapedVertices<
            ArrivedCell, int, int, Arrival, LesserNumber<int>, Heap<(ArrivedCell Node, int Priority), ByPriorityOrder<ArrivedCell, int>>,
            HashVertexMap<ArrivedCell, int>, HashVertexSet<ArrivedCell>>(new(), arrival, new(), new());
        open.Offer(new(start, By: null), 0);

        GraphSearch.Run<
            ArrivedCell, ListEdges<ArrivedCell, int>, int, int, JumpPoints, WeightSum<int>,
            HeapedVertices<
                ArrivedCell, int, int, Arrival, LesserNumber<int>, Heap<(ArrivedCell Node, int Priority), ByPriorityOrder<ArrivedCell, int>>,
                HashVertexMap<ArrivedCell, int>, HashVertexSet<ArrivedCell>>,
            Arrival, DiscardingVertexSink<ArrivedCell, ArrivedCell>>(new(grid, target), default, ref open, ref arrival, default);

        return arrival.Steps;
    }

    // Orders a cell by the steps to it and the steps an empty board would still ask for, and ends at the target, by
    // whichever step it is entered.
    private struct Arrival(GridCell target) : ISearchKey<ArrivedCell, int, int>, ISearchVisitor<ArrivedCell, int>
    {
        private readonly GridCell _target = target;

        public int? Steps { get; private set; }

        public readonly int KeyOf(ArrivedCell vertex, int value) =>
            value + Math.Abs(vertex.Cell.Row - _target.Row) + Math.Abs(vertex.Cell.Col - _target.Col);

        public bool Visit(ArrivedCell vertex, int value)
        {
            Steps = vertex.Cell == _target ? value : null;
            return Steps is null;
        }
    }
}
