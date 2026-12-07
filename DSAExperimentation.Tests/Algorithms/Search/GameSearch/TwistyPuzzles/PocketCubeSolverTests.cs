using DSAExperimentation.Algorithms.Search.GameSearch.TwistyPuzzles;
using DSAExperimentation.Domain.Games.TwistyPuzzles;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.TwistyPuzzles;

// The 2x2x2 cube's positions by distance in the half-turn metric are the known distribution, 1, 9, 54,
// 321, 1847, 9992, 50136, 227536, 870072, 1887748, 623800 and 2644, 3,674,160 in all, so God's number for
// it is 11. The solved cube needs no move; every scramble of all six faces is solved by as many moves
// as its distance, never more than 11 nor than the scramble's own length, leaving each face one color
// on RubiksCube's stickers; and a corner twisted in place, which no turning reaches, is refused.
public sealed partial class PocketCubeSolverTests
{
    private const int RandomScrambles = 200;
    private const int ScrambleLength = 25;

    private static readonly PocketCubeSolver Solver = new();
    private static readonly RubiksCube Cube = new(2);

    [Fact]
    public void PositionsByDistance_IsTheKnownDistributionUpToGodsNumber() =>
        Assert.Equal([1, 9, 54, 321, 1847, 9992, 50136, 227536, 870072, 1887748, 623800, 2644], Solver.PositionsByDistance.ToArray());

    [Fact]
    public void Solve_TheSolvedCube_NeedsNoMove() =>
        Assert.Empty(Solver.Solve(Permutation.Identity(Cube.Facelets.Length)));

    [Fact]
    public void Solve_RandomScrambles_LeaveEachFaceOneColorInTheFewestMoves()
    {
        var random = new Random(2026);
        var faces = Enum.GetValues<CubeFace>();

        for (var trial = 0; trial < RandomScrambles; trial++)
        {
            var length = random.Next(1, ScrambleLength + 1);
            var scramble = Enumerable.Range(0, length).Select(_ => new FaceMove(faces[random.Next(faces.Length)], random.Next(1, 4))).ToArray();
            var position = Played(Permutation.Identity(Cube.Facelets.Length), scramble);
            var solution = Solver.Solve(position);

            Assert.True(EachFaceIsOneColor(Played(position, solution)));
            Assert.Equal(Solver.Distance(position), solution.Length);
            Assert.InRange(solution.Length, 0, Math.Min(11, length));
        }
    }

    [Fact]
    public void Distance_ACornerTwistedInPlace_IsRefused()
    {
        // The up-right-front corner's three stickers cycled: one corner twisted, which no turning does.
        var stickers = Enumerable.Range(0, Cube.Facelets.Length).Where(number => Cube.Facelets[number] is { X: 1, Y: 1, Z: 1 }).ToArray();
        var twisted = Permutation.FromCycles(Cube.Facelets.Length, stickers);

        Assert.Throws<ArgumentException>(() => Solver.Distance(twisted));
    }

    private static Permutation Played(Permutation position, FaceMove[] moves) =>
        moves.Aggregate(position, (current, move) => move.On(Cube).After(current));

    // Every face's stickers, wherever they now are, look out of one face together.
    private static bool EachFaceIsOneColor(Permutation position) =>
        Enum.GetValues<CubeFace>().All(face =>
            Enumerable.Range(0, Cube.Facelets.Length)
                .Where(number => Cube.Facelets[number].Face == face)
                .Select(number => Cube.Facelets[position.Apply(number)].Face)
                .Distinct()
                .Count() == 1);
}
