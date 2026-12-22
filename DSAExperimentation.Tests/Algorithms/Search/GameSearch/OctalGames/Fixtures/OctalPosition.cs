using DSAExperimentation.Domain.Games.OctalGames;
using DSAExperimentation.Domain.Mathematics.Algebra;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.OctalGames.Fixtures;

// A whole octal game position, every heap at once, as an impartial and an alternating game, so the
// generic solvers value it with no use of the Sprague-Grundy sum: SpragueGrundy takes the mex over the
// positions themselves, and Negamax plays out normal or misere play. Its moves are written from the
// code's digit bits directly, every split point in both orders, and use neither OctalGame.Allows nor
// AddOptions, so the reference shares no code with what it checks. A position is its nonzero heaps,
// largest first, four bits each, so heaps hold at most fifteen counters and a position at most
// sixteen heaps.
internal readonly struct OctalPosition<TCode>(bool misere) : IImpartialGame<ulong>, IAlternatingGame<ulong, int>
    where TCode : struct, IOctalCode
{
    private const int BitsPerHeap = 4;
    private const int HeapMask = (1 << BitsPerHeap) - 1;
    private const int Win = 1;
    private const int Loss = -1;

    public static ulong Pack(IEnumerable<int> heaps)
    {
        var state = 0UL;

        foreach (var heap in heaps.Where(heap => heap > 0).OrderBy(heap => heap))
        {
            state = (state << BitsPerHeap) | (uint)heap;
        }

        return state;
    }

    public static List<int> Unpack(ulong state)
    {
        var heaps = new List<int>();

        for (; state != 0; state >>= BitsPerHeap)
        {
            heaps.Add((int)(state & HeapMask));
        }

        return heaps;
    }

    public int MoveCount(ulong state) => Options(state).Count;

    public ulong Next(ulong state, int move) => Options(state)[move];

    public int Gain(ulong state, int move) => 0;

    // Under normal play the player left without a move loses; under misere play they win, since the
    // opponent took the last counter.
    public int ValueWhenOver(ulong state) => misere ? Win : Loss;

    private static List<ulong> Options(ulong state)
    {
        var heaps = Unpack(state);
        var options = new List<ulong>();

        for (var chosen = 0; chosen < heaps.Count; chosen++)
        {
            var others = heaps.Where((_, index) => index != chosen).ToList();
            var heap = heaps[chosen];

            for (var take = 1; take <= heap && take <= TCode.LongestTake; take++)
            {
                var digit = (int)TCode.DigitOf(take);
                var rest = heap - take;

                if (rest == 0 && (digit & 1) != 0)
                {
                    options.Add(Pack(others));
                }

                if (rest >= 1 && (digit & 2) != 0)
                {
                    options.Add(Pack([.. others, rest]));
                }

                for (var left = 1; rest >= 2 && (digit & 4) != 0 && left < rest; left++)
                {
                    options.Add(Pack([.. others, left, rest - left]));
                }
            }
        }

        return options;
    }
}
