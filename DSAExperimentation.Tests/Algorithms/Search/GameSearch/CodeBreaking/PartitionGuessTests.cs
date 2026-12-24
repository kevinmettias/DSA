using DSAExperimentation.Algorithms.Search.GameSearch.CodeBreaking;
using DSAExperimentation.Domain.Games.CodeBreaking;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.CodeBreaking;

// Kooi's comparison ("Yet another Mastermind strategy", ICGA Journal, 2005) over the 1,296 classic
// codes: 4.476 guesses on average for the smallest worst case, 4.395 for the smallest expected size,
// 4.415 for the most information and 4.373 for the most classes, 5,801, 5,696, 5,722 and 5,668 guesses
// in all. The optimum is 5,625 (Koyama and Lai, 1993), so none may do better.
public sealed partial class PartitionGuessTests
{
    [Fact]
    public void GuessCounts_LargestClass_IsKnuthsTotal() => Assert.Equal(5801, TotalGuesses<LargestClass>());

    [Fact]
    public void GuessCounts_ExpectedClassSize_IsIrvingsTotal() => Assert.Equal(5696, TotalGuesses<ExpectedClassSize>());

    [Fact]
    public void GuessCounts_RemainingEntropy_IsNeuwirthsTotal() => Assert.Equal(5722, TotalGuesses<RemainingEntropy>());

    [Fact]
    public void GuessCounts_MostClasses_IsKooisTotal() => Assert.Equal(5668, TotalGuesses<MostClasses>());

    // The openings Kooi's table names, with colors from 0: 0012 for the first of the pairs' rivals.
    [Fact]
    public void NextGuess_TheOpenings_AreThePublishedOnes()
    {
        Assert.Equal("0011", Opening<LargestClass>());
        Assert.Equal("0012", Opening<ExpectedClassSize>());
        Assert.Equal("0123", Opening<RemainingEntropy>());
        Assert.Equal("0012", Opening<MostClasses>());
    }

    [Theory]
    [InlineData(new[] { 4, 0, 1, 1 }, 4.0, 18.0, 8.0, -3.0)]
    [InlineData(new[] { 2, 2, 2, 0 }, 2.0, 12.0, 6.0, -3.0)]
    [InlineData(new[] { 1, 1, 1, 1 }, 1.0, 4.0, 0.0, -4.0)]
    public void Cost_ASplit_IsEachObjectivesOwn(int[] sizes, double largest, double squares, double entropy, double classes)
    {
        Assert.Equal(largest, LargestClass.Cost(sizes));
        Assert.Equal(squares, ExpectedClassSize.Cost(sizes));
        Assert.Equal(entropy, RemainingEntropy.Cost(sizes));
        Assert.Equal(classes, MostClasses.Cost(sizes));
    }

    // The order of the classes is only the answers' numbering, so it must not break a tie.
    [Fact]
    public void Cost_TheSameSizesInAnotherOrder_IsExactlyTheSame() =>
        Assert.Equal(RemainingEntropy.Cost([3, 5, 7, 11, 13]), RemainingEntropy.Cost([13, 3, 11, 7, 5]));

    private static int TotalGuesses<TObjective>()
        where TObjective : struct, IPartitionObjective =>
        CodeBreaker<ClassicMastermind, MastermindScoring>.GuessCounts<PartitionGuess<TObjective>>().Values.Sum();

    private static string Opening<TObjective>()
        where TObjective : struct, IPartitionObjective
    {
        var codes = CodeSpace<ClassicMastermind>.All();
        var guess = PartitionGuess<TObjective>.NextGuess<ClassicMastermind, MastermindScoring>(codes, codes);

        return string.Concat(Enumerable.Range(0, 4).Select(position => CodeSpace<ClassicMastermind>.SymbolAt(guess, position)));
    }
}
