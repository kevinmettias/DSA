using System.Buffers;
using System.Runtime.CompilerServices;

namespace DSAExperimentation.Relations.Graphs.Folding;

// Runs two fold algebras together in a single traversal instead of two separate
// ones. This works with zero changes to TreeFold/RecursiveFoldEvaluation/
// IterativeFoldEvaluation because IFoldAlgebra<TNode, TResult> never assumed TResult
// was a scalar - a tuple is just another TResult, so "zip two algebras" is itself
// just another algebra, not a new traversal concept. Each algebra rides along as a
// field, so two algebras that carry runtime values zip as easily as two stateless
// ones; the default value zips the two algebras' defaults.
//
// A plain struct, not a readonly one: calling an algebra's members through a readonly
// field of a generic struct type makes a defensive copy on every Combine.
//
// Each algebra needs its own children as a contiguous span, and the pairs interleave them, so
// Combine must unzip into two buffers. Those are rented from the shared array pool and handed
// back after both Combines return - an algebra's Combine is pure and never keeps the span past
// its call (the contract FoldStack already relies on) - so a zipped fold allocates no more per
// node than its two algebras do. A leaf needs no buffer at all. A Combine that throws leaves its
// buffers unreturned, which the pool tolerates, so there is no try/finally on the hot path.
/// <summary>A fold algebra that runs two algebras in one traversal and pairs their results.</summary>
/// <param name="first">The algebra whose result is each pair's <c>A</c>.</param>
/// <param name="second">The algebra whose result is each pair's <c>B</c>.</param>
/// <remarks>Each half is the answer of its own walk. The halves share one walk and so its failure: where either
/// algebra throws, neither has an answer.</remarks>
public struct ZipFoldAlgebra<TNode, TResultA, TResultB, TAlgebraA, TAlgebraB>(TAlgebraA first, TAlgebraB second)
    : IFoldAlgebra<TNode, (TResultA A, TResultB B)>
    where TAlgebraA : struct, IFoldAlgebra<TNode, TResultA>
    where TAlgebraB : struct, IFoldAlgebra<TNode, TResultB>
{
    private TAlgebraA _first = first;
    private TAlgebraB _second = second;

    public (TResultA A, TResultB B) Empty
        => (_first.Empty, _second.Empty);

    public (TResultA A, TResultB B) Combine(TNode node, ReadOnlySpan<(TResultA A, TResultB B)> children)
    {
        if (children.IsEmpty)
        {
            return (_first.Combine(node, []), _second.Combine(node, []));
        }

        var childrenA = ArrayPool<TResultA>.Shared.Rent(children.Length);
        var childrenB = ArrayPool<TResultB>.Shared.Rent(children.Length);

        for (var i = 0; i < children.Length; i++)
        {
            childrenA[i] = children[i].A;
            childrenB[i] = children[i].B;
        }

        var result = (
            _first.Combine(node, childrenA.AsSpan(0, children.Length)),
            _second.Combine(node, childrenB.AsSpan(0, children.Length)));

        // Cleared only when the results hold references, so the pool keeps no node or result alive.
        ArrayPool<TResultA>.Shared.Return(childrenA, RuntimeHelpers.IsReferenceOrContainsReferences<TResultA>());
        ArrayPool<TResultB>.Shared.Return(childrenB, RuntimeHelpers.IsReferenceOrContainsReferences<TResultB>());
        return result;
    }
}
