namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// The parent-child edges of a tree given as left and right child arrays (-1 absent), for TreeShapeCheck.
internal static class BinaryEdges
{
    internal static IReadOnlyList<(int Parent, int Child)> Of(int[] left, int[] right) =>
    [
        .. Enumerable.Range(0, left.Length)
            .SelectMany(vertex => new[] { (vertex, left[vertex]), (vertex, right[vertex]) })
            .Where(edge => edge.Item2 >= 0),
    ];
}
