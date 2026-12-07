using DSAExperimentation.Algorithms.Search.GameSearch.CodeBreaking;
using DSAExperimentation.Domain.Games.CodeBreaking;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.CodeBreaking;

// Knuth's numbers ("The computer as master mind", 1976): the first guess is 1122 (0011 with colors
// from 0), every classic code falls in at most five guesses, 5,801 guesses in all over the 1,296
// codes (4.476 on average), one code in one guess, six in two, 62 in three, 533 in four and 694 in
// five. A separate Python program found the same. Codes that only one guess could separate get a
// consistent guess before an inconsistent one.
public sealed partial class KnuthMinimaxTests
{
    private const int KnuthFirstGuess = 7;
    private const int MostGuesses = 5;
    private const int TotalGuesses = 5801;

    [Fact]
    public void NextGuess_ClassicOpening_IsKnuthsOneOneTwoTwo()
    {
        var codes = CodeSpace<ClassicMastermind>.All();

        Assert.Equal(KnuthFirstGuess, KnuthMinimax.NextGuess<ClassicMastermind, MastermindScoring>(codes, codes));
        Assert.Equal([0, 0, 1, 1], Enumerable.Range(0, 4).Select(position => CodeSpace<ClassicMastermind>.SymbolAt(KnuthFirstGuess, position)));
    }

    [Fact]
    public void GuessCounts_Classic_AreKnuthsDistribution()
    {
        var counts = CodeBreaker<ClassicMastermind, MastermindScoring>.GuessCounts<KnuthMinimax>();

        Assert.Equal(CodeSpace<ClassicMastermind>.All(), counts.Keys.Order());
        Assert.Equal(MostGuesses, counts.Values.Max());
        Assert.Equal(TotalGuesses, counts.Values.Sum());
        Assert.Equal(
            [1, 6, 62, 533, 694],
            Enumerable.Range(1, MostGuesses).Select(guesses => counts.Values.Count(count => count == guesses)));
    }

    [Fact]
    public void NextGuess_OneCandidate_IsThatCandidate()
    {
        var codes = CodeSpace<ClassicMastermind>.All();

        Assert.Equal(500, KnuthMinimax.NextGuess<ClassicMastermind, MastermindScoring>([500], codes));
    }

    [Fact]
    public void NextGuess_TieBetweenConsistentAndNot_PrefersTheConsistent()
    {
        // Two candidates: any guess leaves at most one, so the smaller candidate wins over the
        // smaller inconsistent codes that also split them.
        var codes = CodeSpace<ClassicMastermind>.All();

        Assert.Equal(1000, KnuthMinimax.NextGuess<ClassicMastermind, MastermindScoring>([1000, 1100], codes));
    }

    [Fact]
    public void GuessCounts_ExactMatchesOnly_BreaksEveryCode()
    {
        var counts = CodeBreaker<ClassicMastermind, ExactMatches>.GuessCounts<KnuthMinimax>();

        Assert.Equal(CodeSpace<ClassicMastermind>.All().Count, counts.Count);
        Assert.All(counts.Values, guesses => Assert.InRange(guesses, 1, CodeSpace<ClassicMastermind>.All().Count));
    }
}
