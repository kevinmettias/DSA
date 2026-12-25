using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Folding;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Experiments.Families.Folding;

// D10's fold forms (P3.3-W1b): the height-and-size product fold run four ways besides today's
// ZipFoldAlgebra, which copies each child result's two halves into two new arrays at every node. Each
// form keeps the product algebra and its laws - height is one more than the tallest child, size one
// more than the children's total, both zero for no tree, as HeightAlgebra and SizeAlgebra state them -
// and restates the two components in the shape the form needs, so the form is the one thing that
// varies. Benchmark-tier types for the experiment only; none is a shipped path.
internal static class BinaryTreeFoldForms
{
    // The reference: a hand-written recursion over the node's own fields, no engine and no algebra.
    public static (int Height, int Size) HandWritten(BinaryTreeNode<int>? node)
    {
        if (node is null)
        {
            return (0, 0);
        }

        var left = HandWritten(node.Left);
        var right = HandWritten(node.Right);

        return (1 + Math.Max(left.Height, right.Height), 1 + left.Size + right.Size);
    }

    // The binary form: the library's binary slot fold (BinarySlotFold, program S's S5, promoted from this
    // tier) combining the two child results directly, so there is no span of children at all - an absent
    // slot is the component's empty value. The arm now measures the library rung, not a benchmark copy.
    public static (int Height, int Size) BySlots<THeight, TSize>(BinaryTreeNode<int> node)
        where THeight : struct, IBinaryFoldAlgebra
        where TSize : struct, IBinaryFoldAlgebra
        => BinarySlotFold.Fold<BinaryTreeSlotsSource<int>, BinaryTreeNode<int>, BinaryTreeSlots<int>, SlotProduct<THeight, TSize>, (int Height, int Size)>(
            default, node);

    // The height-and-size product as the slot fold's algebra: each component combines its two halves.
    private readonly struct SlotProduct<THeight, TSize> : IBinarySlotFoldAlgebra<BinaryTreeNode<int>, (int Height, int Size)>
        where THeight : struct, IBinaryFoldAlgebra
        where TSize : struct, IBinaryFoldAlgebra
    {
        public static (int Height, int Size) Empty => (default(THeight).Empty, default(TSize).Empty);

        public static (int Height, int Size) Combine(BinaryTreeNode<int> node, (int Height, int Size) left, (int Height, int Size) right) =>
            (default(THeight).Combine(left.Height, right.Height), default(TSize).Combine(left.Size, right.Size));
    }

    // A read-only view of one half of the children's result pairs, indexed in place.
    public interface IResultView
    {
        int Length { get; }

        int this[int index] { get; }
    }

    // A product component that reads its children's results through a view rather than a span it owns.
    public interface IViewFoldAlgebra<TNode>
    {
        int Empty { get; }

        int Combine<TView>(TNode node, TView children)
            where TView : IResultView, allows ref struct;
    }

    // A product component that folds its children's results one at a time into an accumulator.
    public interface IIncrementalFoldAlgebra<TNode>
    {
        int Empty { get; }

        int Start(TNode node);

        int Add(int accumulated, int child);

        int Finish(int accumulated);
    }

    // A product component over exactly two child results, an absent child reading as Empty.
    public interface IBinaryFoldAlgebra
    {
        int Empty { get; }

        int Combine(int left, int right);
    }

    // The projected-view form: each component reads its half of the children's pairs in place.
    public readonly struct ProjectedProductAlgebra<TNode, THeight, TSize> : IFoldAlgebra<TNode, (int Height, int Size)>
        where THeight : struct, IViewFoldAlgebra<TNode>
        where TSize : struct, IViewFoldAlgebra<TNode>
    {
        public (int Height, int Size) Empty => (default(THeight).Empty, default(TSize).Empty);

        public (int Height, int Size) Combine(TNode node, ReadOnlySpan<(int Height, int Size)> children) =>
            (default(THeight).Combine(node, new Heights(children)), default(TSize).Combine(node, new Sizes(children)));
    }

    // The incremental form: one pass over the children, each component adding every child's half.
    public readonly struct IncrementalProductAlgebra<TNode, THeight, TSize> : IFoldAlgebra<TNode, (int Height, int Size)>
        where THeight : struct, IIncrementalFoldAlgebra<TNode>
        where TSize : struct, IIncrementalFoldAlgebra<TNode>
    {
        public (int Height, int Size) Empty => (default(THeight).Empty, default(TSize).Empty);

        public (int Height, int Size) Combine(TNode node, ReadOnlySpan<(int Height, int Size)> children)
        {
            var height = default(THeight).Start(node);
            var size = default(TSize).Start(node);

            foreach (var child in children)
            {
                height = default(THeight).Add(height, child.Height);
                size = default(TSize).Add(size, child.Size);
            }

            return (default(THeight).Finish(height), default(TSize).Finish(size));
        }
    }

    // The hand-fused form: the product written as one algebra, both laws in one loop.
    public readonly struct FusedHeightAndSizeAlgebra<TNode> : IFoldAlgebra<TNode, (int Height, int Size)>
    {
        public (int Height, int Size) Empty => (0, 0);

        public (int Height, int Size) Combine(TNode node, ReadOnlySpan<(int Height, int Size)> children)
        {
            var tallest = 0;
            var size = 1;

            foreach (var child in children)
            {
                tallest = Math.Max(tallest, child.Height);
                size += child.Size;
            }

            return (1 + tallest, size);
        }
    }

    public readonly ref struct Heights(ReadOnlySpan<(int Height, int Size)> pairs) : IResultView
    {
        private readonly ReadOnlySpan<(int Height, int Size)> _pairs = pairs;

        public int Length => _pairs.Length;

        public int this[int index] => _pairs[index].Height;
    }

    public readonly ref struct Sizes(ReadOnlySpan<(int Height, int Size)> pairs) : IResultView
    {
        private readonly ReadOnlySpan<(int Height, int Size)> _pairs = pairs;

        public int Length => _pairs.Length;

        public int this[int index] => _pairs[index].Size;
    }

    public readonly struct HeightOverView<TNode> : IViewFoldAlgebra<TNode>
    {
        public int Empty => 0;

        public int Combine<TView>(TNode node, TView children)
            where TView : IResultView, allows ref struct
        {
            var tallest = 0;

            for (var index = 0; index < children.Length; index++)
            {
                tallest = Math.Max(tallest, children[index]);
            }

            return 1 + tallest;
        }
    }

    public readonly struct SizeOverView<TNode> : IViewFoldAlgebra<TNode>
    {
        public int Empty => 0;

        public int Combine<TView>(TNode node, TView children)
            where TView : IResultView, allows ref struct
        {
            var size = 1;

            for (var index = 0; index < children.Length; index++)
            {
                size += children[index];
            }

            return size;
        }
    }

    public readonly struct HeightIncrement<TNode> : IIncrementalFoldAlgebra<TNode>
    {
        public int Empty => 0;

        public int Start(TNode node) => 0;

        public int Add(int accumulated, int child) => Math.Max(accumulated, child);

        public int Finish(int accumulated) => 1 + accumulated;
    }

    public readonly struct SizeIncrement<TNode> : IIncrementalFoldAlgebra<TNode>
    {
        public int Empty => 0;

        public int Start(TNode node) => 1;

        public int Add(int accumulated, int child) => accumulated + child;

        public int Finish(int accumulated) => accumulated;
    }

    public readonly struct HeightOfTwo : IBinaryFoldAlgebra
    {
        public int Empty => 0;

        public int Combine(int left, int right) => 1 + Math.Max(left, right);
    }

    public readonly struct SizeOfTwo : IBinaryFoldAlgebra
    {
        public int Empty => 0;

        public int Combine(int left, int right) => 1 + left + right;
    }
}
