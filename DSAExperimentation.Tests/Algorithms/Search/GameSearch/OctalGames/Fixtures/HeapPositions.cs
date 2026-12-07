using DSAExperimentation.Domain.Games.OctalGames;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.OctalGames.Fixtures;

// Every small position, and the position a move leaves, for the differential tests.
internal static class HeapPositions
{
    // Every multiset of at most mostHeaps heaps of 1 to largest counters, each once, smallest first,
    // the empty position included.
    public static IEnumerable<int[]> UpTo(int mostHeaps, int largest)
    {
        IEnumerable<int[]> Extend(int[] prefix, int smallest)
        {
            yield return prefix;

            if (prefix.Length == mostHeaps)
            {
                yield break;
            }

            for (var heap = smallest; heap <= largest; heap++)
            {
                foreach (var position in Extend([.. prefix, heap], heap))
                {
                    yield return position;
                }
            }
        }

        return Extend([], 1);
    }

    // The heaps after a move: the heap taken from is replaced by the nonzero heaps the option leaves.
    public static int[] After(int[] heaps, OctalMove move) =>
    [
        .. heaps.Where((_, index) => index != move.Heap),
        .. new[] { move.Option.Smaller, move.Option.Larger }.Where(heap => heap > 0),
    ];

    // Whether a move is one the code allows on the heap it names, its counters accounted for.
    public static bool IsLegal<TCode>(int[] heaps, OctalMove move)
        where TCode : struct, IOctalCode
    {
        var (take, smaller, larger) = move.Option;
        var heapsLeft = (smaller > 0 ? 1 : 0) + (larger > 0 ? 1 : 0);

        return move.Heap >= 0
            && move.Heap < heaps.Length
            && take + smaller + larger == heaps[move.Heap]
            && smaller <= larger
            && OctalGame<TCode>.Allows(heaps[move.Heap], take, heapsLeft);
    }
}
