namespace DSAExperimentation.Transformations.LinearMaps;

// The one check every ILinearMap makes before it applies itself, so that no two of them can disagree
// about what a wrong-sized workspace is. A map of n rows and m columns answers in n numbers about m, and
// a span of any other length is a mistake of the caller's rather than a part of the map to be filled or
// left: a map that wrote only as much as it was given would answer a different question in silence.
internal static class MapShape
{
    internal static void Require(int rows, int columns, ReadOnlySpan<double> vector, Span<double> image)
    {
        if (vector.Length != columns)
        {
            throw new ArgumentException($"The vector must have {columns} entries, one per column.", nameof(vector));
        }

        if (image.Length != rows)
        {
            throw new ArgumentException($"The image must have {rows} entries, one per row.", nameof(image));
        }
    }
}
