namespace DSAExperimentation.Algorithms.Graphs.Reducing;

// The IReduceAlgebra counterpart to ZipFoldAlgebra: runs two reduce algebras
// together in one traversal by threading a paired state through both, made possible
// the same way - TState was never assumed to be a scalar, so a tuple of two states
// is just another TState. Unlike ZipFoldAlgebra it holds no fields: IReduceAlgebra's
// members are static, so the two algebras are fixed by type alone.
//
// Each half is promised no event after it is done, so a done half is handed its state back while the
// other goes on, and the pair is done when both are. Only a pair whose halves can both stop ever is, so
// StopsEarly asks for both; NeedsExit asks for either, since one half's missing exits make the pair wrong.
/// <summary>Runs two reduce algebras in one walk, threading the pair of their states through both.</summary>
public readonly struct ZipReduceAlgebra<TNode, TStateA, TStateB, TAlgebraA, TAlgebraB>
    : IReduceAlgebra<TNode, (TStateA A, TStateB B)>
    where TAlgebraA : struct, IReduceAlgebra<TNode, TStateA>
    where TAlgebraB : struct, IReduceAlgebra<TNode, TStateB>
{
    public static (TStateA A, TStateB B) Seed
        => (TAlgebraA.Seed, TAlgebraB.Seed);

    public static bool NeedsExit => TAlgebraA.NeedsExit || TAlgebraB.NeedsExit;

    public static bool StopsEarly => TAlgebraA.StopsEarly && TAlgebraB.StopsEarly;

    public static (TStateA A, TStateB B) Enter((TStateA A, TStateB B) state, TNode node, int depth)
        => (IsHalfDone<TStateA, TAlgebraA>(state.A) ? state.A : TAlgebraA.Enter(state.A, node, depth),
            IsHalfDone<TStateB, TAlgebraB>(state.B) ? state.B : TAlgebraB.Enter(state.B, node, depth));

    public static (TStateA A, TStateB B) Exit((TStateA A, TStateB B) state, TNode node, int depth)
        => (IsHalfDone<TStateA, TAlgebraA>(state.A) ? state.A : TAlgebraA.Exit(state.A, node, depth),
            IsHalfDone<TStateB, TAlgebraB>(state.B) ? state.B : TAlgebraB.Exit(state.B, node, depth));

    public static bool IsDone((TStateA A, TStateB B) state)
        => IsHalfDone<TStateA, TAlgebraA>(state.A) && IsHalfDone<TStateB, TAlgebraB>(state.B);

    // IsDone means something only from an algebra that says it stops, as a walk reads it.
    private static bool IsHalfDone<TState, TAlgebra>(TState state)
        where TAlgebra : struct, IReduceAlgebra<TNode, TState>
        => TAlgebra.StopsEarly && TAlgebra.IsDone(state);
}
