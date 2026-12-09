namespace DSAExperimentation.DataStructures.Capabilities.OrderedSets;

// Shared by the order-statistic sets that check a rank themselves - SortedArraySet and FenwickOrderStatisticSet -
// each refusing a rank outside its members for the identical reason IOrderStatisticSet states, the same
// "genuinely shared, not coincidentally identical" reasoning CacheConstants records.
internal static class OrderStatisticConstants
{
    public const string RankMessage = "The rank must be from 0 to Count - 1.";
}
