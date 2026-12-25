using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Folding;

// The binary-tree fold as a library rung (program S, S5; rung 5 of ARCHITECTURE 21.10's frontier): the tree
// fold with arity bound to two by position. It reads a node's two slots through IBinaryChildSlots - any
// binary representation a slots source reaches, linked nodes or value vertices - and hands the algebra the
// two child results by name, with no children view, no compaction, no span and no result stack. Until now
// the form existed only in the benchmark tier (BinaryTreeFoldForms.BySlots); TreeFold over a binary
// topology was the library's only binary fold, and it compacts the slots away.
//
// Its specialization record is the binary-tree fold concept's (DSAExperimentation.Learning): it replaces
// TreeFold.Fold over a binary topology for any algebra the two-slot form can state; binds arity to two
// positions and eliminates the children view and the span algebra; keeps the representation (through the
// slots source) and the algebra open; evaluation is recursive, one frame per level, so its depth is the
// tree's height when the trusted-tree precondition below holds.
//
// Trusted precondition: IBinaryChildSlotsSource promises slot access, not a tree. The graph reached from
// root must have acyclicity and unique ancestry; those are the caller's mathematical guarantees, not
// checks this fold makes. A cyclic graph whose vertices satisfy the slot interface overflows the stack,
// and a shared vertex is folded once per path. A validated tree capability (IBinaryTree or ITreeTopology)
// is the stronger composite guarantee where the caller has one; this engine keeps slot access apart so
// it can also serve as a fold over a trusted tree whose slots are the only capability named.
//
// SlotTreeFold gives the same answers by handing TreeFold the slots, the empty ones included, as vertices.
/// <summary>Folds a binary tree bottom-up, combining each node with its left and right results by name.</summary>
public static class BinarySlotFold
{
    /// <summary>Folds the tree below a root.</summary>
    /// <param name="source">Makes each vertex's slot view; the reached vertices must form a tree with unique ancestry and acyclicity.</param>
    /// <param name="root">The root vertex.</param>
    /// <returns>The root's result.</returns>
    /// <remarks>The tree guarantee is trusted: a cyclic or shared-vertex graph over the same slots is not checked and overflows or over-counts.</remarks>
    public static TResult Fold<TSource, TVertex, TSlots, TAlgebra, TResult>(TSource source, TVertex root)
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex>
        where TAlgebra : struct, IBinarySlotFoldAlgebra<TVertex, TResult>
    {
        var slots = source.SlotsOf(root);
        var left = SlotResult<TSource, TVertex, TSlots, TAlgebra, TResult>(source, slots, BinaryChildSlot.Left);
        var right = SlotResult<TSource, TVertex, TSlots, TAlgebra, TResult>(source, slots, BinaryChildSlot.Right);

        return TAlgebra.Combine(root, left, right);
    }

    private static TResult SlotResult<TSource, TVertex, TSlots, TAlgebra, TResult>(TSource source, TSlots slots, int slot)
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
        where TVertex : notnull
        where TSlots : struct, IBinaryChildSlots<TVertex>
        where TAlgebra : struct, IBinarySlotFoldAlgebra<TVertex, TResult>
        => slots.HasChildIn(slot)
            ? Fold<TSource, TVertex, TSlots, TAlgebra, TResult>(source, slots.ChildIn(slot)!)
            : TAlgebra.Empty;
}
