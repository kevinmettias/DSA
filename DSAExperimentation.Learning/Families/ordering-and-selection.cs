using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Families;

// The ordering and selection family groups concepts that share a direct computation beside the core families.
internal sealed record OrderingAndSelectionFamily : FamilyDefinition
{
    public override ConceptFamily Family => ConceptFamily.OrderingAndSelection;

    public override string Title => "Ordering and selection";

    public override IReadOnlyList<Type> StudyOrder =>
        [typeof(BisectionSearch), typeof(ComparisonSorting), typeof(SortedGreedySelection)];
}
