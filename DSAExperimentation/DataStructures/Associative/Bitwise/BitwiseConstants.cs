namespace DSAExperimentation.DataStructures.Associative.Bitwise;

// Shared by the XOR sets and multisets without a trie - the sorted arrays, the scanned set and their shared runs -
// each reading a value as a 32-bit pattern from its most significant bit, the same "genuinely shared, not
// coincidentally identical" reasoning CacheConstants records.
internal static class BitwiseConstants
{
    public const int Bits = 32;
}
