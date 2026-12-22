using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Families;

// The numeric and randomized computation family groups concepts that share a direct computation beside the core families.
internal sealed record NumericAndRandomizedComputationFamily : FamilyDefinition
{
    public override ConceptFamily Family => ConceptFamily.NumericAndRandomizedComputation;

    public override string Title => "Numeric and randomized computation";

    public override IReadOnlyList<Type> StudyOrder =>
        [typeof(BoundedIntegerArithmetic), typeof(RandomizedSampling)];
}
