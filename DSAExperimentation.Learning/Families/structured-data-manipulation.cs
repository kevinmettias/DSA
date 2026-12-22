using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Families;

// The structured data manipulation family groups concepts that share a direct computation beside the core families.
internal sealed record StructuredDataManipulationFamily : FamilyDefinition
{
    public override ConceptFamily Family => ConceptFamily.StructuredDataManipulation;

    public override string Title => "Structured data manipulation";

    public override IReadOnlyList<Type> StudyOrder =>
        [typeof(LinkedListTraversal), typeof(StatefulDataStructure), typeof(GridTraversal), typeof(GeometricComputation), typeof(TreePathTraversal), typeof(HashBackedLookup)];
}
