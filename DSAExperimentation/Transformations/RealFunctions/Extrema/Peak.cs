namespace DSAExperimentation.Transformations.RealFunctions.Extrema;

/// <summary>The highest point of a function.</summary>
/// <param name="Place">Where it is, infinite when the function rises without end.</param>
/// <param name="Value">The value there, infinite when the function rises without end.</param>
public readonly record struct Peak(double Place, double Value);
