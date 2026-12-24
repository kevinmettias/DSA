using DSAExperimentation.Algorithms.Search.GameSearch.TwistyPuzzles;
using DSAExperimentation.Domain.Games.TwistyPuzzles;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.TwistyPuzzles;

// Cubes of side one to four, scrambled by a hundred random turns of any layers and solved: playing the
// moves puts every sticker home. An arrangement no turning reaches, two stickers swapped, is refused.
public sealed partial class LayerWordSolverTests
{
    private const int Seed = 1974;
    private const int ScrambleTurns = 100;

    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 2)]
    [InlineData(3, 2)]
    [InlineData(4, 0)]
    public void Solve_AScrambledCube_PutsEveryStickerHome(int side, int rounds)
    {
        var solver = new LayerWordSolver(side, rounds);
        var random = new Random(Seed);

        for (var trial = 0; trial < 5; trial++)
        {
            var position = Scrambled(solver.Cube, random);
            var solved = solver.Solve(position).Aggregate(position, (state, move) => move.On(solver.Cube).After(state));

            Assert.Equal(Permutation.Identity(solver.Cube.Facelets.Length), solved);
        }
    }

    [Fact]
    public void Solve_NoTwoMovesInARow_TurnOneLayer()
    {
        var solver = new LayerWordSolver(2, 1);
        var moves = solver.Solve(Scrambled(solver.Cube, new Random(Seed)));

        Assert.All(moves.Zip(moves.Skip(1)), pair => Assert.NotEqual((pair.First.Axis, pair.First.Layer), (pair.Second.Axis, pair.Second.Layer)));
        Assert.All(moves, move => Assert.InRange(move.QuarterTurns, 1, 3));
    }

    [Fact]
    public void Solve_TwoStickersSwapped_Throws() =>
        Assert.Throws<ArgumentException>(() => new LayerWordSolver(2, 0).Solve(Permutation.FromCycles(24, [0, 1])));

    private static Permutation Scrambled(RubiksCube cube, Random random) =>
        Enumerable.Range(0, ScrambleTurns).Aggregate(
            Permutation.Identity(cube.Facelets.Length),
            (state, _) => new LayerMove(random.Next(3), random.Next(cube.Side), random.Next(1, 4)).On(cube).After(state));
}
