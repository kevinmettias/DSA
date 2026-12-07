using DSAExperimentation.Domain.Games.TwistyPuzzles;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Algorithms.Search.GameSearch.TwistyPuzzles;

// The 2x2x2 cube's eight corners as positions, each with its three stickers' places as slots: first the
// one on the up or down face, then the right or left, then the front or back. The corner where left,
// down and back meet is the last, the one the right, up and front faces never move; the other seven are
// numbered as RubiksCube lists their stickers. A corner is named for its home position, and where it
// is is the position and slot its reference sticker, the one in slot 0 at home, now occupies.
/// <summary>The 2x2x2 cube's corner positions and sticker slots, and a position's corners read from its stickers.</summary>
internal sealed class CornerFrame
{
    public const int MovableCorners = 7;
    private const int FixedCorner = 7;

    private readonly int[][] _slots;
    private readonly (int Position, int Slot)[] _places;

    public CornerFrame(RubiksCube cube)
    {
        _slots =
        [
            .. cube.Facelets
                .Select((facelet, number) => (facelet, number))
                .GroupBy(pair => (pair.facelet.X, pair.facelet.Y, pair.facelet.Z))
                .OrderBy(corner => corner.Key == (-1, -1, -1) ? 1 : 0)
                .Select(corner => corner.OrderBy(pair => SlotOrder(pair.facelet.Face)).Select(pair => pair.number).ToArray()),
        ];
        _places = new (int, int)[cube.Facelets.Length];

        for (var position = 0; position < _slots.Length; position++)
        {
            for (var slot = 0; slot < _slots[position].Length; slot++)
            {
                _places[_slots[position][slot]] = (position, slot);
            }
        }
    }

    // Where a move takes each movable corner's position, and each slot of it.
    public MoveMap MapOf(Permutation move)
    {
        var positions = new int[MovableCorners];
        var slots = new int[MovableCorners][];

        for (var position = 0; position < MovableCorners; position++)
        {
            slots[position] = [.. _slots[position].Select(sticker => _places[move.Apply(sticker)].Slot)];
            positions[position] = _places[move.Apply(_slots[position][0])].Position;
        }

        return positions.Contains(FixedCorner)
            ? throw new InvalidOperationException("A move of the right, up or front face leaves the left-down-back corner where it is.")
            : new MoveMap(positions, slots);
    }

    public bool HoldsTheFixedCornerHome(Permutation state) => _slots[FixedCorner].All(sticker => state.Apply(sticker) == sticker);

    // With the fixed corner home: each movable corner's position and twist, as coordinates.
    public int IndexOf(Permutation state)
    {
        var arrangement = new int[MovableCorners];
        var twists = new int[MovableCorners];

        for (var corner = 0; corner < MovableCorners; corner++)
        {
            var (position, slot) = _places[state.Apply(_slots[corner][0])];
            arrangement[position] = corner;
            twists[position] = slot;
        }

        return CornerCoordinates.IndexOf(arrangement, twists);
    }

    // The up or down face's sticker first, then the right or left's, then the front or back's.
    private static int SlotOrder(CubeFace face) => ((int)face / 2) switch
    {
        1 => 0,
        0 => 1,
        _ => 2,
    };
}
