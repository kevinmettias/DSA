using System.Runtime.InteropServices;
using DSAExperimentation.Operations.Monoids.Groups;

namespace DSAExperimentation.Transitions.Games;

// A heap's number is the minimum excludant of its moves' numbers, and a move that leaves several heaps is worth the
// exclusive or of theirs (the Sprague-Grundy theorem), so each heap needs only the smaller heaps' numbers and one pass
// upward fills the table: no position of more than one heap is ever built. SpragueGrundy finds the same numbers over the
// positions themselves, whose count grows exponentially with the heaps; this is the form specialized to games whose
// positions are sums of independent heaps, and a position's number is the nim-sum, the BitwiseXor group's combination, of
// its heaps' entries. Filling costs one pass over every move of every heap.
/// <summary>The Grundy numbers of a game's heaps up to a size, and of the positions made of them.</summary>
/// <typeparam name="TMoves">The game's moves.</typeparam>
/// <param name="largestHeap">The largest heap the table holds a number for, at least 0.</param>
public sealed class HeapGrundyTable<TMoves>(int largestHeap)
    where TMoves : struct, IHeapMoves
{
    private readonly int[] _numbers = Fill(largestHeap);

    /// <summary>The largest heap the table holds a number for.</summary>
    public int LargestHeap => _numbers.Length - 1;

    /// <summary>Finds a heap's Grundy number.</summary>
    /// <param name="heap">The heap's size, from 0 to <see cref="LargestHeap"/>.</param>
    /// <returns>The heap's Grundy number; 0 exactly when the player to move from it alone loses.</returns>
    public int NumberOf(int heap) => _numbers[heap];

    /// <summary>Finds the Grundy number of a position: the nim-sum of its heaps' numbers.</summary>
    /// <param name="heaps">The position's heap sizes, each from 0 to <see cref="LargestHeap"/>.</param>
    /// <returns>The position's Grundy number; 0 exactly when the player to move loses under normal play.</returns>
    public int NumberOf(ReadOnlySpan<int> heaps) => NimSum(_numbers, heaps);

    private static int[] Fill(int largestHeap)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(largestHeap);

        var numbers = new int[largestHeap + 1];
        var worth = new List<int>();

        for (var heap = 1; heap <= largestHeap; heap++)
        {
            worth.Clear();
            TMoves.AddWorth(heap, numbers, worth);
            numbers[heap] = MinimumExcludant.Of(CollectionsMarshal.AsSpan(worth));
        }

        return numbers;
    }

    private static int NimSum(ReadOnlySpan<int> numbers, ReadOnlySpan<int> heaps)
    {
        var sum = BitwiseXor<int>.Identity;

        foreach (var heap in heaps)
        {
            sum = BitwiseXor<int>.Combine(sum, numbers[heap]);
        }

        return sum;
    }
}
