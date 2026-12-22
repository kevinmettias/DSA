namespace DSAExperimentation.Domain.Mathematics.Relation;

// A partial order over T as a static witness: reflexivity, antisymmetry and transitivity are the laws
// of LessThanOrEqual. A total order adds totality; a strict order states the corresponding irreflexive,
// asymmetric, transitive relation. The interface states only the relation; the order law suite holds
// each witness to its laws.
/// <summary>A partial order's less-than-or-equal relation.</summary>
/// <typeparam name="T">The ordered value type.</typeparam>
public interface IPartialOrder<T>
{
    /// <summary>Says whether one value is below or equal to another.</summary>
    /// <param name="left">The first value.</param>
    /// <param name="right">The second value.</param>
    /// <returns>True when left ≤ right under this order.</returns>
    static abstract bool LessThanOrEqual(T left, T right);
}

/// <summary>A partial order in which every pair is comparable.</summary>
/// <typeparam name="T">The ordered value type.</typeparam>
public interface ITotalOrder<T> : IPartialOrder<T>;
