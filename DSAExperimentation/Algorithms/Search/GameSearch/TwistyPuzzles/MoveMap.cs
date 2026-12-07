namespace DSAExperimentation.Algorithms.Search.GameSearch.TwistyPuzzles;

// What one move does to the seven movable corners of a 2x2x2 cube: the position each position's corner
// goes to, and the slot each of its slots goes to there, whichever corner sits in it.
/// <summary>A move's effect on the movable corners: each position's destination and each slot's.</summary>
/// <param name="Positions">The position each movable position's corner moves to.</param>
/// <param name="Slots">For each movable position, the slot each of its slots moves to.</param>
internal readonly record struct MoveMap(int[] Positions, int[][] Slots);
