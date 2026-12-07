using System.Globalization;

namespace DSAExperimentation.Domain.Games.TakeAndBreak;

// A take-and-break game's moves, from its code (ITakeAndBreakRule): the code is read once into a digit
// per take, from taking nothing to the longest take, and a move from a heap takes at most the heap,
// leaves what remains as a number of non-empty heaps its take's digit allows, every way of splitting
// the remainder into that many, each multiset of sizes once, and all different when the rules say so.
// A code is a broken definition, not input, so a malformed one fails when the rules are first asked:
// one that is not a hexadecimal digit, a point and hexadecimal digits, or one letting a take of nothing
// leave no heap or one heap, a move that would change nothing. How a strategy values heaps is
// Algorithms/Search/GameSearch/TakeAndBreak's.
/// <summary>A take-and-break game's moves, read from its code.</summary>
/// <typeparam name="TRule">The rules, such as <see cref="GrundysGame"/>.</typeparam>
public static class TakeAndBreak<TRule>
    where TRule : struct, ITakeAndBreakRule
{
    private const char Point = '.';
    private const int MostHeapsLeft = 3;
    private const int TakingNothingMustSplit = 0b0011;
    private const string MalformedMessage =
        "A take-and-break code is a hexadecimal digit, a point and hexadecimal digits, and taking nothing must leave two heaps or more.";

    private static readonly int[] Digits = Parse(TRule.Code);

    /// <summary>Gets the most counters a move may take.</summary>
    public static int LongestTake => Digits.Length - 1;

    /// <summary>Says whether a take may leave a number of heaps.</summary>
    /// <param name="take">How many counters the move takes, from zero.</param>
    /// <param name="heapsLeft">How many non-empty heaps it leaves.</param>
    /// <returns>Whether the take's digit has the bit for that many heaps.</returns>
    public static bool Allows(int take, int heapsLeft) =>
        (uint)take < (uint)Digits.Length && (uint)heapsLeft <= MostHeapsLeft && ((Digits[take] >> heapsLeft) & 1) != 0;

    /// <summary>Lists every move from a heap.</summary>
    /// <param name="heap">The heap's size.</param>
    /// <returns>A new list of the moves, by take and then by heaps left, each split once.</returns>
    public static List<TakeAndBreakOption> Options(int heap)
    {
        var splits = new Splits(TRule.HeapsLeftDiffer);

        for (var take = 0; take <= Math.Min(heap, LongestTake); take++)
        {
            for (var heaps = 0; heaps <= MostHeapsLeft; heaps++)
            {
                if (Allows(take, heaps))
                {
                    splits.Add(take, heap - take, heaps);
                }
            }
        }

        return splits.Options;
    }

    private static int[] Parse(string code)
    {
        var values = HexadecimalValues(DigitsOf(code));
        var isCode = values.Length > 0 && values.All(value => value >= 0) && (values[0] & TakingNothingMustSplit) == 0;

        return isCode ? values : throw new InvalidOperationException(MalformedMessage);
    }

    // The code's digits without its point, one before it and any after; empty when it is not so shaped.
    private static string DigitsOf(string code)
    {
        var halves = code.Split(Point);
        return halves.Length == 2 && halves[0].Length == 1 ? halves[0] + halves[1] : string.Empty;
    }

    // Each digit's value in hexadecimal, -1 for a character that is not a hexadecimal digit.
    private static int[] HexadecimalValues(string digits) =>
    [
        .. digits.Select(digit => int.TryParse(digit.ToString(), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var value) ? value : -1),
    ];

    // The splits of a remainder into a number of non-empty heaps, each multiset of sizes once, smallest
    // first, the sizes strictly rising when they must differ.
    private sealed class Splits(bool differ)
    {
        private readonly int[] _sizes = new int[MostHeapsLeft];

        public List<TakeAndBreakOption> Options { get; } = [];

        public void Add(int take, int remaining, int heaps) => Place(take, remaining, heaps, 0, 1);

        private void Place(int take, int remaining, int heaps, int placed, int smallest)
        {
            var toPlace = heaps - placed;

            if (toPlace == 0)
            {
                AddIfEmpty(take, remaining, placed);
                return;
            }

            if (toPlace == 1)
            {
                PlaceLast(take, remaining, placed, smallest);
                return;
            }

            for (var size = smallest; size * toPlace <= remaining; size++)
            {
                _sizes[placed] = size;
                Place(take, remaining - size, heaps, placed + 1, differ ? size + 1 : size);
            }
        }

        private void PlaceLast(int take, int remaining, int placed, int smallest)
        {
            if (remaining >= smallest)
            {
                _sizes[placed] = remaining;
                Options.Add(new TakeAndBreakOption(take, [.. _sizes.AsSpan(0, placed + 1)]));
            }
        }

        private void AddIfEmpty(int take, int remaining, int placed)
        {
            if (remaining == 0)
            {
                Options.Add(new TakeAndBreakOption(take, [.. _sizes.AsSpan(0, placed)]));
            }
        }
    }
}
