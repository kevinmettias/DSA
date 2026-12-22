using System.Runtime.InteropServices;
using DSAExperimentation.Domain.Games.OctalGames;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Domain.Mathematics.Algebra;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Algorithms.Search.GameSearch.OctalGames;

// The Grundy numbers of an octal game's heaps, filled smallest first. A heap's number is the minimum
// excludant of its options' numbers, and an option leaving two heaps is worth the exclusive or of
// theirs (the Sprague-Grundy theorem), so each heap needs only the smaller heaps' numbers and one pass
// upward fills the table: no position of more than one heap is ever built. SpragueGrundy finds the same
// numbers over the positions themselves, whose count grows exponentially with the heaps; this is the
// form specialized to games whose positions are sums of independent heaps, and a position's number is
// the nim-sum, the BitwiseXor group's combination, of its heaps' entries. Filling costs one pass over
// every option of every heap, quadratic in the largest heap for a code that splits, and the options
// are gathered in two lists the fill reuses.
/// <summary>The Grundy numbers of an octal game's heaps up to a size, and of positions made of them.</summary>
/// <typeparam name="TCode">The game's code.</typeparam>
/// <param name="largestHeap">The largest heap the table holds a number for; zero or more.</param>
public sealed class OctalGrundyTable<TCode>(int largestHeap)
    where TCode : struct, IOctalCode
{
    private readonly int[] _numbers = Fill(largestHeap);

    /// <summary>The largest heap the table holds a number for.</summary>
    public int LargestHeap => _numbers.Length - 1;

    /// <summary>Finds a heap's Grundy number.</summary>
    /// <param name="heap">The heap's size, from 0 to <see cref="LargestHeap"/>.</param>
    /// <returns>The heap's Grundy number; zero exactly when the player to move from it alone loses.</returns>
    public int NumberOf(int heap) => _numbers[heap];

    /// <summary>Finds the Grundy number of a position: the nim-sum of its heaps' numbers.</summary>
    /// <param name="heaps">The position's heap sizes, each from 0 to <see cref="LargestHeap"/>.</param>
    /// <returns>The position's Grundy number; zero exactly when the player to move loses under normal play.</returns>
    public int NumberOf(ReadOnlySpan<int> heaps)
    {
        var sum = BitwiseXor<int>.Identity;

        foreach (var heap in heaps)
        {
            sum = BitwiseXor<int>.Combine(sum, _numbers[heap]);
        }

        return sum;
    }

    /// <summary>Finds a heap's Grundy number when an option leaves its heaps: the nim-sum of their numbers.</summary>
    /// <param name="option">An option of a heap no larger than <see cref="LargestHeap"/>.</param>
    /// <returns>The number of the heaps the option leaves.</returns>
    public int NumberOf(OctalOption option) =>
        BitwiseXor<int>.Combine(_numbers[option.Smaller], _numbers[option.Larger]);

    private static int[] Fill(int largestHeap)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(largestHeap);

        var numbers = new int[largestHeap + 1];
        var options = new List<OctalOption>();
        var optionNumbers = new List<int>();

        for (var heap = 1; heap <= largestHeap; heap++)
        {
            options.Clear();
            optionNumbers.Clear();
            OctalGame<TCode>.AddOptions(heap, options);

            foreach (var option in options)
            {
                optionNumbers.Add(numbers[option.Smaller] ^ numbers[option.Larger]);
            }

            numbers[heap] = MinimumExcludant.Of(CollectionsMarshal.AsSpan(optionNumbers));
        }

        return numbers;
    }
}
