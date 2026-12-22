using System.Runtime.InteropServices;
using DSAExperimentation.Domain.Games.TakeAndBreak;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Domain.Mathematics.Algebra;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Algorithms.Search.GameSearch.TakeAndBreak;

// The Grundy numbers of a take-and-break game's heaps, filled smallest first, as OctalGrundyTable fills
// an octal game's: a heap's number is the minimum excludant of its options' numbers, and an option's is
// the nim-sum of the heaps it leaves, all smaller, so one pass upward fills the table. An octal code is
// a take-and-break code whose digits stop at 7 and whose takes take a counter, and on those this agrees
// with OctalGrundyTable; it goes past them to the hexadecimal games, three heaps left, and to Grundy's
// game, a split into unequal heaps taking nothing. Filling costs one pass over every option of every
// heap: quadratic in the largest heap for a code leaving two heaps, cubic for one leaving three.
/// <summary>The Grundy numbers of a take-and-break game's heaps up to a largest heap, and of positions made of them.</summary>
/// <typeparam name="TRule">The rules, such as <see cref="GrundysGame"/>.</typeparam>
/// <param name="largestHeap">The largest heap to number, at least 0.</param>
public sealed class TakeAndBreakGrundyTable<TRule>(int largestHeap)
    where TRule : struct, ITakeAndBreakRule
{
    private readonly int[] _numbers = Fill(largestHeap);

    /// <summary>Gets the largest heap the table numbers.</summary>
    public int LargestHeap => _numbers.Length - 1;

    /// <summary>Gets a heap's Grundy number.</summary>
    /// <param name="heap">The heap's size, at most <see cref="LargestHeap"/>.</param>
    /// <returns>Its number; 0 exactly when the player to move from it alone loses.</returns>
    public int NumberOf(int heap) => _numbers[heap];

    /// <summary>Gets a position's Grundy number: the nim-sum of its heaps'.</summary>
    /// <param name="heaps">The position's heaps, each at most <see cref="LargestHeap"/>.</param>
    /// <returns>Its number; 0 exactly when the player to move loses.</returns>
    public int NumberOf(ReadOnlySpan<int> heaps)
    {
        var sum = BitwiseXor<int>.Identity;

        foreach (var heap in heaps)
        {
            sum = BitwiseXor<int>.Combine(sum, _numbers[heap]);
        }

        return sum;
    }

    private static int[] Fill(int largestHeap)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(largestHeap);

        var numbers = new int[largestHeap + 1];
        var optionNumbers = new List<int>();

        for (var heap = 1; heap <= largestHeap; heap++)
        {
            optionNumbers.Clear();

            foreach (var option in TakeAndBreak<TRule>.Options(heap))
            {
                optionNumbers.Add(option.HeapsLeft.Aggregate(BitwiseXor<int>.Identity, (sum, left) => BitwiseXor<int>.Combine(sum, numbers[left])));
            }

            numbers[heap] = MinimumExcludant.Of(CollectionsMarshal.AsSpan(optionNumbers));
        }

        return numbers;
    }
}
