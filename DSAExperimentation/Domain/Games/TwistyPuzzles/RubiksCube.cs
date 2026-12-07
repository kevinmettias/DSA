using System.Collections.Immutable;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Domain.Games.TwistyPuzzles;

// The n by n by n cube as a permutation puzzle: its 6n² stickers numbered once, and every layer's
// quarter turn the permutation it makes of them. A layer is the cubies with one coordinate fixed, and
// turning it rotates each of its cubies, with its stickers, about that axis; so every move of every
// size of cube comes from one rotation of integer coordinates, with no table of which sticker goes
// where. A face turn is the outer layer turned clockwise as one looks at the face, the cubers' R, L,
// U, D, F and B. Two facts are not the same for every n: an odd cube's face centers never move under
// face turns, and an even cube has no fixed center, which is why its groups differ (the 2x2x2's face
// turns reach 88,179,840 arrangements counting the whole cube's 24 orientations).
/// <summary>The n by n by n cube's stickers, and the permutation each layer's quarter turn makes of them.</summary>
public sealed class RubiksCube
{
    private readonly Dictionary<Facelet, int> _numbers;

    /// <summary>Lays out a cube.</summary>
    /// <param name="side">The cube's side, one or more.</param>
    public RubiksCube(int side)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(side);
        Side = side;
        Facelets = [.. Stickers(side)];
        _numbers = Facelets.Select((facelet, number) => (facelet, number)).ToDictionary(pair => pair.facelet, pair => pair.number);
    }

    /// <summary>The cube's side.</summary>
    public int Side { get; }

    /// <summary>Every sticker, numbered by its place here: 6 times the side squared.</summary>
    public ImmutableArray<Facelet> Facelets { get; }

    private int Outer => Side - 1;

    /// <summary>Finds a sticker's number.</summary>
    /// <param name="facelet">A sticker of this cube.</param>
    /// <returns>Its number, its place in <see cref="Facelets"/>.</returns>
    public int NumberOf(Facelet facelet) => _numbers[facelet];

    /// <summary>Turns one layer a number of quarter turns anticlockwise as seen from the axis's positive end.</summary>
    /// <param name="axis">The axis the layer turns about: 0 for x, 1 for y, 2 for z.</param>
    /// <param name="layer">The layer, from 0 at the negative end to the side less one at the positive end.</param>
    /// <param name="quarterTurns">How many quarter turns; negative turns clockwise.</param>
    /// <returns>The permutation of the stickers: sticker i moves to place p(i).</returns>
    public Permutation LayerTurn(int axis, int layer, int quarterTurns)
    {
        var coordinate = (2 * layer) - Outer;
        var turns = ((quarterTurns % 4) + 4) % 4;
        var images = new int[Facelets.Length];

        for (var number = 0; number < Facelets.Length; number++)
        {
            var facelet = Facelets[number];
            var moved = facelet;

            if (Coordinate(facelet, axis) == coordinate)
            {
                for (var turn = 0; turn < turns; turn++)
                {
                    moved = QuarterTurn(moved, axis);
                }
            }

            images[number] = _numbers[moved];
        }

        return Permutation.FromImages(images);
    }

    /// <summary>Turns a face's outer layer a quarter turn clockwise as one looks at the face.</summary>
    /// <param name="face">The face.</param>
    /// <returns>The permutation of the stickers.</returns>
    public Permutation FaceTurn(CubeFace face)
    {
        var (axis, positive) = AxisOf(face);
        return LayerTurn(axis, positive ? Outer : 0, positive ? -1 : 1);
    }

    /// <summary>The six face turns, in <see cref="CubeFace"/>'s order: R, L, U, D, F, B.</summary>
    /// <returns>A new array of the six permutations.</returns>
    public Permutation[] FaceTurns() => [.. Enum.GetValues<CubeFace>().Select(FaceTurn)];

    private static IEnumerable<Facelet> Stickers(int side)
    {
        var outer = side - 1;

        for (var x = -outer; x <= outer; x += 2)
        {
            for (var y = -outer; y <= outer; y += 2)
            {
                for (var z = -outer; z <= outer; z += 2)
                {
                    foreach (var face in Enum.GetValues<CubeFace>())
                    {
                        var (axis, positive) = AxisOf(face);
                        var at = axis switch { 0 => x, 1 => y, _ => z };

                        if (at == (positive ? outer : -outer))
                        {
                            yield return new Facelet(x, y, z, face);
                        }
                    }
                }
            }
        }
    }

    private static (int Axis, bool Positive) AxisOf(CubeFace face) => ((int)face / 2, (int)face % 2 == 0);

    private static int Coordinate(Facelet facelet, int axis) => axis switch
    {
        0 => facelet.X,
        1 => facelet.Y,
        _ => facelet.Z,
    };

    // A quarter turn anticlockwise about the axis seen from its positive end: about x, (y, z) goes to
    // (-z, y); about y, (z, x) goes to (-x, z); about z, (x, y) goes to (-y, x). The sticker's face
    // turns with it.
    private static Facelet QuarterTurn(Facelet facelet, int axis) => axis switch
    {
        0 => new Facelet(facelet.X, -facelet.Z, facelet.Y, TurnFace(facelet.Face, axis)),
        1 => new Facelet(facelet.Z, facelet.Y, -facelet.X, TurnFace(facelet.Face, axis)),
        _ => new Facelet(-facelet.Y, facelet.X, facelet.Z, TurnFace(facelet.Face, axis)),
    };

    // The face a direction becomes under the same quarter turn: the unit vector rotated alike.
    private static CubeFace TurnFace(CubeFace face, int axis)
    {
        var (faceAxis, positive) = AxisOf(face);
        var sign = positive ? 1 : -1;
        var vector = faceAxis switch { 0 => (sign, 0, 0), 1 => (0, sign, 0), _ => (0, 0, sign) };
        var turned = QuarterTurnVector(vector, axis);
        return FaceOf(turned);
    }

    private static (int X, int Y, int Z) QuarterTurnVector((int X, int Y, int Z) vector, int axis) => axis switch
    {
        0 => (vector.X, -vector.Z, vector.Y),
        1 => (vector.Z, vector.Y, -vector.X),
        _ => (-vector.Y, vector.X, vector.Z),
    };

    private static CubeFace FaceOf((int X, int Y, int Z) unit) => unit switch
    {
        (1, 0, 0) => CubeFace.Right,
        (-1, 0, 0) => CubeFace.Left,
        (0, 1, 0) => CubeFace.Up,
        (0, -1, 0) => CubeFace.Down,
        (0, 0, 1) => CubeFace.Front,
        _ => CubeFace.Back,
    };
}
