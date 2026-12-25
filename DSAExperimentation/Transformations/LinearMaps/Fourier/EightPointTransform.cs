using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Transformations.LinearMaps.Fourier;

// Not written by hand: dotnet run --project DSAExperimentation.Learning -- specialize
// It is what SplitTransform does with 8 values and TwoPointTransform for both of its parts. The transform was run on
// formulas, what came out more than once is worked out once, and the products by 1 are left out.
/// <summary>The transform of 8 values written out, with 24 sums and differences and 5 products.</summary>
/// <typeparam name="TArithmetic">The operations on the values.</typeparam>
/// <typeparam name="TValue">The type of the values.</typeparam>
public readonly struct EightPointTransform<TArithmetic, TValue> : IFixedFourierTransform<TValue>
    where TArithmetic : struct, IArithmetic<TValue>
{
    /// <inheritdoc/>
    public static int Length => 8;

    /// <inheritdoc/>
    public static bool Takes(int length) => length == Length;

    /// <inheritdoc/>
    public static void Transform(ReadOnlySpan<TValue> input, int inputStep, ReadOnlySpan<TValue> roots, int rootStep, Span<TValue> output)
    {
        var value0 = input[0];
        var value4 = input[4 * inputStep];
        var sum1 = TArithmetic.Add(value0, value4);
        var value2 = input[2 * inputStep];
        var value6 = input[6 * inputStep];
        var sum2 = TArithmetic.Add(value2, value6);
        var sum3 = TArithmetic.Add(sum1, sum2);
        var value1 = input[inputStep];
        var value5 = input[5 * inputStep];
        var sum4 = TArithmetic.Add(value1, value5);
        var value3 = input[3 * inputStep];
        var value7 = input[7 * inputStep];
        var sum5 = TArithmetic.Add(value3, value7);
        var sum6 = TArithmetic.Add(sum4, sum5);
        var sum7 = TArithmetic.Add(sum3, sum6);
        var sum8 = TArithmetic.Subtract(value0, value4);
        var sum9 = TArithmetic.Subtract(value2, value6);
        var root2 = roots[2 * rootStep];
        var product1 = TArithmetic.Multiply(sum9, root2);
        var sum10 = TArithmetic.Add(sum8, product1);
        var sum11 = TArithmetic.Subtract(value1, value5);
        var sum12 = TArithmetic.Subtract(value3, value7);
        var product2 = TArithmetic.Multiply(sum12, root2);
        var sum13 = TArithmetic.Add(sum11, product2);
        var root1 = roots[rootStep];
        var product3 = TArithmetic.Multiply(sum13, root1);
        var sum14 = TArithmetic.Add(sum10, product3);
        var sum15 = TArithmetic.Subtract(sum1, sum2);
        var sum16 = TArithmetic.Subtract(sum4, sum5);
        var product4 = TArithmetic.Multiply(sum16, root2);
        var sum17 = TArithmetic.Add(sum15, product4);
        var sum18 = TArithmetic.Subtract(sum8, product1);
        var sum19 = TArithmetic.Subtract(sum11, product2);
        var root3 = roots[3 * rootStep];
        var product5 = TArithmetic.Multiply(sum19, root3);
        var sum20 = TArithmetic.Add(sum18, product5);
        var sum21 = TArithmetic.Subtract(sum3, sum6);
        var sum22 = TArithmetic.Subtract(sum10, product3);
        var sum23 = TArithmetic.Subtract(sum15, product4);
        var sum24 = TArithmetic.Subtract(sum18, product5);

        output[0] = sum7;
        output[1] = sum14;
        output[2] = sum17;
        output[3] = sum20;
        output[4] = sum21;
        output[5] = sum22;
        output[6] = sum23;
        output[7] = sum24;
    }
}
