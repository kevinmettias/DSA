using System.Diagnostics;
using DSAExperimentation.Domain.Games.OctalGames;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Algorithms.Search.GameSearch.OctalGames;

// Bouton's strong play of Nim (1901), in closed form, since a Nim heap's Grundy number is its size. Under
// normal play the player to move wins exactly when the heaps' sizes exclusive-or to a nonzero s, and
// wins by shrinking a heap h whose size has s's highest bit to h XOR s; OctalPlay<Nim> finds the same
// moves through a table. Under misere play, where whoever takes the last counter loses, Bouton's rule
// differs only at the end: while two or more heaps hold more than one counter, play as in normal play;
// once a move would leave none, leave an odd number of one-counter heaps instead. So a position with
// a heap larger than one is won exactly when s is not zero, and one with none exactly when it holds
// an even number of one-counter heaps. No such closed form holds for octal games in general, whose
// misere play needs the whole game graph.
/// <summary>Bouton's winning moves in Nim, under normal and misere play, with no table.</summary>
public static class NimPlay
{
    /// <summary>Finds a move that leaves the opponent a lost position under normal play, when there is one.</summary>
    /// <param name="heaps">The position's heap sizes.</param>
    /// <param name="move">The winning move, on the first heap that has one; default when there is none.</param>
    /// <returns>Whether the player to move wins: whether the sizes' exclusive or is not zero.</returns>
    public static bool TryFindWinningMove(ReadOnlySpan<int> heaps, out OctalMove move)
    {
        var sum = NimSum(heaps);
        move = default;

        if (sum == 0)
        {
            return false;
        }

        for (var heap = 0; heap < heaps.Length; heap++)
        {
            if ((heaps[heap] ^ sum) < heaps[heap])
            {
                move = ShrinkTo(heap, heaps[heap], heaps[heap] ^ sum);
                return true;
            }
        }

        throw new UnreachableException("A nonzero exclusive or has a highest bit, which some heap's size holds.");
    }

    /// <summary>Finds a move that leaves the opponent a lost position under misere play, when there is one.</summary>
    /// <param name="heaps">The position's heap sizes.</param>
    /// <param name="move">The winning move; default when there is none.</param>
    /// <returns>
    /// Whether the player to move has a winning move: false when they lose with best play, and false
    /// when no counter is left, which under misere play means the opponent took the last and lost.
    /// </returns>
    public static bool TryFindMisereWinningMove(ReadOnlySpan<int> heaps, out OctalMove move)
    {
        var largeHeaps = 0;
        var largeHeap = -1;
        var singles = 0;
        var firstSingle = -1;

        for (var heap = 0; heap < heaps.Length; heap++)
        {
            if (heaps[heap] > 1)
            {
                largeHeaps++;
                largeHeap = heap;
            }
            else if (heaps[heap] == 1)
            {
                singles++;
                firstSingle = firstSingle < 0 ? heap : firstSingle;
            }
        }

        if (largeHeaps > 1)
        {
            return TryFindWinningMove(heaps, out move);
        }

        // At most one heap holds more than one counter, so the winner leaves an odd number of singles:
        // the large heap shrinks to one or to none, or else one single goes from an even number.
        var singlesEven = singles % 2 == 0;
        var takesASingle = singlesEven && singles > 0;
        move = largeHeaps == 1
            ? ShrinkTo(largeHeap, heaps[largeHeap], singlesEven ? 1 : 0)
            : takesASingle ? ShrinkTo(firstSingle, 1, 0) : default;

        return largeHeaps == 1 || takesASingle;
    }

    private static int NimSum(ReadOnlySpan<int> heaps)
    {
        var sum = BitwiseXor<int>.Identity;

        foreach (var heap in heaps)
        {
            sum = BitwiseXor<int>.Combine(sum, heap);
        }

        return sum;
    }

    // Shrinks a heap to a smaller size: the take is the difference, and a size of zero leaves no heap.
    private static OctalMove ShrinkTo(int heap, int size, int newSize) =>
        new(heap, new OctalOption(size - newSize, 0, newSize));
}
