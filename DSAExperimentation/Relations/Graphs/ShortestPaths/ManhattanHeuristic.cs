using DSAExperimentation.Relations.Graphs.Grids;

namespace DSAExperimentation.Relations.Graphs.ShortestPaths;

// Straight-line (Manhattan) distance on a unit-weight 4-directional grid:
// consistent, not merely admissible - moving to an adjacent cell changes the
// Manhattan distance to target by at most 1, which equals that edge's own weight,
// so h(u) <= cost(u,v) + h(v) holds on every edge (the triangle inequality
// IPathHeuristic requires). It's also never an overestimate: walls only remove
// cells, which can make the true shortest path longer than the unobstructed
// straight line, never shorter.
/// <summary>
/// Estimates a cell's remaining distance as its Manhattan distance to the target, consistent when every move
/// is one orthogonal step costing 1.
/// </summary>
public readonly struct ManhattanHeuristic : IPathHeuristic<WeightedGridNode, int>, IPathHeuristic<GridCell, int>
{
    public static int Estimate(WeightedGridNode node, WeightedGridNode target)
        => Estimate(new GridCell(node.Row, node.Col), new GridCell(target.Row, target.Col));

    /// <inheritdoc/>
    public static int Estimate(GridCell node, GridCell target) => (target - node).ManhattanLength;
}
