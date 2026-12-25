namespace DSAExperimentation.Transformations.RealFunctions.Roots;

// The one thing methods that keep a root between two points differ in.
/// <summary>Chooses where, between two points of opposite sign, to look at a function next.</summary>
public interface IBracketStep
{
    /// <summary>Chooses the point.</summary>
    /// <param name="bracket">The two points.</param>
    /// <returns>A point; one at an end or outside is moved in.</returns>
    double Choose(in RootBracket bracket);
}
