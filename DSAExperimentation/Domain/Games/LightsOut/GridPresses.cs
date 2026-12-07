using System.Collections.Immutable;
using DSAExperimentation.Domain.Mathematics.Lattices;

namespace DSAExperimentation.Domain.Games.LightsOut;

// Lights Out on a rectangular grid: every cell is a light and a button, and pressing one advances it
// and each cell a neighborhood step away. Classic Lights Out's neighborhood is the four orthogonal
// steps (GridDirections.Orthogonal); any table of steps gives another game, the king's eight among
// them. Where a step lands is the lattice's GridRegion: off a bounded board it is no light, and on a
// wrapping board it is the cell on the opposite side, the game on a torus, where two steps reaching
// one cell, or a step the pressed cell itself, advance it once each.
/// <summary>Lights Out on a grid: a press advances its cell and the cells a neighborhood step away.</summary>
/// <param name="rows">The grid's rows; one or more.</param>
/// <param name="columns">The grid's columns; one or more.</param>
/// <param name="neighborhood">The steps from a pressed cell to the other cells it advances.</param>
/// <param name="wraps">Whether a step off one side comes back on the opposite side.</param>
public readonly struct GridPresses(int rows, int columns, ImmutableArray<GridStep> neighborhood, bool wraps) : IPressRule
{
    private readonly GridRegion _region = new(rows, columns, wraps);

    /// <summary>The grid's rows.</summary>
    public int Rows => _region.Rows;

    /// <summary>The grid's columns.</summary>
    public int Columns => _region.Columns;

    /// <summary>Every cell: rows times columns.</summary>
    public int LightCount => _region.CellCount;

    /// <summary>Every cell: rows times columns.</summary>
    public int ButtonCount => _region.CellCount;

    /// <summary>Adds the pressed cell and the cells a neighborhood step from it.</summary>
    /// <param name="button">The pressed cell, numbered row by row.</param>
    /// <param name="lights">The list the cells are added to; what it already holds stays.</param>
    public void AddLightsAdvancedBy(int button, List<int> lights)
    {
        lights.Add(button);
        _region.AddNeighbors(button, neighborhood, lights);
    }
}
