namespace DSAExperimentation.Relations.Graphs.Folding;

// Runs two fold algebras together in a single traversal instead of two separate
// ones. This works with zero changes to TreeFold/RecursiveFoldEvaluation/
// IterativeFoldEvaluation because IFoldAlgebra<TNode, TResult> never assumed TResult
// was a scalar - a tuple is just another TResult, so "zip two algebras" is itself
// just another algebra, not a new traversal concept. Each algebra rides along as a
// field, so two algebras that carry runtime values zip as easily as two stateless
// ones; the default value zips the two algebras' defaults.
//
// It is the pair of a fold and the one that helps it, where the second does not look at the help.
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
    private AssistedFoldAlgebra<TNode, TResultA, TResultB, TAlgebraA, OnItsOwn> _pair = new(first, new(second));

    public (TResultA A, TResultB B) Empty => _pair.Empty;

    public (TResultA A, TResultB B) Combine(TNode node, ReadOnlySpan<(TResultA A, TResultB B)> children) => _pair.Combine(node, children);

    private struct OnItsOwn(TAlgebraB algebra) : IAssistedFoldAlgebra<TNode, TResultA, TResultB>
    {
        private TAlgebraB _algebra = algebra;

        public TResultB Empty => _algebra.Empty;

        public TResultB Combine(TNode vertex, TResultA help, ReadOnlySpan<TResultA> childHelps, ReadOnlySpan<TResultB> children) =>
            _algebra.Combine(vertex, children);
    }
}
