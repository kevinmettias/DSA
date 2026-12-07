using System.Numerics;
using DSAExperimentation.Algorithms.PermutationGroups;
using DSAExperimentation.Domain.Games.TwistyPuzzles;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Tests.Domain.Games.TwistyPuzzles;

// The cube as cubers know it: 6n² stickers; every layer turn of order four; an odd cube's centers
// fixed by face turns; R U of order 105 and R U R' U' of order 6 on the 3x3x3; and the groups the
// face turns generate, by Schreier-Sims: the 24 rotations of a single cubie, the 2x2x2's 88,179,840
// arrangements (3,674,160 up to the whole cube's orientation), and the 3x3x3's
// 43,252,003,274,489,856,000.
public sealed partial class RubiksCubeTests
{
    private static readonly RubiksCube Classic = new(3);

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(5)]
    public void Facelets_AreSixTimesTheSideSquared(int side) =>
        Assert.Equal(6 * side * side, new RubiksCube(side).Facelets.Length);

    [Fact]
    public void LayerTurns_EachHaveOrderFour()
    {
        var cube = new RubiksCube(4);

        for (var axis = 0; axis < 3; axis++)
        {
            for (var layer = 0; layer < cube.Side; layer++)
            {
                Assert.Equal(4, PermutationCycles.Order(cube.LayerTurn(axis, layer, 1)));
            }
        }
    }

    [Fact]
    public void FaceTurns_OnAnOddCube_FixEveryCenter()
    {
        var centers = Enum.GetValues<CubeFace>().Select(CenterOf).ToArray();

        Assert.All(Classic.FaceTurns(), turn => Assert.All(centers, center => Assert.Equal(center, turn.Apply(center))));
    }

    [Fact]
    public void Sequences_RUAndTheSexyMove_HaveOrders105AndSix()
    {
        var right = Classic.FaceTurn(CubeFace.Right);
        var up = Classic.FaceTurn(CubeFace.Up);

        Assert.Equal(105, PermutationCycles.Order(up.After(right)));
        Assert.Equal(6, PermutationCycles.Order(up.Inverse().After(right.Inverse()).After(up).After(right)));
    }

    [Fact]
    public void FaceTurn_Clockwise_CarriesUpsFrontRowToTheLeft()
    {
        // U turns clockwise seen from above, so the front face's top row goes to the left face.
        var frontTopLeft = new Facelet(-2, 2, 2, CubeFace.Front);
        var image = Classic.Facelets[Classic.FaceTurn(CubeFace.Up).Apply(Classic.NumberOf(frontTopLeft))];

        Assert.Equal(CubeFace.Left, image.Face);
    }

    // L carries Up's left column to the front, D the front's bottom row to the right, and B the up
    // face's back row to the left, each clockwise as one looks at its own face.
    public static TheoryData<CubeFace, Facelet, CubeFace> FarSideTurns => new()
    {
        { CubeFace.Left, new Facelet(-2, 2, 0, CubeFace.Up), CubeFace.Front },
        { CubeFace.Down, new Facelet(0, -2, 2, CubeFace.Front), CubeFace.Right },
        { CubeFace.Back, new Facelet(0, 2, -2, CubeFace.Up), CubeFace.Left },
    };

    [Theory]
    [MemberData(nameof(FarSideTurns))]
    public void FaceTurn_ClockwiseSeenFromTheFace_OnTheFarSidesToo(CubeFace turned, Facelet sticker, CubeFace to)
    {
        var image = Classic.Facelets[Classic.FaceTurn(turned).Apply(Classic.NumberOf(sticker))];

        Assert.Equal(to, image.Face);
    }

    [Theory]
    [InlineData(1, "24")]
    [InlineData(2, "88179840")]
    [InlineData(3, "43252003274489856000")]
    public void FaceTurns_GenerateTheKnownGroups(int side, string order)
    {
        var cube = new RubiksCube(side);
        var chain = new StabilizerChain(cube.Facelets.Length, cube.FaceTurns());

        Assert.Equal(BigInteger.Parse(order), chain.Order);
    }

    private static int CenterOf(CubeFace face) => Classic.NumberOf(face switch
    {
        CubeFace.Right => new Facelet(2, 0, 0, face),
        CubeFace.Left => new Facelet(-2, 0, 0, face),
        CubeFace.Up => new Facelet(0, 2, 0, face),
        CubeFace.Down => new Facelet(0, -2, 0, face),
        CubeFace.Front => new Facelet(0, 0, 2, face),
        _ => new Facelet(0, 0, -2, face),
    });
}
