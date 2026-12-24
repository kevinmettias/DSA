namespace DSAExperimentation.Algorithms.Search.GameSearch.MonteCarlo;

/// <summary>The move a Monte Carlo tree search settles on.</summary>
/// <param name="Move">The move's number.</param>
/// <param name="Value">The mean of what the playouts through the move were worth to the player who makes it.</param>
/// <param name="Playouts">How many playouts went through the move.</param>
public readonly record struct MonteCarloMove(int Move, double Value, int Playouts);
