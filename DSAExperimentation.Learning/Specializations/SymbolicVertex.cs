using DSAExperimentation.Recursion.Recurrences;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Folding;
using DSAExperimentation.Transitions.Machines;

namespace DSAExperimentation.Learning.Specializations;

// One vertex of a binary tree about which nothing is known, to run the library's folds on. Two things stand in for the tree.
// Whether a place below the vertex is taken is not known, so whoever asks for it asks an oracle, and OracleDecisionTree
// finds what the fold does after every answer. What the fold gives further down is not worked out either: the recursion is
// handed in, as it is to every recurrence, and here it hands back a name for the result.
//
// What is left when the fold has run is all it does at one vertex, in terms of its own results below. By induction over the
// tree that is the whole fold, and nothing about folds is written down a second time.
/// <summary>A vertex that is not known, or one of the places below it.</summary>
/// <param name="Slot">The place below, or none for the vertex itself.</param>
internal readonly record struct SymbolicVertex(int? Slot)
{
    /// <summary>What a fold does at a vertex: which places it asks for, and what it gives after the answers.</summary>
    /// <param name="algebra">What the fold combines by.</param>
    /// <param name="below">The name of the fold's result at the place below.</param>
    public static OracleDecisionTree<int, TResult> Fold<TAlgebra, TResult>(TAlgebra algebra, Func<int, TResult> below)
        where TAlgebra : struct, IFoldAlgebra<SymbolicVertex, TResult> =>
        OracleDecisionTree<int, TResult>.Of(isTaken => Run(algebra, below, isTaken));

    /// <summary>How often the general fold looks whether a place is taken, at a vertex with both.</summary>
    public static int LooksOfTheGeneralFold()
    {
        var looks = 0;
        Run(default(Nothing), _ => 0, _ => ++looks > 0);
        return looks;
    }

    private static TResult Run<TAlgebra, TResult>(TAlgebra algebra, Func<int, TResult> below, Predicate<int> isTaken)
        where TAlgebra : struct, IFoldAlgebra<SymbolicVertex, TResult> =>
        new FoldRecurrence<
            SlotTreeSuccessors<SymbolicVertex, Slots, Source>, SymbolicVertex, ChildSlotsChildren<SymbolicVertex, Slots>, TAlgebra, TResult>(
            new(new(isTaken)), algebra).Replay(default, new Below<TResult>(below));

    private readonly struct Slots(Predicate<int> isTaken) : IBinaryChildSlots<SymbolicVertex>
    {
        public bool HasChildIn(int slot) => isTaken(slot);

        public SymbolicVertex ChildIn(int slot) => new(slot);
    }

    private readonly struct Source(Predicate<int> isTaken) : IBinaryChildSlotsSource<SymbolicVertex, Slots>
    {
        public Slots SlotsOf(SymbolicVertex vertex) => new(isTaken);
    }

    private readonly struct Nothing : IFoldAlgebra<SymbolicVertex, int>
    {
        public int Empty => 0;

        public int Combine(SymbolicVertex node, ReadOnlySpan<int> children) => 0;
    }

    private sealed class Below<TResult>(Func<int, TResult> below) : IRecurrence<SymbolicVertex, TResult>
    {
        public TResult Replay(SymbolicVertex state, IRecurrence<SymbolicVertex, TResult> rest) => below(state.Slot!.Value);
    }
}
