using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Transformations.LinearMaps.Fourier;

// Not written by hand: dotnet run --project DSAExperimentation.Learning -- specialize
// It is what SplitTransform does with 16 values and TwoPointTransform for both of its parts. The transform was run on
// formulas, what came out more than once is worked out once, and the products by 1 are left out.
/// <summary>The transform of 16 values written out, with 64 sums and differences and 17 products.</summary>
/// <typeparam name="TArithmetic">The operations on the values.</typeparam>
/// <typeparam name="TValue">The type of the values.</typeparam>
public readonly struct SixteenPointTransform<TArithmetic, TValue> : IFixedFourierTransform<TValue>
    where TArithmetic : struct, IArithmetic<TValue>
{
    /// <inheritdoc/>
    public static int Length => 16;

    /// <inheritdoc/>
    public static bool Takes(int length) => length == Length;

    /// <inheritdoc/>
    public static void Transform(ReadOnlySpan<TValue> input, int inputStep, ReadOnlySpan<TValue> roots, int rootStep, Span<TValue> output)
    {
        var value0 = input[0];
        var value8 = input[8 * inputStep];
        var sum1 = TArithmetic.Add(value0, value8);
        var value4 = input[4 * inputStep];
        var value12 = input[12 * inputStep];
        var sum2 = TArithmetic.Add(value4, value12);
        var sum3 = TArithmetic.Add(sum1, sum2);
        var value2 = input[2 * inputStep];
        var value10 = input[10 * inputStep];
        var sum4 = TArithmetic.Add(value2, value10);
        var value6 = input[6 * inputStep];
        var value14 = input[14 * inputStep];
        var sum5 = TArithmetic.Add(value6, value14);
        var sum6 = TArithmetic.Add(sum4, sum5);
        var sum7 = TArithmetic.Add(sum3, sum6);
        var value1 = input[inputStep];
        var value9 = input[9 * inputStep];
        var sum8 = TArithmetic.Add(value1, value9);
        var value5 = input[5 * inputStep];
        var value13 = input[13 * inputStep];
        var sum9 = TArithmetic.Add(value5, value13);
        var sum10 = TArithmetic.Add(sum8, sum9);
        var value3 = input[3 * inputStep];
        var value11 = input[11 * inputStep];
        var sum11 = TArithmetic.Add(value3, value11);
        var value7 = input[7 * inputStep];
        var value15 = input[15 * inputStep];
        var sum12 = TArithmetic.Add(value7, value15);
        var sum13 = TArithmetic.Add(sum11, sum12);
        var sum14 = TArithmetic.Add(sum10, sum13);
        var sum15 = TArithmetic.Add(sum7, sum14);
        var sum16 = TArithmetic.Subtract(value0, value8);
        var sum17 = TArithmetic.Subtract(value4, value12);
        var root4 = roots[4 * rootStep];
        var product1 = TArithmetic.Multiply(sum17, root4);
        var sum18 = TArithmetic.Add(sum16, product1);
        var sum19 = TArithmetic.Subtract(value2, value10);
        var sum20 = TArithmetic.Subtract(value6, value14);
        var product2 = TArithmetic.Multiply(sum20, root4);
        var sum21 = TArithmetic.Add(sum19, product2);
        var root2 = roots[2 * rootStep];
        var product3 = TArithmetic.Multiply(sum21, root2);
        var sum22 = TArithmetic.Add(sum18, product3);
        var sum23 = TArithmetic.Subtract(value1, value9);
        var sum24 = TArithmetic.Subtract(value5, value13);
        var product4 = TArithmetic.Multiply(sum24, root4);
        var sum25 = TArithmetic.Add(sum23, product4);
        var sum26 = TArithmetic.Subtract(value3, value11);
        var sum27 = TArithmetic.Subtract(value7, value15);
        var product5 = TArithmetic.Multiply(sum27, root4);
        var sum28 = TArithmetic.Add(sum26, product5);
        var product6 = TArithmetic.Multiply(sum28, root2);
        var sum29 = TArithmetic.Add(sum25, product6);
        var root1 = roots[rootStep];
        var product7 = TArithmetic.Multiply(sum29, root1);
        var sum30 = TArithmetic.Add(sum22, product7);
        var sum31 = TArithmetic.Subtract(sum1, sum2);
        var sum32 = TArithmetic.Subtract(sum4, sum5);
        var product8 = TArithmetic.Multiply(sum32, root4);
        var sum33 = TArithmetic.Add(sum31, product8);
        var sum34 = TArithmetic.Subtract(sum8, sum9);
        var sum35 = TArithmetic.Subtract(sum11, sum12);
        var product9 = TArithmetic.Multiply(sum35, root4);
        var sum36 = TArithmetic.Add(sum34, product9);
        var product10 = TArithmetic.Multiply(sum36, root2);
        var sum37 = TArithmetic.Add(sum33, product10);
        var sum38 = TArithmetic.Subtract(sum16, product1);
        var sum39 = TArithmetic.Subtract(sum19, product2);
        var root6 = roots[6 * rootStep];
        var product11 = TArithmetic.Multiply(sum39, root6);
        var sum40 = TArithmetic.Add(sum38, product11);
        var sum41 = TArithmetic.Subtract(sum23, product4);
        var sum42 = TArithmetic.Subtract(sum26, product5);
        var product12 = TArithmetic.Multiply(sum42, root6);
        var sum43 = TArithmetic.Add(sum41, product12);
        var root3 = roots[3 * rootStep];
        var product13 = TArithmetic.Multiply(sum43, root3);
        var sum44 = TArithmetic.Add(sum40, product13);
        var sum45 = TArithmetic.Subtract(sum3, sum6);
        var sum46 = TArithmetic.Subtract(sum10, sum13);
        var product14 = TArithmetic.Multiply(sum46, root4);
        var sum47 = TArithmetic.Add(sum45, product14);
        var sum48 = TArithmetic.Subtract(sum18, product3);
        var sum49 = TArithmetic.Subtract(sum25, product6);
        var root5 = roots[5 * rootStep];
        var product15 = TArithmetic.Multiply(sum49, root5);
        var sum50 = TArithmetic.Add(sum48, product15);
        var sum51 = TArithmetic.Subtract(sum31, product8);
        var sum52 = TArithmetic.Subtract(sum34, product9);
        var product16 = TArithmetic.Multiply(sum52, root6);
        var sum53 = TArithmetic.Add(sum51, product16);
        var sum54 = TArithmetic.Subtract(sum38, product11);
        var sum55 = TArithmetic.Subtract(sum41, product12);
        var root7 = roots[7 * rootStep];
        var product17 = TArithmetic.Multiply(sum55, root7);
        var sum56 = TArithmetic.Add(sum54, product17);
        var sum57 = TArithmetic.Subtract(sum7, sum14);
        var sum58 = TArithmetic.Subtract(sum22, product7);
        var sum59 = TArithmetic.Subtract(sum33, product10);
        var sum60 = TArithmetic.Subtract(sum40, product13);
        var sum61 = TArithmetic.Subtract(sum45, product14);
        var sum62 = TArithmetic.Subtract(sum48, product15);
        var sum63 = TArithmetic.Subtract(sum51, product16);
        var sum64 = TArithmetic.Subtract(sum54, product17);

        output[0] = sum15;
        output[1] = sum30;
        output[2] = sum37;
        output[3] = sum44;
        output[4] = sum47;
        output[5] = sum50;
        output[6] = sum53;
        output[7] = sum56;
        output[8] = sum57;
        output[9] = sum58;
        output[10] = sum59;
        output[11] = sum60;
        output[12] = sum61;
        output[13] = sum62;
        output[14] = sum63;
        output[15] = sum64;
    }
}
