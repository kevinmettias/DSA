using System.Collections.Immutable;
using DSAExperimentation.Domain.Mathematics.Lattices;

namespace DSAExperimentation.Domain.Games.Life;

// A Larger than Life automaton on a finite board of Z^n, every cell stepped at once: each cell counts
// the live cells in its neighborhood in the previous generation, itself too when the rule counts the
// middle, and the rule says its next state, so no cell sees another's new state. A cell's state is 0
// when dead, 1 when live and 2 and on while dying. The board is a LatticeBox of any number of axes, a
// line, a plane, a cube or more, and the rule's box or diamond is taken in that many dimensions; a
// plane's board may be given as a GridRegion. Beyond a bounded board there are no cells, and a torus
// wraps, so on a torus narrower than the neighborhood a cell reached by two steps counts twice, each
// step being one neighbor, as LifeBoard counts them. This is the automaton's meaning, one generation
// computed from the last by counting; a running box sum or a bit-parallel count would be a faster
// strategy held to it.
/// <summary>A Larger than Life automaton on a bounded or toroidal box of Z^n, stepped a generation at a time.</summary>
public readonly struct LargerThanLifeBoard
{
    private readonly LatticeBox _box;
    private readonly LargerThanLifeRule _rule;
    private readonly ImmutableArray<LatticeVector> _neighborhood;

    /// <summary>Initializes a board of any number of dimensions.</summary>
    /// <param name="box">The board's cells and edge.</param>
    /// <param name="rule">The rule, read with <see cref="LargerThanLifeRule.Parse"/> or a preset.</param>
    public LargerThanLifeBoard(LatticeBox box, LargerThanLifeRule rule)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(rule.Range, 1, nameof(rule));

        _box = box;
        _rule = rule;
        _neighborhood = rule.Neighborhood(box.Dimensions);
    }

    /// <summary>Initializes a board of the plane.</summary>
    /// <param name="region">The board's rows, columns and edge.</param>
    /// <param name="rule">The rule, read with <see cref="LargerThanLifeRule.Parse"/> or a preset.</param>
    public LargerThanLifeBoard(GridRegion region, LargerThanLifeRule rule)
        : this(new LatticeBox([region.Rows, region.Columns], region.Wraps), rule)
    {
    }

    /// <summary>Gets the board's cells and edge.</summary>
    public LatticeBox Box => _box;

    /// <summary>Computes the next generation.</summary>
    /// <param name="cells">Every cell's state now, numbered with the last axis fastest.</param>
    /// <param name="next">Receives every cell's next state; must not overlap the cells.</param>
    public void Step(ReadOnlySpan<int> cells, Span<int> next)
    {
        for (var cell = 0; cell < _box.CellCount; cell++)
        {
            var live = _rule.CountsMiddle && LargerThanLifeRule.IsLive(cells[cell]) ? 1 : 0;

            foreach (var step in _neighborhood)
            {
                if (_box.TryStep(cell, step, out var reached) && LargerThanLifeRule.IsLive(cells[reached]))
                {
                    live++;
                }
            }

            next[cell] = _rule.Next(cells[cell], live);
        }
    }

    /// <summary>Computes the board a number of generations on.</summary>
    /// <param name="cells">Every cell's state now, numbered with the last axis fastest.</param>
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
}
