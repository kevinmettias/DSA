using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Families;

// The equivalence-relations family's definition (ARCHITECTURE 21.7): its prose is beside this
// record, and its study order runs from the maintained partition to the two graphs whose edges
// generate one, undirected first and directed second.
internal sealed record EquivalenceRelationsFamily : FamilyDefinition
{
    public override ConceptFamily Family => ConceptFamily.EquivalenceRelations;

    public override string Title => "Equivalence relations";

    public override IReadOnlyList<Type> StudyOrder =>
        [typeof(PartitionMaintenance), typeof(ReachabilityComponents), typeof(MutualReachabilityComponents)];
}
