using System.Collections.Immutable;
using DSAExperimentation.Domain.Mathematics.Lattices;

namespace DSAExperimentation.Domain.Games.Life;

// A Life-like automaton on a finite board, every cell stepped at once: each cell counts its live
// neighbors in the previous generation and the rule (LifeLike) says whether it is live in the next, so
// no cell sees another's new state. Which cells are neighbors is a neighborhood of lattice steps, the
// Moore neighborhood's eight (GridDirections.Octilinear) for Conway's Life, the von Neumann
// neighborhood's four (GridDirections.Orthogonal) for the von Neumann rules, or any other table; and
// the board's edge is the lattice's GridRegion, beyond which a bounded board has no cells, or across
// which a torus wraps. A rulestring's counts are digits from 0 to 8, so a neighborhood of more than
// eight steps, as Larger than Life's range-2 boxes are, is outside the B/S notation and refused here;
// LargerThanLifeBoard counts those, in Golly's notation for them. This
// is the automaton's meaning, one generation computed from the last; faster ways to compute it, bit-
// parallel or memoized, would be strategies held to it.
/// <summary>A Life-like automaton on a finite board, bounded or toroidal, with any neighborhood of up to eight steps.</summary>
/// <typeparam name="TRule">The rule, such as <see cref="ConwayLife"/>.</typeparam>
public readonly struct LifeBoard<TRule>
    where TRule : struct, ILifeLikeRule
{
    private const int MostNeighbors = 8;

    private readonly GridRegion _region;
    private readonly ImmutableArray<GridStep> _neighborhood;

    /// <summary>Lays out a board.</summary>
    /// <param name="region">The board's rows and columns, and whether its edges wrap.</param>
    /// <param name="neighborhood">The steps from a cell to its neighbors; at most eight.</param>
    /// <exception cref="ArgumentException">The neighborhood has more than eight steps, which B/S counts cannot reach.</exception>
    public LifeBoard(GridRegion region, ImmutableArray<GridStep> neighborhood)
    {
        if (neighborhood.Length > MostNeighbors)
        {
            throw new ArgumentException("A Life-like rule counts at most eight neighbors.", nameof(neighborhood));
        }

        _region = region;
        _neighborhood = neighborhood;
    }

    /// <summary>The board's rows and columns, and whether its edges wrap.</summary>
    public GridRegion Region => _region;

    /// <summary>Computes the next generation.</summary>
    /// <param name="cells">This generation, a cell per entry numbered row by row, true for live.</param>
    /// <param name="next">Where the next generation is written; as long as <paramref name="cells"/>, and not overlapping it.</param>
    public void Step(ReadOnlySpan<bool> cells, Span<bool> next)
    {
        var neighbors = new List<int>(_neighborhood.Length);

        for (var cell = 0; cell < _region.CellCount; cell++)
        {
            neighbors.Clear();
            _region.AddNeighbors(cell, _neighborhood, neighbors);
            var live = 0;

            foreach (var neighbor in neighbors)
            {
                live += cells[neighbor] ? 1 : 0;
            }

            next[cell] = cells[cell] ? LifeLike<TRule>.IsSurvivalCount(live) : LifeLike<TRule>.IsBirthCount(live);
        }
    }

    /// <summary>Computes the generation a number of steps later.</summary>
    /// <param name="cells">The starting generation, numbered row by row; left as it is.</param>
    /// <param name="generations">How many steps to take; zero or more.</param>
    /// <returns>A new array holding the generation reached.</returns>
    public bool[] After(ReadOnlySpan<bool> cells, int generations)
    {
        var current = cells.ToArray();
        var next = new bool[current.Length];

        for (var generation = 0; generation < generations; generation++)
        {
            Step(current, next);
            (current, next) = (next, current);
        }

        return current;
    }
}
