using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Segment;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.Tests.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Heaps;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees;

// The array-and-index witnesses that are public, each over a fixture and inheriting P2.5's tree
// suite's laws. The heap array's witness is internal, so its configuration composes the law instead
// (HeapArraySuccessorsTests). The two Fenwick forests declare every component's root, so the tree
// law's exactly-one-parent rule is checked across the whole forest.
public sealed partial class ArrayTreeSuccessorContractTests
{
    private const int SegmentLeafCount = 5;

    private const int FenwickSize = 10;

    public sealed class ParentArray
        : TreeSuccessorsContractTests<int, ParentArraySuccessors, OffsetChildren>
    {
        protected override ParentArraySuccessors Successors => new(Parents());

        protected override IReadOnlyList<int> Roots => [0];

        private static int[] Parents() => [-1, 0, 0, 1, 1];
    }

    public sealed class SegmentArena
        : TreeSuccessorsContractTests<int, SegmentTreeSuccessors, OffsetChildren>
    {
        protected override SegmentTreeSuccessors Successors => Arena();

        protected override IReadOnlyList<int> Roots => [0];

        private static SegmentTreeSuccessors Arena() => new(SegmentLeafCount);
    }

    public sealed class FenwickUpdateForest
        : TreeSuccessorsContractTests<int, FenwickUpdateTreeSuccessors, OffsetChildren>
    {
        protected override FenwickUpdateTreeSuccessors Successors => new(FenwickSize);

        protected override IReadOnlyList<int> Roots => RootPositions();

        private static int[] RootPositions() => [.. new FenwickUpdateTreeSuccessors(FenwickSize).Roots];
    }

    public sealed class FenwickQueryForest
        : TreeSuccessorsContractTests<int, FenwickQueryTreeSuccessors, OffsetChildren>
    {
        protected override FenwickQueryTreeSuccessors Successors => new(FenwickSize);

        protected override IReadOnlyList<int> Roots => RootPositions();

        private static int[] RootPositions() => [.. new FenwickQueryTreeSuccessors(FenwickSize).Roots];
    }
}
