namespace DSAExperimentation.Algorithms.Search.GameSearch.MonteCarlo;

// What a Monte Carlo search may spend and how it weighs trying against exploiting. The exploration
// weight is in the game's own score: a game won or lost at 1 and -1 wants about 1, and one scored by
// up to 64 discs about 64 times that, since the bound it scales is on a mean of values in [0, 1].
/// <summary>How long a Monte Carlo tree search runs, how far a playout goes, and how much it explores.</summary>
/// <param name="Playouts">How many playouts to make, at least 1.</param>
/// <param name="PlayoutPlies">The most moves a playout makes before its position is estimated, at least 0.</param>
/// <param name="Exploration">The weight of the bound that favors moves tried seldom, 0 or more, in the game's score.</param>
public readonly record struct MonteCarloBudget(int Playouts, int PlayoutPlies, double Exploration);
