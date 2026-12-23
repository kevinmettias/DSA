namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>Game-semantic independence-friendly quantification witness.</summary>
public static class IndependenceFriendlyLogic
{
    /// <summary>Evaluates ∀y∃x R(x,y) versus the IF form ∃x/∀y ∀y R(x,y).</summary>
    /// <param name="independent">True for the independence-friendly form.</param>
    /// <param name="matrix">The relation R(x,y).</param>
    /// <param name="domain">The finite domain size.</param>
    /// <returns>True when the formula holds.</returns>
    public static bool ExistsForall(bool independent, Func<int, int, bool> matrix, int domain)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(domain);
        if (independent)
        {
            return Enumerable.Range(0, domain).Any(x => Enumerable.Range(0, domain).All(y => matrix(x, y)));
        }

        return Enumerable.Range(0, domain).All(y => Enumerable.Range(0, domain).Any(x => matrix(x, y)));
    }
}
