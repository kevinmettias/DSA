using DSAExperimentation.Domain.Mathematics.Lattices;

namespace DSAExperimentation.Domain.Games.Life;

// A Larger than Life automaton on a finite board, every cell stepped at once: each cell counts the live
// cells in its neighborhood in the previous generation, itself too when the rule counts the middle, and
// the rule says its next state, so no cell sees another's new state. A cell's state is 0 when dead, 1
// when live and 2 and on while dying. The board is a LatticeBox of Z^n of any number of axes, a line, a
// plane, a cube or more, the rule's box or diamond taken in that many dimensions, a plane's board also
// given as a GridRegion; or the triangular tiling's grid, which is no lattice, where the box of range r
// is every cell within r steps across vertices and the diamond every cell within r steps across edges.
// On the square lattice those two distances are exactly the box's and the diamond's, the king's and
// the rook's, so the rule means the same on both. Beyond a bounded board there are no cells, and a
// torus wraps: on a box's torus narrower than the neighborhood a cell reached by two steps counts
// twice, each step being one neighbor, as LifeBoard counts them, and on the triangular grid each cell
// within range counts once. Each cell's neighbors are found once, when the board is made. This is the
// automaton's meaning, one generation computed from the last by counting; a running box sum or a
// bit-parallel count would be a faster strategy held to it.
/// <summary>A Larger than Life automaton on a bounded or toroidal box of Z^n or grid of triangles, stepped a generation at a time.</summary>
public sealed class LargerThanLifeBoard
{
    private readonly LargerThanLifeRule _rule;
    private readonly int[][] _neighbors;

    /// <summary>Initializes a board of any number of dimensions.</summary>
    /// <param name="box">The board's cells and edge.</param>
    /// <param name="rule">The rule, read with <see cref="LargerThanLifeRule.Parse"/> or a preset.</param>
    public LargerThanLifeBoard(LatticeBox box, LargerThanLifeRule rule)
        : this(rule, StepNeighbors(box, rule))
    {
    }

    /// <summary>Initializes a board of the plane.</summary>
    /// <param name="region">The board's rows, columns and edge.</param>
    /// <param name="rule">The rule, read with <see cref="LargerThanLifeRule.Parse"/> or a preset.</param>
    public LargerThanLifeBoard(GridRegion region, LargerThanLifeRule rule)
        : this(new LatticeBox([region.Rows, region.Columns], region.Wraps), rule)
    {
    }

    /// <summary>Initializes a board of the triangular tiling: the box is the cells within the range across vertices, the diamond those within it across edges.</summary>
    /// <param name="grid">The board's triangles and edge.</param>
    /// <param name="rule">The rule, read with <see cref="LargerThanLifeRule.Parse"/> or a preset.</param>
    public LargerThanLifeBoard(TriangularGrid grid, LargerThanLifeRule rule)
        : this(rule, BallNeighbors(grid, rule))
    {
    }

    private LargerThanLifeBoard(LargerThanLifeRule rule, int[][] neighbors)
    {
        _rule = rule;
        _neighbors = neighbors;
    }

    /// <summary>Gets how many cells the board holds.</summary>
    public int CellCount => _neighbors.Length;

    /// <summary>Computes the next generation.</summary>
    /// <param name="cells">Every cell's state now, numbered as the board numbers them.</param>
    /// <param name="next">Receives every cell's next state; must not overlap the cells.</param>
    public void Step(ReadOnlySpan<int> cells, Span<int> next)
    {
        for (var cell = 0; cell < _neighbors.Length; cell++)
        {
            var live = _rule.CountsMiddle && LargerThanLifeRule.IsLive(cells[cell]) ? 1 : 0;

            foreach (var neighbor in _neighbors[cell])
            {
                live += LargerThanLifeRule.IsLive(cells[neighbor]) ? 1 : 0;
            }

            next[cell] = _rule.Next(cells[cell], live);
        }
    }

    /// <summary>Computes the board a number of generations on.</summary>
    /// <param name="cells">Every cell's state now, numbered as the board numbers them.</param>
    /// <param name="generations">How many generations to step.</param>
    /// <returns>A new array of every cell's state then.</returns>
    public int[] After(ReadOnlySpan<int> cells, int generations)
    {
        var current = cells.ToArray();
        var next = new int[current.Length];

        for (var generation = 0; generation < generations; generation++)
        {
            Step(current, next);
            (current, next) = (next, current);
        }

        return current;
    }

    // Each cell's neighbors on a box: the cell each of the rule's steps reaches, once per step.
    private static int[][] StepNeighbors(LatticeBox box, LargerThanLifeRule rule)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(rule.Range, 1, nameof(rule));

        var steps = rule.Neighborhood(box.Dimensions);
        var neighbors = new int[box.CellCount][];

        for (var cell = 0; cell < neighbors.Length; cell++)
        {
            var reached = new List<int>(steps.Length);

            foreach (var step in steps)
            {
                if (box.TryStep(cell, step, out var neighbor))
                {
                    reached.Add(neighbor);
                }
            }

            neighbors[cell] = [.. reached];
        }

        return neighbors;
    }

    // Each cell's neighbors on the triangular grid: every other cell within the rule's range, by
    // breadth-first search across vertices for the box and across edges for the diamond.
    private static int[][] BallNeighbors(TriangularGrid grid, LargerThanLifeRule rule)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(rule.Range, 1, nameof(rule));

        var adjacency = rule.Shape == NeighborhoodShape.Moore ? TriangleAdjacency.Vertex : TriangleAdjacency.Edge;
        var neighbors = new int[grid.CellCount][];

        for (var cell = 0; cell < neighbors.Length; cell++)
        {
            neighbors[cell] = Ball(grid, cell, adjacency, rule.Range);
        }

        return neighbors;
    }

    // The cells within a number of steps of a cell, the cell itself left out, ring by ring.
    private static int[] Ball(TriangularGrid grid, int center, TriangleAdjacency adjacency, int range)
    {
        var seen = new HashSet<int> { center };
        var ring = new List<int> { center };
        var adjacent = new List<int>();

        for (var distance = 0; distance < range; distance++)
        {
            var nextRing = new List<int>();

            foreach (var cell in ring)
            {
                adjacent.Clear();
                grid.AddNeighbors(cell, adjacency, adjacent);

                foreach (var neighbor in adjacent)
                {
                    if (seen.Add(neighbor))
                    {
                        nextRing.Add(neighbor);
                    }
                }
            }

            ring = nextRing;
        }

        seen.Remove(center);
        return [.. seen];
    }
}
