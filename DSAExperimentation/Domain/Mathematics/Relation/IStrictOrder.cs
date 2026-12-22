namespace DSAExperimentation.Domain.Mathematics.Relation;

// A strict order over T: irreflexive, asymmetric and transitive. Its less-than relation is the strict
// companion of a partial order; the law suite checks all three laws on every witness.
/// <summary>A strict order's less-than relation.</summary>
/// <typeparam name="T">The ordered value type.</typeparam>
public interface IStrictOrder<T>
{
    /// <summary>Says whether one value is strictly below another.</summary>
    /// <param name="left">The first value.</param>
    /// <param name="right">The second value.</param>
    /// <returns>True when left &lt; right under this order.</returns>
    static abstract bool LessThan(T left, T right);
}
