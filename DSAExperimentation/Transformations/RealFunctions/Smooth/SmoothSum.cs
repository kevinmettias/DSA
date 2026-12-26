using DSAExperimentation.Values.Numbers.DualNumbers;

namespace DSAExperimentation.Transformations.RealFunctions.Smooth;

/// <summary>The sum of two smooth functions of the same variables.</summary>
/// <typeparam name="TFirst">The type of the first function.</typeparam>
/// <typeparam name="TSecond">The type of the second function.</typeparam>
/// <param name="first">The first function.</param>
/// <param name="second">The second function.</param>
public readonly struct SmoothSum<TFirst, TSecond>(TFirst first, TSecond second) : ISmoothFunction
    where TFirst : ISmoothFunction
    where TSecond : ISmoothFunction
{
    /// <inheritdoc/>
    public TNumber At<TNumber>(ReadOnlySpan<TNumber> point)
        where TNumber : struct, ISmoothNumber<TNumber> => first.At(point) + second.At(point);
}
