using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Tests.Relations.Graphs.Reducing.Fixtures;

// The binary search tree the binary tier's suite is configured over: 50 at the root (node 0), 30 and
// 70 below it (nodes 1, 2), 20 and 40 under 30 (nodes 3, 4), 80 as 70's right-only child (node 5)
// and 10 as 20's left-only child (node 6). Both one-child shapes are present, so an order that
// confused the compacted position with the slot would misplace 80 or 10. In-order reads 10 20 30 40
// 50 70 80; the height is 3 edges (50-30-20-10) and the diameter 5 (10-20-30-50-70-80).
internal static class SearchTreeForms
{
    internal const int SearchTreeCount = 7;

    internal const int SearchTreeHeight = 3;

    internal const int SearchTreeDiameter = 5;

    private const int Absent = BinaryTreeForm<int>.Absent;

    internal static readonly int[] SearchTreeInOrder = [10, 20, 30, 40, 50, 70, 80];

    internal static BinaryTreeForm<int> SearchTree() =>
        new(
            [50, 30, 70, 20, 40, 80, 10],
            [1, 3, Absent, 6, Absent, Absent, Absent],
            [2, 4, 5, Absent, Absent, Absent, Absent]);
}
