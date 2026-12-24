namespace DSAExperimentation.Algorithms.Search.GameSearch.Threats;

// A proof that the player to move wins, one-sided: true is certain, false says only that this method
// found no win.
/// <summary>A search for a forced win that is never wrong when it finds one.</summary>
/// <typeparam name="TState">A position, with the player to move implied.</typeparam>
public interface IForcedWin<TState>
{
    /// <summary>Searches for a forced win.</summary>
    /// <param name="state">The position.</param>
    /// <param name="move">A winning move when one is found, otherwise -1.</param>
    /// <returns>True when the player to move is proved to win; false when no win was found.</returns>
    bool TryFind(TState state, out int move);
}
