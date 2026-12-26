using DSAExperimentation.Domain.Games.TakeAndBreak;
using DSAExperimentation.Operations.Monoids.Groups;

namespace DSAExperimentation.Transitions.Games.TakeAndBreak;

// An octal code is a take-and-break code whose digits stop at 7 and whose takes take a counter, and on those this agrees
// with OctalHeapMoves; it goes past them to the hexadecimal games, three heaps left, and to Grundy's game, a split into
// unequal heaps taking nothing. A table of these costs a square of the largest heap for a code that leaves two heaps and
// a cube for one that leaves three.
/// <summary>The moves of a take-and-break game.</summary>
/// <typeparam name="TRule">The rules, such as <see cref="GrundysGame"/>.</typeparam>
public readonly struct TakeAndBreakHeapMoves<TRule> : IHeapMoves
    where TRule : struct, ITakeAndBreakRule
{
    /// <inheritdoc/>
    public static void AddWorth(int heap, ReadOnlySpan<int> numbers, List<int> worth)
    {
        ArgumentNullException.ThrowIfNull(worth);

        foreach (var option in TakeAndBreak<TRule>.Options(heap))
        {
            var sum = BitwiseXor<int>.Identity;

            foreach (var left in option.HeapsLeft)
            {
                sum = BitwiseXor<int>.Combine(sum, numbers[left]);
            }

            worth.Add(sum);
        }
    }
}
