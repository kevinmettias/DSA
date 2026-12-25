namespace DSAExperimentation.Transformations.LinearMaps.Elimination;

// The rows and columns before the ones named are done with. A rule that looks for its pivot in the later columns too
// exchanges the column it finds with the one named, in every row; the positions of the pivots then say how many columns
// are independent, and not which.
/// <summary>Chooses the row to clear a column with.</summary>
/// <typeparam name="Element">The numbers.</typeparam>
public interface IPivotRule<Element>
{
    /// <summary>Finds the row to clear a column with.</summary>
    /// <param name="rows">The rows, those from the first one named on still to be cleared.</param>
    /// <param name="from">The first row that may be chosen.</param>
    /// <param name="column">The column.</param>
    /// <returns>A row whose entry in the column does not count as 0, or null when there is none.</returns>
    int? RowIn(Element[][] rows, int from, int column);
}
