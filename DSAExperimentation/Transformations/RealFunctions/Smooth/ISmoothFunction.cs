using DSAExperimentation.Values.Numbers.DualNumbers;

namespace DSAExperimentation.Transformations.RealFunctions.Smooth;

// A function stated once, over whatever numbers it is asked for. That is more than a function of doubles: its derivatives
// are not further statements, which could contradict it, but the same statement over dual numbers.
/// <summary>A function of several variables that carries its own derivatives.</summary>
public interface ISmoothFunction
{
    /// <summary>Evaluates the function.</summary>
    /// <typeparam name="TNumber">The numbers to evaluate it over.</typeparam>
    /// <param name="point">One number for each variable.</param>
    /// <returns>The value, with as many derivatives as the numbers carry.</returns>
    TNumber At<TNumber>(ReadOnlySpan<TNumber> point)
        where TNumber : struct, ISmoothNumber<TNumber>;
}
