using DSAExperimentation.Algorithms.Search.GameSearch.TwistyPuzzles;
using DSAExperimentation.Domain.Games.TwistyPuzzles;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.TwistyPuzzles;

// Two of four beads on a ring painted alike look six ways when any two may be swapped and four when the
// ring only turns; the moves' table agrees with painting the moved beads; and turning only the
// pocket cube's up and down faces, each of its two layers has its four turns.
public sealed partial class ColoringOrbitTests
{
    private static readonly Permutation Turn = Permutation.FromCycles(4, [0, 1, 2, 3]);
    private static readonly Permutation Swap = Permutation.FromCycles(4, [0, 1]);

    [Fact]
    public void Count_TwoAlikeOfFour_IsHowManyWaysTheMovesMakeThemLook()
    {
        Assert.Equal(6, new ColoringOrbit([1, 1, 0, 0], [Turn, Swap]).Count);
        Assert.Equal(4, new ColoringOrbit([1, 1, 0, 0], [Turn]).Count);
        Assert.Equal(1, new ColoringOrbit([0, 0, 0, 0], [Turn, Swap]).Count);
    }

    [Fact]
    public void Next_EveryMemberAndMove_IsTheLookOfTheMovedArrangement()
    {
        Permutation[] moves = [Turn, Swap];
        var orbit = new ColoringOrbit([1, 1, 0, 0], moves);
        var position = Permutation.Identity(4);
        var random = new Random(4);

        for (var step = 0; step < 100; step++)
        {
            Assert.True(orbit.TryFind(position, out var member));
            var move = random.Next(moves.Length);
            position = moves[move].After(position);
            Assert.True(orbit.TryFind(position, out var after));
            Assert.Equal(after, orbit.Next(member, move));
        }

        Assert.Equal(2, orbit.MoveCount);
    }

    [Fact]
    public void TryFind_ALookTheMovesNeverMake_IsNotFound()
    {
        Assert.False(new ColoringOrbit([1, 1, 0, 0], [Turn]).TryFind(Permutation.FromCycles(4, [1, 2]), out var member));
        Assert.Equal(-1, member);
    }

    [Fact]
    public void Count_ThePocketCubesTwoLayersTurned_IsFourTimesFour()
    {
        var cube = new RubiksCube(2);
        var corners = cube.Facelets.Select(facelet => (facelet.X, facelet.Y, facelet.Z)).Distinct().ToList();
        var orbit = new ColoringOrbit(cube.Facelets.Select(facelet => facelet.Face is CubeFace.Up or CubeFace.Down ? corners.IndexOf((facelet.X, facelet.Y, facelet.Z)) + 1 : 0),
            [cube.FaceTurn(CubeFace.Up), cube.FaceTurn(CubeFace.Down)]);

        Assert.Equal(16, orbit.Count);
    }
}
