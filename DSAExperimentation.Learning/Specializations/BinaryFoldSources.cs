using System.Collections.Immutable;
using DSAExperimentation.Learning.Pages;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Learning.Specializations;

using Formulas = ImmutableArray<ArithmeticExpression>;
using Open = Transitions.Machines.OracleDecisionTree<int, string>;
using Program = Transitions.Machines.OracleDecisionTree<int, System.Collections.Immutable.ImmutableArray<Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic.ArithmeticExpression>>;
using Weighing = EqualWeight<SymbolicVertex, ArithmeticExpression>;

// The folds of a binary tree that are written out. Each is what the general fold does at one vertex with two places, worked
// out by running it (SymbolicVertex), with the questions left out that its algebra makes needless (FoldResidual).
//
// What is fixed is fixed one thing after another, and what is not stays a choice of the caller:
//   the shape alone                 TwoSlotFoldRecurrence: any algebra, and the recursion is still handed in
//   the shape and the algebra       BinaryPathSum: any semiring, over any binary tree
//   those, and the semiring too     WrittenOutPathSums: what one would write by hand for int and linked nodes
/// <summary>Writes the folds of a binary tree out, from the general fold.</summary>
internal static class BinaryFoldSources
{
    // What holds in every semiring, rounding or not.
    private static readonly ImmutableArray<SemiringRules> AnySemiring = [SemiringRules.Neutral, SemiringRules.Annihilating];

    private static readonly ArithmeticExpression Weight = new ArithmeticExpression.Variable(FoldResidual.Weight);

    /// <summary>The sum over the paths down from a vertex.</summary>
    public static Program Downward(ArithmeticExpression weight) => Single(
        new DownwardPathSumAlgebra<SymbolicVertex, FormulaArithmetic, ArithmeticExpression, Weighing>(new(weight)));

    /// <summary>The sum over the paths down to a leaf.</summary>
    public static Program ToLeaves(ArithmeticExpression weight) => Single(
        new LeafPathSumAlgebra<SymbolicVertex, FormulaArithmetic, ArithmeticExpression, Weighing>(new(weight)));

    /// <summary>The sum over all paths of a tree.</summary>
    public static Program Anywhere(ArithmeticExpression weight) => Parts(
        SymbolicVertex.Fold(
            new PathSumAlgebra<SymbolicVertex, FormulaArithmetic, ArithmeticExpression, Weighing>(new(weight)),
            slot => new PathSums<ArithmeticExpression>(InputOf(slot, 0), InputOf(slot, 1))),
        sums => [sums.Downward, sums.Anywhere]);

    /// <summary>The height and the size in one pass: two sums at once, each in a semiring of its own.</summary>
    public static Program HeightAndSize() => Parts(
        SymbolicVertex.Fold(
            new ZipFoldAlgebra<
                SymbolicVertex, ArithmeticExpression, ArithmeticExpression,
                DownwardPathSumAlgebra<SymbolicVertex, FormulaArithmetic, ArithmeticExpression, Weighing>,
                DownwardPathSumAlgebra<SymbolicVertex, FormulaArithmetic, ArithmeticExpression, Weighing>>(
                new(new(Weight)), new(new(FormulaArithmetic.One))),
            slot => (InputOf(slot, 0), InputOf(slot, 1))),
        both => [both.Item1, both.Item2]);

    /// <summary>The written-out types, each at its place in the repository.</summary>
    public static IReadOnlyList<GeneratedPage> Render() =>
    [
        new("DSAExperimentation/Recursion/Recurrences/TwoSlotFoldRecurrence.cs", RecurrenceSource()),
        new("DSAExperimentation/Relations/Graphs/Acyclic/Forests/Trees/Binary/Folding/BinaryPathSum.cs", LibrarySource()),
        new("DSAExperimentation.Experiments/Families/Folding/WrittenOutPathSums.cs", ClosedFold.Source()),
        new($"{LearningConstants.LearningFolder}/{LearningConstants.GeneratedFolder}/{BinaryFoldPage.LinkFromGeneratedRoot}", BinaryFoldPage.Render()),
    ];

    /// <summary>What is left of the general fold when only the shape is fixed: which results the algebra is handed.</summary>
    public static Open ShapeAlone() => SymbolicVertex.Fold<Handed, string>(default, FoldText.NameOf);

    private static Program Single<TAlgebra>(TAlgebra algebra)
        where TAlgebra : struct, IFoldAlgebra<SymbolicVertex, ArithmeticExpression> =>
        Parts(SymbolicVertex.Fold(algebra, slot => InputOf(slot, 0)), formula => [formula]);

    private static ArithmeticExpression InputOf(int slot, int part) => new ArithmeticExpression.Variable(FoldResidual.InputOf(slot, part));

    private static Program Parts<TResult>(Transitions.Machines.OracleDecisionTree<int, TResult> fold, Func<TResult, Formulas> parts) =>
        fold.Fold<Program>(
            result => new Program.Leaf(parts(result)),
            (slot, whenEmpty, whenTaken) => new Program.Query(slot, whenEmpty, whenTaken));

    private static string RecurrenceSource()
    {
        const int bodyDepth = 2;

        return $$"""
            using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
            using DSAExperimentation.Relations.Graphs.Folding;

            namespace DSAExperimentation.Recursion.Recurrences;

            // Not written by hand: {{SpecializedSources.RefreshCommand}}
            //
            // It is what FoldRecurrence does at a vertex with two places for children, after each way they can be taken. The list
            // of the children is gone, with the loop over it and the array for the results. The general fold looks {{SymbolicVertex.LooksOfTheGeneralFold()}} times
            // whether a place is taken; {{ShapeAlone().Depth}} of those are different questions, and those are asked here.
            //
            // The algebra is any, and the recursion is handed in as before, so this can stand wherever the general recurrence can:
            // under Memoizer for a graph with shared vertices, in one layer of a LayeredRecurrence, or handed to itself for a tree.
            /// <summary>The fold over the two places of a vertex, as a recurrence over the vertices.</summary>
            /// <typeparam name="TSource">Finds the places of a vertex.</typeparam>
            /// <typeparam name="TVertex">The vertex type.</typeparam>
            /// <typeparam name="TSlots">The places of one vertex.</typeparam>
            /// <typeparam name="TAlgebra">How a vertex's result follows from its children's results.</typeparam>
            /// <typeparam name="TResult">The result type.</typeparam>
            /// <param name="source">Finds the places of a vertex.</param>
            /// <param name="algebra">The algebra.</param>
            public sealed class TwoSlotFoldRecurrence<TSource, TVertex, TSlots, TAlgebra, TResult>(TSource source, TAlgebra algebra)
                : IRecurrence<TVertex, TResult>
                where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
                where TVertex : notnull
                where TSlots : struct, IBinaryChildSlots<TVertex>
                where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
            {
                /// <inheritdoc/>
                public TResult Replay(TVertex state, IRecurrence<TVertex, TResult> rest)
                {
                    var slots = source.SlotsOf(state);


            """ + Branches(ShapeAlone(), bodyDepth) + "    }\n}\n";
    }

    private static string Branches(Open program, int depth)
    {
        var margin = new string(' ', 4 * depth);

        return program is Open.Query(var slot, var whenEmpty, var whenTaken)
            ? $"{margin}if (slots.HasChildIn({SlotName(slot)}))\n{margin}{{\n"
              + $"{margin}    var {FoldText.NameOf(slot)} = rest.Replay(slots.ChildIn({SlotName(slot)})!, rest);\n\n"
              + Branches(whenTaken, depth + 1) + $"{margin}}}\n\n" + Branches(whenEmpty, depth)
            : $"{margin}return algebra.Combine(state, [{((Open.Leaf)program).Value}]);\n";
    }

    private static string SlotName(int slot) => slot == 0 ? "BinaryChildSlot.Left" : "BinaryChildSlot.Right";

    private static string LibrarySource() =>
        $$"""
        using DSAExperimentation.Operations.Semirings;
        using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;
        using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;

        namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Folding;

        // Not written by hand: {{SpecializedSources.RefreshCommand}}
        //
        // The three sums over paths, for a tree with two places at each vertex. Each is what FoldRecurrence does with the algebra
        // of the same sum: the general fold was run at a vertex that is not known, and what it did stands here. A place that is
        // empty has no question of its own where the laws named below make the result the same as for "no way".
        //
        // The vertices reached must form a tree. A vertex that is reached twice is worked out twice, and a cycle does not end.
        /// <summary>Sums over the paths of a binary tree, in any semiring.</summary>
        public static class BinaryPathSum
        {

        """
        + Method("Downward", "over all paths down from a vertex", "TValue", Downward(Weight), ["TSemiring"], [], parts => parts[0]) + "\n"
        + Method("ToLeaves", "over the paths from a vertex down to a leaf", "TValue", ToLeaves(Weight), ["TSemiring"], [], parts => parts[0]) + "\n"
        + Method("Anywhere", "over all paths below a vertex, and over those that begin there", "PathSums<TValue>", Anywhere(Weight), ["TSemiring", "TSemiring"],
            ["Downward", "Anywhere"], parts => $"new({string.Join(", ", parts)})")
        + "}\n";

    private static string Method(
        string name, string what, string result, Program general, ImmutableArray<string> semirings, ImmutableArray<string> parts, Func<IReadOnlyList<string>, string> together)
    {
        var residual = FoldResidual.Of(general, [.. semirings.Select(_ => AnySemiring)], isOneWelcome: false);
        var needed = residual.Rules.Contains(SemiringRules.Annihilating) ? SemiringRules.Annihilating : SemiringRules.Neutral;
        var contract = needed == SemiringRules.Neutral ? "ISemiringOperations" : "IRoundedSemiring";
        var text = FoldText.Of(residual, new(
            slot => $"slots.HasChildIn({SlotName(slot)})",
            slot => $"{name}<TSource, TVertex, TSlots, TSemiring, TValue, TWeight>(source, slots.ChildIn({SlotName(slot)})!, weight)",
            "own", [.. semirings.Select(_ => SemiringWords.Open)], parts, together));

        return $$"""
                // Holds because {{needed.Needs}}.
                /// <summary>The sum {{what}}, of the product of the weights on each.</summary>
                /// <typeparam name="TSource">Finds the places of a vertex.</typeparam>
                /// <typeparam name="TVertex">The vertex type.</typeparam>
                /// <typeparam name="TSlots">The places of one vertex.</typeparam>
                /// <typeparam name="TSemiring">Adds up paths, and multiplies along one.</typeparam>
                /// <typeparam name="TValue">The value of a path.</typeparam>
                /// <typeparam name="TWeight">What each vertex adds to a path.</typeparam>
                /// <param name="source">Finds the places of a vertex.</param>
                /// <param name="vertex">The topmost vertex.</param>
                /// <param name="weight">What each vertex adds to a path.</param>
                /// <returns>The sum.</returns>
                public static {{result}} {{name}}<TSource, TVertex, TSlots, TSemiring, TValue, TWeight>(TSource source, TVertex vertex, TWeight weight)
                    where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
                    where TVertex : notnull
                    where TSlots : struct, IBinaryChildSlots<TVertex>
                    where TSemiring : struct, {{contract}}<TValue>
                    where TWeight : struct, IVertexWeight<TVertex, TValue>
                {
                    var slots = source.SlotsOf(vertex);
                    var own = weight.Of(vertex);

            """ + (residual.Program.Depth > 0 ? "\n" : string.Empty) + text + "    }\n";
    }

    // Combines by naming what it was handed.
    private readonly struct Handed : IFoldAlgebra<SymbolicVertex, string>
    {
        public string Empty => string.Empty;

        public string Combine(SymbolicVertex node, ReadOnlySpan<string> children) => string.Join(", ", children.ToArray());
    }
}
