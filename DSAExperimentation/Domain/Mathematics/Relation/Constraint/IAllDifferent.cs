namespace DSAExperimentation.Domain.Mathematics.Relation.Constraint;

// The review's constraint capabilities (the architecture review of 2026-12-04, its Domain passage) name
// all-different among the rules stated at the weakest meaningful contract: no two values of a run are
// equal, and nothing about how that is checked. Sudoku's regions, an n-queens row or column and a
// permutation's windows are all this constraint, so the rule is stated once and its checking strategy
// is chosen per workload.
//
// The rule is about equality alone, so the contract asks nothing of the element: "equal" is the
// element's own equality (EqualityComparer<TElement>.Default). Ordering and hashing are what particular
// checking strategies need - the sorted strategy an ordering consistent with that equality, the hashed
// one a hash consistent with it - so each strategy states its own requirement, and a value with
// equality but no order (a grid coordinate, a record) can still be checked.
/// <summary>The constraint that no two values of a run are equal.</summary>
/// <typeparam name="TElement">The element type, compared by its own equality by the checking strategy.</typeparam>
public interface IAllDifferent<TElement>
{
    /// <summary>Tells whether every value of a run is different from every other.</summary>
    /// <param name="values">The run to check; a run shorter than two always holds.</param>
    /// <returns>true when no two values compare equal; false when any pair does.</returns>
    static abstract bool Holds(ReadOnlySpan<TElement> values);
}
