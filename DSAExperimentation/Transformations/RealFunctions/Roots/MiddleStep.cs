namespace DSAExperimentation.Transformations.RealFunctions.Roots;

// It looks at signs only, so nothing about the function can make it slower or faster: a bit for each step.
/// <summary>Bisection: always the point halfway.</summary>
public readonly struct MiddleStep : IBracketStep
{
    /// <inheritdoc/>
    public double Choose(in RootBracket bracket) => bracket.Middle;
}
