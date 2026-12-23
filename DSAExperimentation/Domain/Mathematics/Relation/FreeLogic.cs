namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>Finite free logic with a possibly empty domain.</summary>
public static class FreeLogic
{
    /// <summary>Universal quantification over the existing domain.</summary>
    /// <param name="domainSize">The number of existing objects, nonnegative.</param>
    /// <param name="predicate">The predicate.</param>
    /// <returns>True when every existing object satisfies the predicate.</returns>
    public static bool Forall(int domainSize, Func<int, bool> predicate)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(domainSize);
        ArgumentNullException.ThrowIfNull(predicate);
        return Enumerable.Range(0, domainSize).All(predicate);
    }

    /// <summary>Existential quantification over the existing domain.</summary>
    /// <param name="domainSize">The number of existing objects, nonnegative.</param>
    /// <param name="predicate">The predicate.</param>
    /// <returns>True when some existing object satisfies the predicate.</returns>
    public static bool Exists(int domainSize, Func<int, bool> predicate)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(domainSize);
        ArgumentNullException.ThrowIfNull(predicate);
        return Enumerable.Range(0, domainSize).Any(predicate);
    }

    /// <summary>Whether ∀x F(x) → ∃x F(x) holds on the finite domain.</summary>
    /// <param name="domainSize">The number of existing objects, nonnegative.</param>
    /// <param name="predicate">The predicate.</param>
    /// <returns>True unless the domain is empty and the universal premise is vacuous.</returns>
    public static bool UniversalImpliesExistential(int domainSize, Func<int, bool> predicate) =>
        !Forall(domainSize, predicate) || Exists(domainSize, predicate);
}
