namespace DSAExperimentation.Transformations.RealFunctions.Roots;

/// <summary>Where a function was found to be 0.</summary>
/// <param name="Value">The end of the last bracket where the function is nearer 0.</param>
/// <param name="Width">How far away the other end is: a continuous function is 0 no farther than this. 0 when it is 0 there exactly.</param>
/// <param name="Evaluations">How often the function was looked at.</param>
/// <param name="HasConverged">Whether the bracket became as narrow as asked.</param>
public readonly record struct RootEstimate(double Value, double Width, int Evaluations, bool HasConverged);
