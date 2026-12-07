namespace DSAExperimentation.Algorithms.Search.GameSearch.Minesweeper;

// What the revealed numbers prove about a cell: safe in every placement of mines they allow, a mine in
// every one, or either.
/// <summary>What a Minesweeper board's revealed numbers prove about a cell.</summary>
public enum CellCertainty
{
    /// <summary>Some placement the numbers allow hides a mine there and another does not.</summary>
    Undetermined = 0,

    /// <summary>No placement the numbers allow hides a mine there; a revealed cell is safe.</summary>
    Safe = 1,

    /// <summary>Every placement the numbers allow hides a mine there.</summary>
    Mine = 2,
}
