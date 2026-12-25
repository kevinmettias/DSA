using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Transformations.LinearMaps.Fourier;

/// <summary>Works out each result as the sum that defines it: any length, and its square in products.</summary>
/// <typeparam name="TArithmetic">The operations on the values.</typeparam>
/// <typeparam name="TValue">The type of the values.</typeparam>
public readonly struct FourierByDefinition<TArithmetic, TValue> : IFourierTransform<TValue>
    where TArithmetic : struct, IArithmetic<TValue>
{
    /// <inheritdoc/>
    public static bool Takes(int length) => length > 0;

    /// <inheritdoc/>
    public static void Transform(ReadOnlySpan<TValue> input, int inputStep, ReadOnlySpan<TValue> roots, int rootStep, Span<TValue> output)
    {
        var length = output.Length;

        for (var frequency = 0; frequency < length; frequency++)
        {
            var (sum, power) = (TArithmetic.Zero, 0);

            for (var place = 0; place < length; place++)
            {
                sum = TArithmetic.Add(sum, TArithmetic.Multiply(input[place * inputStep], roots[power * rootStep]));
                power += frequency;
                power -= power < length ? 0 : length;
            }

            output[frequency] = sum;
        }
    }
}
