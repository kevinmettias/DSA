using DSAExperimentation.Relations.Orders.Preferences;

namespace DSAExperimentation.Tests.Relations.Orders.Preferences;

public sealed class EllsbergParadoxTests
{
    [Fact]
    public void Choices_TogetherFitNoChancesOfTheColors()
    {
        Assert.Null(RevealedExpectation.Beliefs(EllsbergParadox.Choices));
        Assert.All(EllsbergParadox.Choices, choice => Assert.NotNull(RevealedExpectation.Beliefs([choice])));
    }

    // Each urn that the description allows is held possible, and the bets are judged by the worst of them: red wins 1/3, black
    // nothing for sure, black or yellow 2/3, and red or yellow only 1/3 for sure.
    [Fact]
    public void Choices_AreMadeByAChooserWhoExpectsTheWorstUrn()
    {
        double[][] urns = [.. Enumerable.Range(0, 61).Select(black => new[] { 30 / 90.0, black / 90.0, (60 - black) / 90.0 })];

        Assert.Equal(
            [1 / 3.0, 0, 2 / 3.0, 1 / 3.0],
            EllsbergParadox.Choices.SelectMany(choice => new[] { choice.Taken, choice.Left }).Select(bet => EllsbergParadox.LeastExpectation(bet, urns)),
            (expected, actual) => Math.Abs(expected - actual) < 1e-13);
        Assert.All(EllsbergParadox.Choices, choice =>
            Assert.True(EllsbergParadox.LeastExpectation(choice.Taken, urns) > EllsbergParadox.LeastExpectation(choice.Left, urns)));
    }
}
