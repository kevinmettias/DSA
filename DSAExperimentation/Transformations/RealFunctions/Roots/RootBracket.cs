using DSAExperimentation.Domain.Computing.FloatingPoint;

namespace DSAExperimentation.Transformations.RealFunctions.Roots;

/// <summary>Two points between which a function changes sign, and what a step may know of how they were reached.</summary>
/// <param name="Latest">The end reached last.</param>
/// <param name="LatestValue">The function there.</param>
/// <param name="Opposite">The other end, where the function has the other sign.</param>
/// <param name="OppositeValue">The function there.</param>
/// <param name="Replaced">The point the last step dropped, just outside; at first the opposite end.</param>
/// <param name="ReplacedValue">The function there.</param>
/// <param name="FirstWidth">How far apart the ends were at first.</param>
/// <param name="Resolution">How near to each other they are to come.</param>
/// <param name="Steps">How many steps have been taken.</param>
public readonly record struct RootBracket(
    double Latest, double LatestValue, double Opposite, double OppositeValue, double Replaced, double ReplacedValue,
    double FirstWidth, double Resolution, int Steps)
{
    /// <summary>How far apart the ends are.</summary>
    public double Width => Math.Abs(Opposite - Latest);

    /// <summary>The point halfway.</summary>
    public double Middle => Binary64.Midpoint(Latest, Opposite);

    /// <summary>Whether the function is nearer 0 at the latest end than at the other.</summary>
    public bool IsLatestNearer => Math.Abs(LatestValue) <= Math.Abs(OppositeValue);

    /// <summary>Whether a point lies between the ends.</summary>
    /// <param name="point">The point.</param>
    /// <returns>Whether it does, and is neither end.</returns>
    public bool Holds(double point) => point > Math.Min(Latest, Opposite) && point < Math.Max(Latest, Opposite);
}
