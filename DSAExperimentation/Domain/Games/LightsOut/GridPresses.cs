using System.Collections.Immutable;
using DSAExperimentation.Domain.Mathematics.Lattices;

namespace DSAExperimentation.Domain.Games.LightsOut;

// Lights Out on a rectangular grid: every cell is a light and a button, and pressing one advances it
// and each cell a neighborhood step away. Classic Lights Out's neighborhood is the four orthogonal
// steps (GridDirections.Orthogonal); any table of steps gives another game, the king's eight among
// them. A neighbor off the board is no light, or on a wrapping board the cell on the opposite side,
// the game on a torus. A cell is numbered by its row times the columns plus its column, as the grids
// number them. A step that wraps back onto the pressed cell, or two that reach one cell, advance it
// once each, which only boards narrower than the neighborhood show.
/// <summary>Lights Out on a grid: a press advances its cell and the cells a neighborhood step away.</summary>
/// <param name="rows">The grid's rows; one or more.</param>
/// <param name="columns">The grid's columns; one or more.</param>
/// <param name="neighborhood">The steps from a pressed cell to the other cells it advances.</param>
/// <param name="wraps">Whether a step off one side comes back on the opposite side.</param>
public readonly struct GridPresses(int rows, int columns, ImmutableArray<GridStep> neighborhood, bool wraps) : IPressRule
{
    /// <summary>The grid's rows.</summary>
    public int Rows => rows;

    /// <summary>The grid's columns.</summary>
    public int Columns => columns;

    /// <summary>Every cell: rows times columns.</summary>
    public int LightCount => rows * columns;

    /// <summary>Every cell: rows times columns.</summary>
    public int ButtonCount => rows * columns;

    /// <summary>Adds the pressed cell and the cells a neighborhood step from it.</summary>
    /// <param name="button">The pressed cell, numbered row by row.</param>
    /// <param name="lights">The list the cells are added to; what it already holds stays.</param>
    public void AddLightsAdvancedBy(int button, List<int> lights)
    {
        var row = button / columns;
        var column = button % columns;
        lights.Add(button);

        foreach (var step in neighborhood)
        {
            var toRow = row + step.DeltaRow;
            var toColumn = column + step.DeltaCol;

            if (wraps)
            {
                lights.Add((Wrap(toRow, rows) * columns) + Wrap(toColumn, columns));
            }
            else if ((uint)toRow < (uint)rows && (uint)toColumn < (uint)columns)
            {
                lights.Add((toRow * columns) + toColumn);
            }
        }
    }

    private static int Wrap(int index, int length) => ((index % length) + length) % length;
}
