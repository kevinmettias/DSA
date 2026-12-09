namespace DSAExperimentation.DataStructures.Graphs.Adjacency;

// Shared by the bit matrix and its row view (program S): the width of the words a row is laid out in, the same number
// for both because the view reads the words the matrix wrote, the "genuinely shared, not coincidentally identical"
// reasoning CacheConstants records.
internal static class BitMatrixConstants
{
    public const int BitsPerWord = 64;
}
