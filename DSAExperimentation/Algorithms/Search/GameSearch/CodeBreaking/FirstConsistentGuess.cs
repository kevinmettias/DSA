using DSAExperimentation.Domain.Games.CodeBreaking;

namespace DSAExperimentation.Algorithms.Search.GameSearch.CodeBreaking;

// The simplest sound strategy: guess the smallest secret still consistent with every answer. Each
// guess could be the secret, and a wrong one removes at least itself, so the game ends; it looks no
// further ahead, which is what the minimax strategy is measured against.
/// <summary>Guesses the smallest secret still consistent with every answer.</summary>
public readonly struct FirstConsistentGuess : IGuessStrategy
{
    /// <summary>Chooses the smallest candidate.</summary>
    /// <typeparam name="TSpace">The code space.</typeparam>
    /// <typeparam name="TRule">How guesses are answered.</typeparam>
    /// <param name="candidates">The secrets still consistent, smallest first; at least one.</param>
    /// <param name="codes">Every code the space allows; unread.</param>
    /// <returns>The first candidate.</returns>
    public static int NextGuess<TSpace, TRule>(List<int> candidates, List<int> codes)
        where TSpace : struct, ICodeSpace
        where TRule : struct, IFeedbackRule
        => candidates[0];
}
