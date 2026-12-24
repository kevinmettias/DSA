namespace DSAExperimentation.Algorithms.Search.GameSearch.Tetris;

/// <summary>Where a piece stands in a well.</summary>
/// <param name="Turns">How many clockwise quarter turns it has made since it entered, 0 to 3.</param>
/// <param name="Row">Its box's top row.</param>
/// <param name="Column">Its box's left column.</param>
public readonly record struct PiecePlacement(int Turns, int Row, int Column);
