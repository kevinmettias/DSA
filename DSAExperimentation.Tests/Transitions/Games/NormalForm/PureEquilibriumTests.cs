using DSAExperimentation.Transitions.Games.NormalForm;

namespace DSAExperimentation.Tests.Transitions.Games.NormalForm;

public sealed class PureEquilibriumTests
{
    [Fact]
    public void Exists_CoordinationGame_IsTrue()
    {
        double[][] payoffs = [[1, 0], [0, 1]];

        Assert.True(PureEquilibrium.Exists(new MatrixGame(payoffs, payoffs)));
    }

    [Fact]
    public void Exists_MatchingPennies_IsFalse() =>
        Assert.False(PureEquilibrium.Exists(new MatrixGame([[1, -1], [-1, 1]], [[-1, 1], [1, -1]])));
}
