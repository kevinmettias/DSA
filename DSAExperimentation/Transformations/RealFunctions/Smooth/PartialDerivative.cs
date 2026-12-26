using DSAExperimentation.Values.Numbers.DualNumbers;

namespace DSAExperimentation.Transformations.RealFunctions.Smooth;

// Differentiating gives a function of the same kind, so it can be done again: over the numbers T the derivative asks the
// function for its value over DualNumber<T>.
/// <summary>The derivative of a smooth function in one of its variables.</summary>
/// <typeparam name="TFunction">The type of the function.</typeparam>
/// <param name="function">The function.</param>
/// <param name="variable">The variable, counted from 0.</param>
public readonly struct PartialDerivative<TFunction>(TFunction function, int variable) : ISmoothFunction
    where TFunction : ISmoothFunction
{
    /// <inheritdoc/>
    public TNumber At<TNumber>(ReadOnlySpan<TNumber> point)
        where TNumber : struct, ISmoothNumber<TNumber>
    {
        ArgumentOutOfRangeException.ThrowIfNegative(variable);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(variable, point.Length);

        return function.At<DualNumber<TNumber>>(DualNumber<TNumber>.Along(point, variable)).Infinitesimal;
    }
}
