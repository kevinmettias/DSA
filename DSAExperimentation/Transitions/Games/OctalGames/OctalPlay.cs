using System.Diagnostics;
using DSAExperimentation.Domain.Games.OctalGames;

namespace DSAExperimentation.Transitions.Games.OctalGames;

// Strong play of an octal game under normal play, read off its Grundy numbers. A position is won for
// the player to move exactly when its nim-sum s is not zero, and then a winning move leaves nim-sum
// zero: some heap's number g has s's highest bit, so g XOR s is below g, and since g is the minimum
// excludant of that heap's options, an option worth exactly g XOR s exists. Playing it leaves every
// other heap as it was and that heap's part of the sum changed from g to g XOR s, which zeroes the
// sum. Bouton's strategy for Nim is the case where a heap's number is its size (NimPlay plays it with
// no table).
/// <summary>Finds a winning move in an octal game position under normal play.</summary>
/// <typeparam name="TCode">The game's code.</typeparam>
public static class OctalPlay<TCode>
    where TCode : struct, IOctalCode
{
    /// <summary>Finds a move that leaves the opponent a lost position, when there is one.</summary>
    /// <param name="heaps">The position's heap sizes, each no larger than the table's largest heap.</param>
    /// <param name="numbers">The game's Grundy numbers.</param>
    /// <param name="move">The winning move, the first in heap and option order; default when there is none.</param>
    /// <returns>Whether the player to move wins: whether the position's nim-sum is not zero.</returns>
    public static bool TryFindWinningMove(ReadOnlySpan<int> heaps, HeapGrundyTable<OctalHeapMoves<TCode>> numbers, out OctalMove move)
    {
        var sum = numbers.NumberOf(heaps);
        move = default;

        if (sum == 0)
        {
            return false;
        }

        for (var heap = 0; heap < heaps.Length; heap++)
        {
            var number = numbers.NumberOf(heaps[heap]);
            var target = number ^ sum;

            if (target < number)
            {
                move = new OctalMove(heap, OptionWorth(heaps[heap], target, numbers));
                return true;
            }
        }

        throw new UnreachableException("A nonzero nim-sum has a highest bit, which some heap's number holds.");
    }

    // A heap's first option worth the target, which exists for every target below the heap's number.
    private static OctalOption OptionWorth(int heap, int target, HeapGrundyTable<OctalHeapMoves<TCode>> numbers)
    {
        var options = new List<OctalOption>();
        OctalGame<TCode>.AddOptions(heap, options);

        foreach (var option in options)
        {
            if (numbers.NumberOf([option.Smaller, option.Larger]) == target)
            {
                return option;
            }
        }

        throw new UnreachableException("A heap's number is the minimum excludant of its options' numbers.");
    }
}
