using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Game;

public sealed class ExtensiveGamesTests
{
    [Fact]
    public void BackwardInduction_SelectsSubgamePerfectValue()
    {
        var tree = new ExtensiveGameNode(0, [
            new ExtensiveGameNode(0, [new ExtensiveGameNode(3, []), new ExtensiveGameNode(5, [])], Maximizes: false),
            new ExtensiveGameNode(0, [new ExtensiveGameNode(1, []), new ExtensiveGameNode(4, [])], Maximizes: false),
        ], Maximizes: true);

        Assert.Equal(3, ExtensiveGames.BackwardInduction(tree), 12);
    }
}
