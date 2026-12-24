namespace DSAExperimentation.Algorithms.Search.GameSearch.MonteCarlo;

/// <summary>Picks every move of a playout with the same chance.</summary>
/// <typeparam name="TState">A position, with the player to move implied.</typeparam>
public readonly struct UniformPlayout<TState> : IPlayoutPolicy<TState>
{
    /// <inheritdoc/>
    public int Pick(TState state, int moveCount, Random random) => random.Next(moveCount);
}
