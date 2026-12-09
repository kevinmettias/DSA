namespace DSAExperimentation.DataStructures.Capabilities.SubstringIndexes;

// Shared by the common-prefix implementations - the suffix array's queries, the hashed and the direct comparison -
// each refusing a position outside the text for the identical reason ICommonPrefixQueries states, the same
// "genuinely shared, not coincidentally identical" reasoning CacheConstants records.
internal static class CommonPrefixConstants
{
    public const string PositionMessage = "A suffix starts at a position inside the text.";
}
