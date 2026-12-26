namespace DSAExperimentation.Transformations.LinearMaps.Elimination;

/// <summary>What stands on the diagonal of a triangular matrix, as the way to undo it.</summary>
/// <typeparam name="Element">The type of the entries.</typeparam>
public interface IDiagonal<Element>
{
    /// <summary>Finds the number that a diagonal entry takes to a value.</summary>
    /// <param name="value">The entry times the number.</param>
    /// <param name="row">The row that the entry stands in.</param>
    /// <returns>The number.</returns>
    Element Undo(Element value, int row);
}
