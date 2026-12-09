namespace DSAExperimentation.DataStructures.Capabilities.RangeQueries;

// The rectangle query over a matrix whose cells change by a combined delta (program S).
/// <summary>A rectangle query over a matrix whose cells take combined deltas.</summary>
/// <typeparam name="Element">The value each cell holds.</typeparam>
public interface IPointAddRectangleQuery<Element> : IRectangleQuery<Element>
{
    /// <summary>Combines a delta into one cell.</summary>
    /// <param name="row">The cell's row.</param>
    /// <param name="column">The cell's column.</param>
    /// <param name="delta">The delta.</param>
    /// <exception cref="ArgumentOutOfRangeException">The cell is outside the matrix.</exception>
    void Add(int row, int column, Element delta);
}
