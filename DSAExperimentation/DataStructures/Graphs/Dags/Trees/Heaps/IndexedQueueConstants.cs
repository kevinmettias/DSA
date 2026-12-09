namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

// Shared by the dense-key indexed queues that mark a key not held - the general tree heap and the scanned queue -
// each recording a key's place as this sentinel when it leaves, the same "genuinely shared, not coincidentally
// identical" reasoning CacheConstants records.
internal static class IndexedQueueConstants
{
    public const int Absent = -1;
}
