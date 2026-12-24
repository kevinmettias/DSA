using DSAExperimentation.Domain.Games.CodeBreaking;

namespace DSAExperimentation.Algorithms.Search.GameSearch.CodeBreaking;

// Knuth's strategy for Mastermind ("The computer as master mind", 1976): guess the code whose worst
// answer leaves the fewest candidates, every code tried, not only the consistent ones; among codes
// that tie, a consistent one, since it might be the secret; among those, the smallest. Knuth showed it
// breaks every classic code in at most five guesses. It is PartitionGuess with
// the largest class as its objective, under the name it is known by.
/// <summary>Knuth's minimax guess: the code whose worst answer leaves the fewest candidates.</summary>
public readonly struct KnuthMinimax : IGuessStrategy
{
    /// <summary>Chooses the code whose largest class of candidates, by answer, is smallest.</summary>
    /// <typeparam name="TSpace">The code space.</typeparam>
    /// <typeparam name="TRule">How guesses are answered.</typeparam>
    /// <param name="candidates">The secrets still consistent, smallest first; at least one.</param>
    /// <param name="codes">Every code the space allows, smallest first.</param>
    /// <returns>The minimax guess, a consistent one and then the smallest on a tie; the candidate itself when one is left.</returns>
    public static int NextGuess<TSpace, TRule>(List<int> candidates, List<int> codes)
        where TSpace : struct, ICodeSpace
        where TRule : struct, IFeedbackRule
        => PartitionGuess<LargestClass>.NextGuess<TSpace, TRule>(candidates, codes);
}
