using DSAExperimentation.Relations.Spaces.Lattices;

namespace DSAExperimentation.Relations.Graphs.Grids;

// The value vertex the instance successor path exists for. GridNode's own comment says it is a
// reference type only because the static contracts constrain TNode : class; a cell has no such need.
// Its identity is its coordinates, and EqualityComparer<GridCell>.Default compares the record's two
// fields without boxing. A cell does not carry its board: the board is the witness value's context,
// so GridSuccessors holds it and the vertex carries nothing but where it is.
//
// A place is not a move. A step leads from one cell to another, and two cells differ by a step, but
// two cells have no sum, so there is no operator for one. A place, a move (GridStep) and an extent
// (GridSize) are three types, although each is two whole numbers.
/// <summary>
/// A cell of a <see cref="Grid"/> as a graph vertex, equal to any other cell at the same coordinates.
/// </summary>
/// <param name="Row">The cell's row.</param>
/// <param name="Col">The cell's column.</param>
public readonly record struct GridCell(int Row, int Col)
{
    /// <summary>The cell that a step leads to.</summary>
    /// <param name="cell">The cell to leave.</param>
    /// <param name="step">The step to take.</param>
    /// <returns>The cell the step ends on, which may be off the board.</returns>
    public static GridCell operator +(GridCell cell, GridStep step) => new(cell.Row + step.DeltaRow, cell.Col + step.DeltaCol);

    /// <summary>The step between two cells.</summary>
    /// <param name="end">The cell to arrive at.</param>
    /// <param name="start">The cell to leave.</param>
    /// <returns>The step that leads from the second cell to the first.</returns>
    public static GridStep operator -(GridCell end, GridCell start) => new(end.Row - start.Row, end.Col - start.Col);
}
