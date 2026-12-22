using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Families;

// The sequence scanning family groups concepts that share a direct computation beside the core families.
internal sealed record SequenceScanningFamily : FamilyDefinition
{
    public override ConceptFamily Family => ConceptFamily.SequenceScanning;

    public override string Title => "Sequence scanning";

    public override IReadOnlyList<Type> StudyOrder =>
        [typeof(LinearSequenceScan), typeof(PrefixAccumulation), typeof(SortedTwoPointer), typeof(SuffixExtremumGreedy), typeof(TwoLargestBoundGain), typeof(PairCancellation), typeof(StackCollisionResolution)];
}
