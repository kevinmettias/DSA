using DSAExperimentation.Domain.Games.CodeBreaking;

namespace DSAExperimentation.Tests.Domain.Games.CodeBreaking;

// The solved answer is every position exact, and the index numbers each answer once.
public sealed partial class CodeFeedbackTests
{
    [Fact]
    public void Solved_IsEveryPositionExact()
    {
        Assert.Equal(new CodeFeedback(4, 0), CodeFeedback.Solved<ClassicMastermind>());
        Assert.Equal(new CodeFeedback(5, 0), CodeFeedback.Solved<SuperMastermind>());
    }

    [Fact]
    public void Index_NumbersEveryAnswerOnceBelowPositionsPlusOneSquared()
    {
        var indexes = Enumerable.Range(0, 5)
            .SelectMany(exact => Enumerable.Range(0, 5 - exact).Select(misplaced => new CodeFeedback(exact, misplaced)))
            .Select(answer => answer.Index<ClassicMastermind>())
            .ToList();

        Assert.Equal(indexes.Count, indexes.Distinct().Count());
        Assert.All(indexes, index => Assert.InRange(index, 0, (5 * 5) - 1));
        Assert.Equal((2 * 5) + 1, new CodeFeedback(2, 1).Index<ClassicMastermind>());
    }
}
