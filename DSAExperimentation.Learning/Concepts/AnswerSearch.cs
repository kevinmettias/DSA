using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The answer search over an integer range (ARCHITECTURE 21.4, P1.4-W2): the smallest candidate in an
// integer interval at which a computed feasibility rule, false below some point and true from there
// on, first holds. It is the specialization of MonotoneBoundarySearch that fixes the ordered sequence
// to an integer interval and the predicate to a feasibility test computed per candidate, so its
// library implementation is MonotonePredicateSearch.FirstTrue. It declares no variations: the problems
// stay grouped under MonotoneBoundarySearch's ComputedFeasibility variation.
internal sealed record AnswerSearch : Concept
{
    public override string Title => "Answer search over an integer range";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.BoundaryMaintenance];
}
