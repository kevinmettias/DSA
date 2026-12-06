namespace DSAExperimentation.DataStructures.Graphs.Grids;

// The value vertex the instance successor path exists for. GridNode's own comment says it is a
// reference type only because the static contracts constrain TNode : class; a cell has no such need.
// Its identity is its coordinates, and EqualityComparer<GridCell>.Default compares the record's two
// fields without boxing. A cell does not carry its board: the board is the witness value's context,
// so GridSuccessors holds it and the vertex carries nothing but where it is.
/// <summary>
/// A cell of a <see cref="Grid"/> as a graph vertex, equal to any other cell at the same coordinates.
/// </summary>
/// <param name="Row">The cell's row.</param>
/// <param name="Col">The cell's column.</param>
public readonly record struct GridCell(int Row, int Col);
