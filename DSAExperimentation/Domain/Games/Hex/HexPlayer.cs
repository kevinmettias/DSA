namespace DSAExperimentation.Domain.Games.Hex;

// Hex's two players, named for the sides they join (Hein, 1942; Nash, 1948): one joins the board's top
// row to its bottom row, the other its left column to its right column. By convention the player who
// joins top to bottom moves first.
/// <summary>A Hex player, named for the board sides they try to join, or no player.</summary>
public enum HexPlayer
{
    /// <summary>No stone: an empty cell, or no winner yet.</summary>
    None = 0,

    /// <summary>Joins the top row to the bottom row, and moves first.</summary>
    Vertical = 1,

    /// <summary>Joins the left column to the right column.</summary>
    Horizontal = 2,
}
