using DSAExperimentation.Operations.Monoids;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

// A monoid over Element: a semigroup's associative Combine plus an Identity that Combine leaves
// unchanged, both exactly. It belongs to the one chain every range structure in DataStructures draws its element
// algebra from, each structure demanding exactly the position its own arithmetic needs:
//
//   IUnitalMagma             FoldedRange,        combine in one fixed order, no law needed
//                            ScanWindow
//   IRoundedMonoid           SegmentTree,        group adjacent ranges freely, exactly or up to rounding
//                            TwoStackWindow
//   IMonoid                  (none yet)          the same, exactly
//   - IGroup                 (none yet)          + Invert: a combination can be undone
//     - IAbelianGroup        FenwickTree,        + commuting: a range is a difference of prefixes
//                            PrefixSums
//       - IIntegerModule     RangeFenwickTree    + Scale: a range update is a scaled prefix
//   IRangeUpdateOperation    SegmentTree with    + an update action, kept structure-local
//                            range updates
//
// Associativity is an unenforced precondition law, the same shape as BinarySearch's sortedness: an
// operation that is not associative still builds and queries without error, and silently returns a
// wrong combined value, because grouping ranges differently - as each tree's shape forces - changes
// the answer.
//
// The law has two strengths, and a witness claims the one it has. A sum of floating-point numbers claims IRoundedMonoid
// with the size of its error, and a sum of integers claims this one, whose error is 0. An exact monoid is a rounded one
// with nothing to round, so everything that takes a rounded one takes it. From here down the chain is exact: an inverse
// that undoes a rounded sum does not give back what was there.
//
// The law belongs to the element type's algebra, as INumber<T>'s does, not to any one structure: it
// is mathematics, so the chain lives in Domain/Mathematics under the mathematics' names (the owner's
// rulings of 2026-11-02 and 2026-11-05) rather than in SegmentTree/, and sharing it does not trip §5
// step 5: no structure reuses another structure's contract - each consumes this neutral one. A member
// only one structure needs never joins the chain; it goes in a structure-local refinement, which is
// what IRangeUpdateOperation is. ARCHITECTURE.md §11.4 has the full argument.
//
// A witness's laws hold on a numeric domain, which it states: finite arithmetic wraps, saturates or
// rounds, and a law true of the integers or the reals can fail at the type's edges (the external
// review of 2026-12-06; the audit is in the ledger's L12 recorded objectives).
//
// A static-abstract witness rather than a runtime object like IComparer<T>: sum, min, max and gcd are
// as open-ended as any comparer, but each is a stateless pure function whose every input arrives
// through its member signatures, closed over at the instantiation site - the reason IHeapOrder and
// IPathHeuristic are witnesses too.
/// <summary>
/// An associative way to combine two elements, with an identity, that range structures take as a static witness.
/// </summary>
public interface IMonoid<Element> : ISemigroup<Element>, IRoundedMonoid<Element>
{
    // The one place that answers for others: to claim this contract is to say that nothing rounds.
    static double IRoundedMonoid<Element>.CombineRoundoff => 0;
}
