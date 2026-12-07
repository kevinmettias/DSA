namespace DSAExperimentation.Domain.Games.OctalGames;

// Whether a move is legal in an octal game, and every option a heap has. A legal move takes between one
// counter and the code's longest take from one heap, no more than the heap holds, and leaves what
// remains as a number of non-empty heaps that the code's digit for the take allows. Leaving no heap means
// the take empties the heap; one heap needs a counter to remain; two heaps need two, and the remainder
// may split at any point, each unordered pair of sizes once. This is the game's *what* (ARCHITECTURE
// §17.6); how a strategy values heaps or chooses a move is Algorithms/Search/GameSearch/OctalGames's.
/// <summary>The rules of an octal game: which takes from a heap are legal, and what each leaves.</summary>
/// <typeparam name="TCode">The game's code, such as <see cref="Nim"/> or <see cref="Kayles"/>.</typeparam>
public static class OctalGame<TCode>
    where TCode : struct, IOctalCode
{
    private const int NoHeap = 0;
    private const int OneHeap = 1;
    private const int TwoHeaps = 2;

    /// <summary>Finds whether a move is legal.</summary>
    /// <param name="heap">The size of the heap the move takes from.</param>
    /// <param name="take">How many counters the move takes.</param>
    /// <param name="heapsLeft">How many non-empty heaps the move leaves in place of the one it took from.</param>
    /// <returns>Whether the code allows taking <paramref name="take"/> from <paramref name="heap"/> and leaving <paramref name="heapsLeft"/> heaps.</returns>
    public static bool Allows(int heap, int take, int heapsLeft)
    {
        if (take < 1 || take > heap || take > TCode.LongestTake)
        {
            return false;
        }

        var remaining = heap - take;
        var remainderFits = heapsLeft == NoHeap ? remaining == 0 : remaining >= heapsLeft;

        return remainderFits && TCode.DigitOf(take).Allows(heapsLeft);
    }

    /// <summary>Adds every legal option of a heap to a list, by take, then by heaps left, then by the smaller heap.</summary>
    /// <param name="heap">The heap's size.</param>
    /// <param name="options">The list the options are added to; what it already holds stays.</param>
    public static void AddOptions(int heap, List<OctalOption> options)
    {
        var longest = Math.Min(heap, TCode.LongestTake);

        for (var take = 1; take <= longest; take++)
        {
            var remaining = heap - take;

            if (Allows(heap, take, NoHeap))
            {
                options.Add(new OctalOption(take, 0, 0));
            }

            if (Allows(heap, take, OneHeap))
            {
                options.Add(new OctalOption(take, 0, remaining));
            }

            if (Allows(heap, take, TwoHeaps))
            {
                for (var smaller = 1; smaller <= remaining / TwoHeaps; smaller++)
                {
                    options.Add(new OctalOption(take, smaller, remaining - smaller));
                }
            }
        }
    }
}
