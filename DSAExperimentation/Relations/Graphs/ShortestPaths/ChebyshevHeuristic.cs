using DSAExperimentation.Relations.Graphs.Grids;

namespace DSAExperimentation.Relations.Graphs.ShortestPaths;

// King-move (Chebyshev) distance on a unit-weight 8-directional grid - consistent,
// not merely admissible, for the same reason ManhattanHeuristic is on its own
// 4-directional grid: moving to any adjacent cell, diagonals included, changes
// max(|dr|,|dc|) to target by at most 1, which equals that move's own unit cost.
// It's also never an overestimate: walls only remove cells, which can make the
// true shortest path longer than the unobstructed king-move distance, never
// shorter.
/// <summary>King-move distance, a consistent A* heuristic for unit-weight 8-directional grids.</summary>
public readonly struct ChebyshevHeuristic : IPathHeuristic<WeightedGridNode, int>, IPathHeuristic<GridCell, int>
{
    public static int Estimate(WeightedGridNode node, WeightedGridNode target)
        => Estimate(new GridCell(node.Row, node.Col), new GridCell(target.Row, target.Col));

    /// <inheritdoc/>
    public static int Estimate(GridCell node, GridCell target) => (target - node).ChebyshevLength;
}
