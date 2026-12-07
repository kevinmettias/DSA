using System.Collections.Immutable;

namespace DSAExperimentation.Domain.Mathematics.Lattices;

// A rows-by-columns rectangle of the square lattice, its cells numbered row by row from 0, and what a
// step from one of its cells reaches. A bounded rectangle ends at its edges, so a step off it reaches
// nothing; a wrapping one is a torus, the lattice taken modulo the rows and the columns, so a step off
// one side comes back on the opposite side. On a torus narrower than a step, two steps can reach one
// cell, or a step the cell it started from; each step still counts once, as a game played on that
// torus counts it. Lights Out's presses and a Life board's neighbors read a neighborhood of steps
// through this.
/// <summary>A rectangle of the square lattice, bounded or wrapped into a torus, and where steps from its cells land.</summary>
/// <param name="rows">The rectangle's rows; one or more.</param>
/// <param name="columns">The rectangle's columns; one or more.</param>
/// <param name="wraps">Whether a step off one side comes back on the opposite side.</param>
public readonly struct GridRegion(int rows, int columns, bool wraps)
{
    /// <summary>The rectangle's rows.</summary>
    public int Rows => rows;

    /// <summary>The rectangle's columns.</summary>
    public int Columns => columns;

    /// <summary>How many cells the rectangle holds: rows times columns.</summary>
    public int CellCount => rows * columns;

    /// <summary>Whether the rectangle wraps into a torus.</summary>
    public bool Wraps => wraps;

    /// <summary>Finds the cell a step from a cell reaches, when it reaches one.</summary>
    /// <param name="cell">The cell stepped from, numbered row by row.</param>
    /// <param name="step">The step.</param>
    /// <param name="reached">The cell reached; -1 when the step leaves a bounded rectangle.</param>
    /// <returns>Whether the step reaches a cell: always on a torus, and on a bounded rectangle when it stays inside.</returns>
    public bool TryStep(int cell, GridStep step, out int reached)
    {
        var row = (cell / columns) + step.DeltaRow;
        var column = (cell % columns) + step.DeltaCol;
        reached = wraps ? WrappedCell(row, column) : BoundedCell(row, column);
        return reached >= 0;
    }

    /// <summary>Adds the cell each step of a neighborhood reaches from a cell, in the neighborhood's order.</summary>
    /// <param name="cell">The cell stepped from.</param>
    /// <param name="neighborhood">The steps, such as <see cref="GridDirections.Octilinear"/>.</param>
    /// <param name="cells">The list the reached cells are added to; what it already holds stays.</param>
    public void AddNeighbors(int cell, ImmutableArray<GridStep> neighborhood, List<int> cells)
    {
        foreach (var step in neighborhood)
        {
            if (TryStep(cell, step, out var reached))
            {
                cells.Add(reached);
            }
        }
    }

    // The cell at a row and column taken modulo the rectangle's sides.
    private int WrappedCell(int row, int column) => (Wrap(row, rows) * columns) + Wrap(column, columns);

    // The cell at a row and column, or -1 when they lie outside the rectangle.
    private int BoundedCell(int row, int column)
    {
        var inside = (uint)row < (uint)rows && (uint)column < (uint)columns;
        return inside ? (row * columns) + column : -1;
    }

    private static int Wrap(int index, int length) => ((index % length) + length) % length;
}
