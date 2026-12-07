namespace DSAExperimentation.Algorithms.Search.GameSearch.TwistyPuzzles;

// A 2x2x2 position as two numbers: the seven movable corners' arrangement ranked in factorial base (its
// Lehmer code, 0 to 7! - 1), and their twists, the slot each corner's reference sticker occupies, read
// in base 3 (0 to 3^7 - 1). A move acts on each number alone, the corner it moves carrying its twist
// to a slot the move fixes, so each has a table of its own, 5,040 by 9 and 2,187 by 9.
/// <summary>The 2x2x2 cube's corner coordinates, an arrangement's rank and a twist code, and the moves' tables on them.</summary>
internal static class CornerCoordinates
{
    public const int Arrangements = 5040;
    public const int TwistCodes = 2187;
    private const int Corners = CornerFrame.MovableCorners;
    private const int Slots = 3;

    public static int IndexOf(int[] arrangement, int[] twists) => (Rank(arrangement) * TwistCodes) + Code(twists);

    public static int[,] ArrangementTable(MoveMap[] maps)
    {
        var table = new int[Arrangements, maps.Length];

        for (var rank = 0; rank < Arrangements; rank++)
        {
            var arrangement = Unrank(rank);

            for (var move = 0; move < maps.Length; move++)
            {
                var moved = new int[Corners];

                for (var position = 0; position < Corners; position++)
                {
                    moved[maps[move].Positions[position]] = arrangement[position];
                }

                table[rank, move] = Rank(moved);
            }
        }

        return table;
    }

    public static int[,] TwistTable(MoveMap[] maps)
    {
        var table = new int[TwistCodes, maps.Length];

        for (var code = 0; code < TwistCodes; code++)
        {
            var twists = Digits(code);

            for (var move = 0; move < maps.Length; move++)
            {
                var moved = new int[Corners];

                for (var position = 0; position < Corners; position++)
                {
                    moved[maps[move].Positions[position]] = maps[move].Slots[position][twists[position]];
                }

                table[code, move] = Code(moved);
            }
        }

        return table;
    }

    // Each position's count of later positions holding a smaller corner, read in factorial base.
    private static int Rank(int[] arrangement)
    {
        var rank = 0;

        for (var position = 0; position < Corners; position++)
        {
            var smallerLater = 0;

            for (var later = position + 1; later < Corners; later++)
            {
                smallerLater += arrangement[later] < arrangement[position] ? 1 : 0;
            }

            rank = (rank * (Corners - position)) + smallerLater;
        }

        return rank;
    }

    private static int[] Unrank(int rank)
    {
        var digits = new int[Corners];

        for (var position = Corners - 1; position >= 0; position--)
        {
            digits[position] = rank % (Corners - position);
            rank /= Corners - position;
        }

        var left = Enumerable.Range(0, Corners).ToList();
        var arrangement = new int[Corners];

        for (var position = 0; position < Corners; position++)
        {
            arrangement[position] = left[digits[position]];
            left.RemoveAt(digits[position]);
        }

        return arrangement;
    }

    private static int Code(int[] twists)
    {
        var code = 0;

        for (var position = Corners - 1; position >= 0; position--)
        {
            code = (code * Slots) + twists[position];
        }

        return code;
    }

    private static int[] Digits(int code)
    {
        var twists = new int[Corners];

        for (var position = 0; position < Corners; position++)
        {
            twists[position] = code % Slots;
            code /= Slots;
        }

        return twists;
    }
}
