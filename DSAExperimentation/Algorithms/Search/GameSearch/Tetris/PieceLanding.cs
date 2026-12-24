namespace DSAExperimentation.Algorithms.Search.GameSearch.Tetris;

/// <summary>How a piece landed: what a rating needs that the well afterwards no longer shows.</summary>
/// <param name="Height">How far the middle of the piece's box is above the floor, in rows.</param>
/// <param name="RowsCleared">How many rows it filled.</param>
/// <param name="OwnCellsCleared">How many of its own cells went with them.</param>
public readonly record struct PieceLanding(double Height, int RowsCleared, int OwnCellsCleared);
