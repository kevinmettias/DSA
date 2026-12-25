using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Transformations.LinearMaps.Fourier;

// The powers of a root of order two are 1 and -1, so the two results are a sum and a difference, and no product is left.
/// <summary>The transform of two values: their sum and their difference.</summary>
/// <typeparam name="TArithmetic">The operations on the values.</typeparam>
/// <typeparam name="TValue">The type of the values.</typeparam>
public readonly struct TwoPointTransform<TArithmetic, TValue> : IFixedFourierTransform<TValue>
    where TArithmetic : struct, IArithmetic<TValue>
{
    /// <inheritdoc/>
    public static int Length => 2;

    /// <inheritdoc/>
    public static bool Takes(int length) => length == Length;

    /// <inheritdoc/>
    public static void Transform(ReadOnlySpan<TValue> input, int inputStep, ReadOnlySpan<TValue> roots, int rootStep, Span<TValue> output)
    {
        var (first, second) = (input[0], input[inputStep]);

        output[0] = TArithmetic.Add(first, second);
        output[1] = TArithmetic.Subtract(first, second);
    }
}
