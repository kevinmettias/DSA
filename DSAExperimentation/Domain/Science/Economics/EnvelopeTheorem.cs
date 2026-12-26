using DSAExperimentation.Transformations.RealFunctions;
using DSAExperimentation.Transformations.RealFunctions.Extrema;
using DSAExperimentation.Transformations.RealFunctions.Smooth;

namespace DSAExperimentation.Domain.Science.Economics;

// The theorem compares two derivatives that are computed differently here. One solves the problem again at each
// nearby parameter; the other keeps the choice that was best at this parameter and only moves the parameter.
// They agree because a small change of an optimal choice does not change the objective to first order.
/// <summary>The value of maximizing an objective over one choice, and its derivative in a parameter.</summary>
public static class EnvelopeTheorem
{
    /// <summary>Finds the best choice.</summary>
    /// <param name="objective">The objective f(choice, parameter), with a single peak in the choice.</param>
    /// <param name="parameter">The parameter.</param>
    /// <param name="choices">The interval of allowed choices.</param>
    /// <returns>The choice that maximizes the objective.</returns>
    public static double Optimizer(
        ISmoothFunction objective, double parameter, (double Lower, double Upper) choices)
    {
        ArgumentNullException.ThrowIfNull(objective);

        return GoldenSection.Between(choice => objective.ValueAt(choice, parameter), choices.Lower, choices.Upper).Place;
    }

    /// <summary>The value function: the objective at its best choice.</summary>
    /// <param name="objective">The objective f(choice, parameter), with a single peak in the choice.</param>
    /// <param name="parameter">The parameter.</param>
    /// <param name="choices">The interval of allowed choices.</param>
    /// <returns>The maximum of the objective.</returns>
    public static double Value(
        ISmoothFunction objective, double parameter, (double Lower, double Upper) choices) =>
        objective.ValueAt(Optimizer(objective, parameter, choices), parameter);

    // The value is known only by working it out, so its derivative is a difference of two values.
    /// <summary>Differentiates the value function, choosing again at each nearby parameter.</summary>
    /// <param name="objective">The objective f(choice, parameter), with a single peak in the choice.</param>
    /// <param name="parameter">The parameter.</param>
    /// <param name="choices">The interval of allowed choices.</param>
    /// <returns>The central difference of the value function.</returns>
    public static double ValueDerivative(
        ISmoothFunction objective, double parameter, (double Lower, double Upper) choices) =>
        FiniteDifferences.Slope(nearby => Value(objective, nearby, choices), parameter);

    /// <summary>Differentiates the objective in the parameter with the best choice held fixed.</summary>
    /// <param name="objective">The objective f(choice, parameter), with a single peak in the choice.</param>
    /// <param name="parameter">The parameter.</param>
    /// <param name="choices">The interval of allowed choices.</param>
    /// <returns>The derivative of the objective at the fixed choice.</returns>
    public static double PartialDerivativeAtOptimizer(
        ISmoothFunction objective, double parameter, (double Lower, double Upper) choices) =>
        objective.DerivativeIn(1).ValueAt(Optimizer(objective, parameter, choices), parameter);
}
