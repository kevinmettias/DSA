using DSAExperimentation.Domain.Mathematics.Algebra;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Game;

// Matching pennies has the unique mixed equilibrium (1/2,1/2) and value 0; the biased zero-sum game
// [[3,1],[0,2]] has value 3/2 with maximin = minimax (U21 strong duality); strict dominance removes
// the dominated row; and Shapley values of a two-player game sum to the grand coalition value.
public sealed class NormalFormGameTests
{
    [Fact]
    public void MatchingPennies_NashEquilibrium_IsUniform()
    {
        var game = new MatrixGame(
            [[1, -1], [-1, 1]],
            [[-1, 1], [1, -1]]);

        var equilibrium = NormalFormGames.NashEquilibrium2x2(game);

        Assert.Equal(0.5, equilibrium.RowStrategy[0], 12);
        Assert.Equal(0.5, equilibrium.ColumnStrategy[0], 12);
    }

    [Fact]
    public void ZeroSumGame_MaximinEqualsMinimax()
    {
        var game = new MatrixGame(
            [[3, 1], [0, 2]],
            [[-3, -1], [0, -2]]);

        Assert.Equal(1.5, NormalFormGames.Maximin(game), 9);
        Assert.Equal(1.5, NormalFormGames.Minimax(game), 9);
    }

    [Fact]
    public void MatchingPennies_HasValueZero()
    {
        var game = new MatrixGame(
            [[1, -1], [-1, 1]],
            [[-1, 1], [1, -1]]);

        Assert.Equal(0.0, NormalFormGames.Maximin(game), 9);
        Assert.Equal(0.0, NormalFormGames.Minimax(game), 9);
    }

    [Fact]
    public void DominatedRow_IsEliminated()
    {
        var game = new MatrixGame(
            [[0, 0], [3, 1]],
            [[0, 0], [3, 1]]);

        Assert.Equal([1], NormalFormGames.IteratedRowElimination(game));
    }

    [Fact]
    public void ShapleyValue_TwoPlayerGame_MatchesMarginalContributions()
    {
        double[] value = [0, 1, 2, 4];
        var shapley = NormalFormGames.ShapleyValue(value, 2);

        Assert.Equal(1.5, shapley[0], 12);
        Assert.Equal(2.5, shapley[1], 12);
    }

    // Gibbons, Game Theory for Applied Economists, figure 1.1.1: Right is dominated by Middle, then Down
    // by Up, then Left by Middle, so only Up survives. No row is dominated in the first round.
    [Fact]
    public void IteratedElimination_UsesTheRoundsThatRemoveColumns()
    {
        var game = new MatrixGame(
            [[1, 1, 0], [0, 0, 2]],
            [[0, 2, 1], [3, 1, 0]]);

        Assert.Equal([0], NormalFormGames.IteratedRowElimination(game));
    }

    // The first row ties with the second in one column, so it is only weakly dominated and survives.
    [Fact]
    public void IteratedElimination_KeepsAWeaklyDominatedRow()
    {
        var game = new MatrixGame(
            [[1, 0], [1, 1]],
            [[0, 0], [0, 0]]);

        Assert.Equal([0, 1], NormalFormGames.IteratedRowElimination(game));
    }
}
