namespace DSAExperimentation.DataStructures.Capabilities.RangeQueries;

// Shared by the rectangle queries that check their own bounds - the matrix prefix sums, the row-composed sums and
// Fenwick trees, the two-dimensional Fenwick tree and the scan - each refusing a rectangle outside the matrix for
// the identical reason IRectangleQuery states, the same "genuinely shared, not coincidentally identical"
// reasoning CacheConstants records.
internal static class RectangleQueryConstants
{
    public const string RectangleMessage = "The rectangle must lie inside the matrix, top at or above bottom and left at or before right.";

    public const string RaggedRowsMessage = "Every row must have the same number of columns.";

    public const string CellMessage = "The cell must lie inside the matrix.";
}
