using System.Numerics;
using DSAExperimentation.Domain.Games.Hex;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.Hex;

// Hex positions reached by random play, and their true values by a plain search that asks HexBoard
// itself who has won: the oracle the connection search is held to, sharing none of its masks.
internal sealed class HexPositions(int side)
{
    private readonly HexGame _game = new(new HexBoard(side));
    private readonly Dictionary<HexPosition, bool> _moverWins = [];

    public HexPosition Played(int stones, Random random)
    {
        while (true)
        {
            var state = default(HexPosition);

            while (BitOperations.PopCount(state.Occupied) < stones && _game.MoveCount(state) > 0)
            {
                state = _game.Next(state, random.Next(_game.MoveCount(state)));
            }

            if (_game.MoveCount(state) > 0)
            {
                return state;
            }
        }
    }

    public bool MoverWins(HexPosition state)
    {
        if (_moverWins.TryGetValue(state, out var known))
        {
            return known;
        }

        var wins = Enumerable.Range(0, _game.MoveCount(state)).Any(move => !MoverWins(_game.Next(state, move)));
        _moverWins[state] = wins;

        return wins;
    }

    public HexPosition Next(HexPosition state, int move) => _game.Next(state, move);

    public int MoveCount(HexPosition state) => _game.MoveCount(state);
}
