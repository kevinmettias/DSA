namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// Shared by the binary slot views that read positions (the dedicated right-to-left tree's, the bounded
// tree's and the positional graph's): each refuses a slot other than Left and Right for the identical
// reason, the same "genuinely shared, not coincidentally identical" reasoning CacheConstants records.
internal static class BinaryChildSlotConstants
{
    public const string OutsideTwoSlotsMessage = "A binary vertex has two slots: 0 for its left child, 1 for its right.";
}
