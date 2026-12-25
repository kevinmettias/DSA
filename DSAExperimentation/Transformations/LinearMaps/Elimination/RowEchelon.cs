namespace DSAExperimentation.Transformations.LinearMaps.Elimination;

/// <summary>Where elimination found its pivots, and in what order it left the rows.</summary>
/// <param name="Pivots">The pivot's column in each row that has one, in ascending order; as many as the rank.</param>
/// <param name="RowOrder">For each row its place before the rows were exchanged.</param>
/// <param name="IsOdd">Whether an odd number of exchanges put them in that order, which turns the determinant's sign.</param>
public readonly record struct RowEchelon(IReadOnlyList<int> Pivots, IReadOnlyList<int> RowOrder, bool IsOdd)
{
    /// <summary>How many rows are independent.</summary>
    public int Rank => Pivots.Count;
}
