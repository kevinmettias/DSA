using DSAExperimentation.Domain.Games.OctalGames;

namespace DSAExperimentation.Algorithms.Search.GameSearch.OctalGames;

// Misère play of an octal game: the player who makes the last move loses, so a player left without a
// move has won. Under misère play a position's heaps are not independent: its outcome is no function of
// the heaps' Grundy numbers in general, and only for Nim is there a closed form, Bouton's, which
// NimPlay plays; Conway's genus theory and Plambeck's misère quotients describe the structure without
// giving one. So the exact answer is a search over whole positions: a position is won for the player
// to move exactly when it has no move, or some move leads to a lost position. A position is a multiset
// of heaps, kept sorted with empty heaps dropped, and each one's outcome is remembered, so a position
// reached by two orders of moves is searched once. The search is exponential in the position in
// general, and answers small positions exactly.
/// <summary>Misère play of an octal game, by search over whole positions with each one's outcome remembered.</summary>
/// <typeparam name="TCode">The game's code, such as <see cref="Kayles"/>.</typeparam>
public sealed class OctalMisereSearch<TCode>
    where TCode : struct, IOctalCode
{
    private readonly Dictionary<string, bool> _wins = [];

    /// <summary>Says whether the player to move wins under misère play.</summary>
    /// <param name="heaps">The position's heaps; empty heaps and the order are ignored.</param>
    /// <returns>Whether the player to move can force the opponent to make the last move.</returns>
    public bool IsWin(ReadOnlySpan<int> heaps) => IsWin(Sorted(heaps));

    /// <summary>Finds a move that wins under misère play, when there is one.</summary>
    /// <param name="heaps">The position's heaps.</param>
    /// <param name="move">A winning move, its heap by place in the position; default when there is none.</param>
    /// <returns>Whether some move leaves the opponent lost; false for a lost position, and for a position with no move, which is won without one.</returns>
    public bool TryFindWinningMove(ReadOnlySpan<int> heaps, out OctalMove move)
    {
        var options = new List<OctalOption>();

        for (var heap = 0; heap < heaps.Length; heap++)
        {
            options.Clear();
            OctalGame<TCode>.AddOptions(heaps[heap], options);

            foreach (var option in options)
            {
                if (!IsWin(After(heaps, heap, option)))
                {
                    move = new OctalMove(heap, option);
                    return true;
                }
            }
        }

        move = default;
        return false;
    }

    private bool IsWin(int[] position)
    {
        var key = string.Join(',', position);

        if (!_wins.TryGetValue(key, out var win))
        {
            win = !HasMove(position) || TryFindWinningMove(position, out _);
            _wins[key] = win;
        }

        return win;
    }

    private static bool HasMove(int[] position)
    {
        var options = new List<OctalOption>();

        foreach (var heap in position)
        {
            OctalGame<TCode>.AddOptions(heap, options);
        }

        return options.Count > 0;
    }

    // The position after a move: the heap it takes from replaced by what the take leaves of it.
    private static int[] After(ReadOnlySpan<int> heaps, int heap, OctalOption option)
    {
        var next = new List<int>(heaps.Length + 1) { option.Smaller, option.Larger };

        for (var other = 0; other < heaps.Length; other++)
        {
            if (other != heap)
            {
                next.Add(heaps[other]);
            }
        }

        return Sorted([.. next]);
    }

    private static int[] Sorted(ReadOnlySpan<int> heaps)
    {
        var position = heaps.ToArray().Where(heap => heap > 0).ToArray();
        Array.Sort(position);
        return position;
    }
}
