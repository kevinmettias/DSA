using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Families;

// The incremental-aggregation family's definition (ARCHITECTURE 21.7): its prose is beside this
// record, and its study order runs from the algebraic law the family rests on, through the general
// range aggregation, to the specialization that fixes the algebra to a group, and out to the fold
// that keeps the results of any graph without cycles.
internal sealed record IncrementalAggregationFamily : FamilyDefinition
{
    public override ConceptFamily Family => ConceptFamily.IncrementalAggregation;

    public override string Title => "Incremental aggregation";

    public override IReadOnlyList<Type> StudyOrder =>
        [typeof(AlgebraicLaw), typeof(RangeAggregation), typeof(PrefixDifference), typeof(MaintainedFold)];
}
