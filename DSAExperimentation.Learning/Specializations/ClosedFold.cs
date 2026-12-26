using System.Collections.Immutable;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

namespace DSAExperimentation.Learning.Specializations;

using Program = Transitions.Machines.OracleDecisionTree<int, System.Collections.Immutable.ImmutableArray<Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic.ArithmeticExpression>>;

// The last step: the semiring is named, so its laws may be used and its operations written as int's own. Each of these is
// one of the general sums with nothing left open, for linked nodes that hold an int.
/// <summary>A fold of a binary tree with every choice made.</summary>
/// <param name="Name">The method.</param>
/// <param name="Gives">What it gives.</param>
/// <param name="Sum">The general sum it is.</param>
/// <param name="General">What the general fold does at one vertex.</param>
/// <param name="Weight">What a vertex adds to a path.</param>
/// <param name="Words">The semiring of each part of the result.</param>
/// <param name="Rules">For each part, the sets of rules that hold for it, the weakest first.</param>
/// <param name="Parts">The names of the parts, or none when the result is one value.</param>
internal sealed record ClosedFold(
    string Name, string Gives, string Sum, Program General, string Weight, ImmutableArray<SemiringWords> Words, ImmutableArray<ImmutableArray<SemiringRules>> Rules, ImmutableArray<string> Parts)
{
    private const string Step = "1";
    private const string Value = "node.Value";
    private static readonly ArithmeticExpression Weighed = new ArithmeticExpression.Variable(FoldResidual.Weight);

    /// <summary>All of them.</summary>
    public static ImmutableArray<ClosedFold> All { get; } =
    [
        new("Size", "The number of vertices.", "the sum over every path down, in plus and times, with weight 1",
            BinaryFoldSources.Downward(FormulaArithmetic.One), Step, [SemiringWords.PlusTimes], [Counting], []),
        new("Height", "The number of vertices on the longest path down.", "the sum over every path down, in maximum and plus, with a step as weight",
            BinaryFoldSources.Downward(Weighed), Step, [SemiringWords.MaxPlus], [Steps], []),
        new("HeightAndSize", "The height and the size, in one pass.", "the two sums above side by side",
            BinaryFoldSources.HeightAndSize(), Step, [SemiringWords.MaxPlus, SemiringWords.PlusTimes], [Steps, Counting], ["Height", "Size"]),
        new("NearestLeaf", "The number of vertices on the shortest path down to a leaf.", "the sum over every path to a leaf, in minimum and plus, with a step as weight",
            BinaryFoldSources.ToLeaves(Weighed), Step, [SemiringWords.MinPlus], [Values], []),
        new("LongestPath", "The number of vertices on the longest path down, and on the longest path anywhere.", "the sum over every path, in maximum and plus, with a step as weight",
            BinaryFoldSources.Anywhere(Weighed), Step, [SemiringWords.MaxPlus, SemiringWords.MaxPlus], [Steps, Steps], ["Downward", "Anywhere"]),
        new("GreatestSum", "The greatest sum on a path down, and on a path anywhere.", "the sum over every path, in maximum and plus, with the vertex's value as weight",
            BinaryFoldSources.Anywhere(Weighed), Value, [SemiringWords.MaxPlus, SemiringWords.MaxPlus], [Values, Values], ["Downward", "Anywhere"]),
    ];

    private static ImmutableArray<SemiringRules> Counting => [SemiringRules.Neutral, SemiringRules.Annihilating, SemiringRules.Semiring];

    private static ImmutableArray<SemiringRules> Values => [.. Counting, SemiringRules.Choosing];

    // In maximum and plus a step is 1 and the empty way 0, so no path is worse than the empty one.
    private static ImmutableArray<SemiringRules> Steps => [.. Values, SemiringRules.NothingBelowOne];

    /// <summary>What is left of the general fold when the needless questions are gone.</summary>
    public FoldResidual Residual => FoldResidual.Of(General, Rules, isOneWelcome: true);

    /// <summary>The same with everything taken out that these laws allow.</summary>
    public FoldResidual Shortest => Residual.Shortened([.. Rules.Select(sets => sets[^1])]);

    /// <summary>The file with all of them.</summary>
    public static string Source() =>
        $$"""
        using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

        namespace DSAExperimentation.Experiments.Families.Folding;

        // Not written by hand: {{SpecializedSources.RefreshCommand}}
        //
        // What is left of the general fold when every choice is made: the shape, the algebra, the semiring, and how a tree is kept.
        // Each was worked out by running the general fold at a vertex that is not known. The steps in between are on the page
        // DSAExperimentation.Learning/Generated/Derivations/BinaryTreeFolds.md. No sum may leave the type.
        /// <summary>Folds of a binary tree, written out for int and for linked nodes.</summary>
        internal static class WrittenOutPathSums
        {

        """ + string.Join("\n", All.Select(fold => fold.Method())) + "}\n";

    /// <summary>The method.</summary>
    public string Method()
    {
        var residual = Shortest;
        var surroundings = new FoldSurroundings(
            slot => $"{Child(slot)} is not null", slot => $"{Name}({Child(slot)})", Weight, Words, Parts,
            parts => Parts.IsEmpty ? parts[0] : $"({string.Join(", ", parts)})", TakesNothing: true);
        var result = Parts.IsEmpty ? "int" : $"({string.Join(", ", Parts.Select(part => $"int {part}"))})";
        var nothing = $"        if (node is null)\n        {{\n            return {surroundings.Absent(residual)};\n        }}\n\n";

        return $"    /// <summary>{Gives}</summary>\n"
            + $"    public static {result} {Name}(BinaryTreeNode<int>? node)\n    {{\n{nothing}{FoldText.Of(residual, surroundings)}    }}\n";
    }

    private static string Child(int slot) => slot == 0 ? "node.Left" : "node.Right";
}
