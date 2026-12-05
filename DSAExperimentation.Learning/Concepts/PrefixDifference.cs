using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The range aggregation family's specialization (ARCHITECTURE 21.4): once the monoid has inverses -
// once it is a group - one stored prefix total per position answers every range as the upper total
// combined with the inverse of the lower one. It is the family's prefix configuration, and the record
// on RangeAggregation points here. It declares no variations: the problems group under the general
// concept's variations once they exist, as LowerBoundSearch's do under MonotoneBoundarySearch's.
internal sealed record PrefixDifference : Concept
{
    public override string Title => "Prefix difference";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.IncrementalAggregation];
}
