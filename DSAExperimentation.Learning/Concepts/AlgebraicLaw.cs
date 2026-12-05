using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The incremental-aggregation family's prerequisite concept (ARCHITECTURE 21.4, the review's algebraic
// generalization): the laws an operation keeps so that partial aggregates may be combined - an
// associative combine with an identity, optionally an inverse, a commuting order, an idempotent
// repeat, a distributive action. The library states each law as an interface over a zero-cost struct
// witness, and every range structure constrains on exactly the strength its own arithmetic needs.
internal sealed record AlgebraicLaw : Concept
{
    public override string Title => "Algebraic law";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.IncrementalAggregation];
}
