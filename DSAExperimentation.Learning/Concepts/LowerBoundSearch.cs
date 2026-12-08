using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The lower bound over a sorted array (ARCHITECTURE 21.4, P1.4-W2): the leftmost index at which a
// target could be inserted without disturbing the array's order, which is the first index whose
// element is not less than the target. It is the specialization of MonotoneBoundarySearch that fixes
// the ordered sequence to a stored sorted array and the predicate to one comparison, so its library
// implementation is BinarySearch.LowerBound. It declares no variations: it is the specialization
// concept two records point at - from MonotoneBoundarySearch, and from OrderedSet once the set stops
// changing (program S, S16) - and the problems stay grouped under MonotoneBoundarySearch's
// ExplicitSortedSequence variation.
internal sealed record LowerBoundSearch : Concept
{
    public override string Title => "Lower bound over a sorted array";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.BoundaryMaintenance];
}
