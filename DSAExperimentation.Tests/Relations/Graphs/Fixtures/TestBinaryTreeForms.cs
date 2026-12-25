using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Tests.Relations.Graphs.Fixtures;

// The binary-tree forms the phase-3 tests share. Sample holds value 1 at the root (node 0), 2 and 3
// as its children (nodes 1 and 2), 4 and 5 under 2 (nodes 3 and 4), and 6 (node 5) as 3's right-only
// child: the compacting slot view puts 6 at position 0 while the form keeps it in the right slot,
// which is what tells a slot-preserving walk from a compacting one.
internal static class TestBinaryTreeForms
{
    internal const int SampleCount = 6;

    private const int Absent = BinaryTreeForm<int>.Absent;

    internal static BinaryTreeForm<int> Sample() =>
        new(
            [1, 2, 3, 4, 5, 6],
            [1, 3, Absent, Absent, Absent, Absent],
            [2, 4, 5, Absent, Absent, Absent]);
}
