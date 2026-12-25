namespace DSAExperimentation.Transformations.LinearMaps.Fourier;

// The discrete Fourier transform of a line of n values: result k is the sum of value j times w^(j·k), where w is a root
// of one of order n. FourierByDefinition is that sentence. Every other way gives the same results from fewer products,
// because the powers of w repeat, and is compared with it (FourierTransformContractTests).
//
// The numbers are a type parameter of each way and no part of the contract. Over a finite field the ways agree exactly,
// and over floating-point numbers up to rounding.
//
// The two steps are what lets one way be built from another. The values with an even place stand two apart in the line,
// and their root w² stands two apart in the table, so a transform of half the line reads the same two spans.
/// <summary>A way to work out the discrete Fourier transform of a line of values.</summary>
/// <typeparam name="TValue">The type of the values.</typeparam>
public interface IFourierTransform<TValue>
{
    /// <summary>Says whether this way works for a length.</summary>
    /// <param name="length">How many values, at least one.</param>
    /// <returns><see langword="true"/> if it does.</returns>
    static abstract bool Takes(int length);

    /// <summary>Transforms the values that stand <paramref name="inputStep"/> apart.</summary>
    /// <param name="input">The values, from the first of them on.</param>
    /// <param name="inputStep">How far apart two neighbors stand.</param>
    /// <param name="roots">The powers of a root of one, from the power 0 on.</param>
    /// <param name="rootStep">Which of them is the root of this transform's order.</param>
    /// <param name="output">Where the results go. Its length is the transform's, and none of the input stands in it.</param>
    static abstract void Transform(ReadOnlySpan<TValue> input, int inputStep, ReadOnlySpan<TValue> roots, int rootStep, Span<TValue> output);
}
