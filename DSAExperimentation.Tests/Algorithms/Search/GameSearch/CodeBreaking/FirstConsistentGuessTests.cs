using DSAExperimentation.Algorithms.Search.GameSearch.CodeBreaking;
using DSAExperimentation.Domain.Games.CodeBreaking;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.CodeBreaking;

// Guessing the smallest consistent code breaks every code, more slowly than Knuth's minimax: on
// classic Mastermind at most nine guesses, 7,471 in all against Knuth's 5,801, and on Bulls and Cows
// at most nine, 28,024 in all. A separate Python program found the same numbers.
public sealed partial class FirstConsistentGuessTests
{
    private const int MostGuesses = 9;
    private const int ClassicTotal = 7471;
    private const int BullsAndCowsTotal = 28024;

    [Fact]
    public void GuessCounts_Classic_AreNineAtMostAnd7471InAll()
    {
        var counts = CodeBreaker<ClassicMastermind, MastermindScoring>.GuessCounts<FirstConsistentGuess>();

        Assert.Equal(CodeSpace<ClassicMastermind>.All().Count, counts.Count);
        Assert.Equal(MostGuesses, counts.Values.Max());
        Assert.Equal(ClassicTotal, counts.Values.Sum());
    }

    [Fact]
    public void GuessCounts_BullsAndCows_AreNineAtMostAnd28024InAll()
    {
        var counts = CodeBreaker<BullsAndCows, MastermindScoring>.GuessCounts<FirstConsistentGuess>();

        Assert.Equal(CodeSpace<BullsAndCows>.All(), counts.Keys.Order());
        Assert.Equal(MostGuesses, counts.Values.Max());
        Assert.Equal(BullsAndCowsTotal, counts.Values.Sum());
    }

    [Fact]
    public void NextGuess_IsTheFirstCandidate() =>
        Assert.Equal(42, FirstConsistentGuess.NextGuess<ClassicMastermind, MastermindScoring>([42, 7, 99], []));
}
