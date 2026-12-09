namespace DSAExperimentation.DataStructures.Capabilities.Partitions;

// Shared by the disjoint-sets implementations that check their own elements - UnionFindForest, SignedSizeForest,
// QuickFind and ReachabilityPartition - each refusing an element outside its universe for the identical reason IDisjointSets
// states, the same "genuinely shared, not coincidentally identical" reasoning CacheConstants records.
internal static class DisjointSetsConstants
{
    public const string OutsideMessage = "The element is outside the universe.";
}
