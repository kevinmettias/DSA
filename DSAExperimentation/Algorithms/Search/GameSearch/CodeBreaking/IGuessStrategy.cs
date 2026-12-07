using DSAExperimentation.Domain.Games.CodeBreaking;

namespace DSAExperimentation.Algorithms.Search.GameSearch.CodeBreaking;

// How a codebreaker chooses the next guess from what it still knows: the secrets every answer so far
// is consistent with. A strategy may guess any code, a consistent one or not, as Knuth's does when an
// inconsistent guess splits the candidates better, but a guess that is not a candidate must split
// them, or the game makes no progress.
/// <summary>A codebreaker's choice of the next guess.</summary>
public interface IGuessStrategy
{
    /// <summary>Chooses the next guess.</summary>
    /// <typeparam name="TSpace">The code space.</typeparam>
    /// <typeparam name="TRule">How guesses are answered.</typeparam>
    /// <param name="candidates">The secrets still consistent with every answer, smallest first; at least one.</param>
    /// <param name="codes">Every code the space allows, smallest first.</param>
    /// <returns>The code to guess.</returns>
    static abstract int NextGuess<TSpace, TRule>(List<int> candidates, List<int> codes)
        where TSpace : struct, ICodeSpace
        where TRule : struct, IFeedbackRule;
}
