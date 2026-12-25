using System.Numerics;
using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Transformations.LinearMaps.Fourier;

// SplitTransform with halves, without its recursion. Which value ends up where after all the splits is known from the
// start: the one whose place has the same digits in base two, read backwards. So the values are put there first, and
// lines of 2, 4, 8 and so on are joined from the bottom up.
/// <summary>Transforms a line whose length is a power of two, by joining halves from the bottom up.</summary>
/// <typeparam name="TArithmetic">The operations on the values.</typeparam>
/// <typeparam name="TValue">The type of the values.</typeparam>
public readonly struct HalvingInPlace<TArithmetic, TValue> : IFourierTransform<TValue>
    where TArithmetic : struct, IArithmetic<TValue>
{
    /// <inheritdoc/>
    public static bool Takes(int length) => BitOperations.IsPow2(length);

    /// <inheritdoc/>
    public static void Transform(ReadOnlySpan<TValue> input, int inputStep, ReadOnlySpan<TValue> roots, int rootStep, Span<TValue> output)
    {
        for (int index = 0, reversed = 0; index < output.Length; index++, reversed = NextReversed(reversed, output.Length))
        {
            output[reversed] = input[index * inputStep];
        }

        for (var block = 2; block <= output.Length; block <<= 1)
        {
            for (var start = 0; start < output.Length; start += block)
            {
                JoinHalves(output.Slice(start, block), roots, output.Length / block * rootStep);
            }
        }
    }

    private static void JoinHalves(Span<TValue> line, ReadOnlySpan<TValue> roots, int rootStep)
    {
        var half = line.Length / 2;

        for (var place = 0; place < half; place++)
        {
            var even = line[place];
            var odd = TArithmetic.Multiply(line[place + half], roots[place * rootStep]);

            line[place] = TArithmetic.Add(even, odd);
            line[place + half] = TArithmetic.Subtract(even, odd);
        }
    }

    // Adds one to a number whose digits are read from the other end.
    private static int NextReversed(int reversed, int length)
    {
        var digit = length >> 1;

        while ((reversed & digit) != 0)
        {
            reversed ^= digit;
            digit >>= 1;
        }

        return reversed | digit;
    }
}
