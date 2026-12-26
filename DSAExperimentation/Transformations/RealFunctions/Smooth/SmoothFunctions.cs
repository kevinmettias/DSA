using System.Runtime.InteropServices;
using DSAExperimentation.Values.Numbers.DualNumbers;

namespace DSAExperimentation.Transformations.RealFunctions.Smooth;

/// <summary>What every smooth function can be asked.</summary>
public static class SmoothFunctions
{
    /// <summary>Evaluates a function over doubles.</summary>
    /// <typeparam name="TFunction">The type of the function.</typeparam>
    /// <param name="function">The function.</param>
    /// <param name="point">One number for each variable.</param>
    /// <returns>The value.</returns>
    public static double ValueAt<TFunction>(this TFunction function, params ReadOnlySpan<double> point)
        where TFunction : ISmoothFunction => function.At(MemoryMarshal.Cast<double, RealNumber>(point)).Value;

    /// <summary>Differentiates a function.</summary>
    /// <typeparam name="TFunction">The type of the function.</typeparam>
    /// <param name="function">The function.</param>
    /// <param name="variable">The variable, counted from 0.</param>
    /// <returns>The derivative, which is a smooth function of the same variables.</returns>
    public static PartialDerivative<TFunction> DerivativeIn<TFunction>(this TFunction function, int variable)
        where TFunction : ISmoothFunction => new(function, variable);
}
