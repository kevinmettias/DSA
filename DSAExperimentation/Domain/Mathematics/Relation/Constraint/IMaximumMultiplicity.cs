namespace DSAExperimentation.Domain.Mathematics.Relation.Constraint;

// The review's constraint capabilities (the architecture review of 2026-12-04, its Domain passage) name
// all-different, cardinality and exact cover. All-different is the cardinality constraint at one; this
// states the general rule - no value occurs more often than a limit - so a capacity rule ("at most two
// servings of each dish", "no letter more than k times") is spoken once and its checking strategy is
// chosen per run length, as all-different's is.
//
// The rule is about equality alone, so the contract asks nothing of the element: "equal" is the
// element's own equality (EqualityComparer<TElement>.Default). Ordering and hashing are what particular
// checking strategies need - the sorted strategy an ordering consistent with that equality, the hashed
// one a hash consistent with it - so each strategy states its own requirement, and a value with
// equality but no order (a grid coordinate, a record) can still be checked.
/// <summary>The constraint that no value of a run occurs more often than a limit.</summary>
/// <typeparam name="TElement">The element type, compared by its own equality by the checking strategy.</typeparam>
public interface IMaximumMultiplicity<TElement>
{
    /// <summary>Tells whether every value of a run occurs at most a given number of times.</summary>
    /// <param name="values">The run to check; an empty run always holds.</param>
    /// <param name="limit">The most times any one value may occur, at least 0.</param>
    /// <returns>true when no value occurs more than <paramref name="limit"/> times; false otherwise.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="limit"/> is below 0.</exception>
    static abstract bool Holds(ReadOnlySpan<TElement> values, int limit);
}
