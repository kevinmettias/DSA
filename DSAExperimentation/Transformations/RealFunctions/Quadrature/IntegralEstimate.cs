namespace DSAExperimentation.Transformations.RealFunctions.Quadrature;

/// <summary>An integral as looks at the function have it.</summary>
/// <param name="Value">The integral.</param>
/// <param name="Error">
/// By how much a coarser rule on the same looks differs from it, summed over the panels. The value is as a rule far
/// nearer than that, but a peak that falls between the looks is seen by neither.
/// </param>
/// <param name="Evaluations">How often the function was looked at.</param>
/// <param name="HasConverged">Whether the error is as small as asked.</param>
public readonly record struct IntegralEstimate(double Value, double Error, int Evaluations, bool HasConverged);
