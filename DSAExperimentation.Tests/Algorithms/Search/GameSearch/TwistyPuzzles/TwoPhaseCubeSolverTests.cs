using DSAExperimentation.Algorithms.Search.GameSearch.TwistyPuzzles;
using DSAExperimentation.Domain.Games.TwistyPuzzles;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.TwistyPuzzles;

// Solutions are played back on RubiksCube's own stickers. A position a few random turns from solved is
// solved in as few, and no solution is claimed below its distance, which breadth-first search from the
// solved cube gives for the first five moves; a cube scrambled at length takes 22 moves at most.
public sealed partial class TwoPhaseCubeSolverTests
{
    private const int Seed = 1992;
    private const int Quick = 22;

    private static readonly Lazy<TwoPhaseCubeSolver> Solver = new(() => new());
    private static readonly RubiksCube Cube = new(3);
    private static readonly FaceMove[] Moves =
        [.. Enum.GetValues<CubeFace>().SelectMany(face => Enumerable.Range(1, 3).Select(turns => new FaceMove(face, turns)))];

    [Fact]
    public void TrySolve_LongScrambles_AreSolvedInTwentyTwoMoves()
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < 10; trial++)
        {
            var position = Scrambled(60, random);

            Assert.True(Solver.Value.TrySolve(position, Quick, out var solution));
            Assert.InRange(solution.Length, 1, Quick);
            Assert.Equal(Permutation.Identity(54), Played(position, solution));
        }
    }

    [Fact]
    public void TrySolve_PositionsAtAKnownDistance_AreSolvedInExactlyThatAndNoFewer()
    {
        // The positions by distance: 1, 18, 243, 3,240 and so on (Rokicki and others' counts).
        var rings = RingsFromSolved(3);

        Assert.Equal([1, 18, 243, 3240], rings.Select(ring => ring.Count));

        foreach (var (position, distance) in rings.SelectMany((ring, distance) => ring.Where((_, index) => index % 97 == 0).Select(position => (position, distance))))
        {
            Assert.True(Solver.Value.TrySolve(position, distance, out var solution));
            Assert.Equal(distance, solution.Length);
            Assert.Equal(Permutation.Identity(54), Played(position, solution));
            Assert.False(distance > 0 && Solver.Value.TrySolve(position, distance - 1, out _));
        }
    }

    [Fact]
    public void TrySolve_WithoutALimitWorthTheName_SolvesAnyPosition()
    {
        var position = Scrambled(60, new Random(Seed + 1));

        Assert.True(Solver.Value.TrySolve(position, TwoPhaseCubeSolver.EnoughForAny, out var solution));
        Assert.Equal(Permutation.Identity(54), Played(position, solution));
    }

    [Fact]
    public void TrySolve_ATwistedCorner_Throws()
    {
        // One corner's three stickers turned in place, which no turning does.
        int[] corner = [.. Cube.Facelets.Select((facelet, number) => (facelet, number)).Where(pair => pair.facelet is { X: 2, Y: 2, Z: 2 }).Select(pair => pair.number)];

        Assert.Throws<ArgumentException>(() => Solver.Value.TrySolve(Permutation.FromCycles(54, corner), Quick, out _));
        Assert.Throws<ArgumentOutOfRangeException>(() => Solver.Value.TrySolve(Permutation.Identity(54), -1, out _));
    }

    private static Permutation Scrambled(int turns, Random random) =>
        Played(Permutation.Identity(54), Enumerable.Range(0, turns).Select(_ => Moves[random.Next(Moves.Length)]));

    private static Permutation Played(Permutation position, IEnumerable<FaceMove> moves) =>
        moves.Aggregate(position, (state, move) => move.On(Cube).After(state));

    private static List<List<Permutation>> RingsFromSolved(int farthest)
    {
        Permutation[] turns = [.. Moves.Select(move => move.On(Cube))];
        var rings = new List<List<Permutation>> { new() { Permutation.Identity(54) } };
        var seen = rings[0].ToHashSet();

        for (var distance = 1; distance <= farthest; distance++)
        {
            rings.Add([.. rings[^1].SelectMany(position => turns.Select(turn => turn.After(position))).Where(seen.Add)]);
        }

        return rings;
    }
}
