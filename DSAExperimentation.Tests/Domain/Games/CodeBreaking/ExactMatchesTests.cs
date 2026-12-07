using DSAExperimentation.Domain.Games.CodeBreaking;

namespace DSAExperimentation.Tests.Domain.Games.CodeBreaking;

// Exact matches count positions alone: shared symbols elsewhere add nothing.
public sealed partial class ExactMatchesTests
{
    [Theory]
    [InlineData(1807, 7810, 1)]
    [InlineData(1234, 4321, 0)]
    [InlineData(1234, 1234, 4)]
    [InlineData(1234, 1294, 3)]
    public void Score_CountsOnlyPositionsThatAgree(int secret, int guess, int exact) =>
        Assert.Equal(new CodeFeedback(exact, 0), ExactMatches.Score<BullsAndCows>(guess, secret));
}
