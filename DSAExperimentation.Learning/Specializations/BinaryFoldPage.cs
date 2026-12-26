using System.Globalization;
using System.Text;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

namespace DSAExperimentation.Learning.Specializations;

using Program = Transitions.Machines.OracleDecisionTree<int, System.Collections.Immutable.ImmutableArray<Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic.ArithmeticExpression>>;

/// <summary>Shows how each written-out fold follows from the general one, step by step.</summary>
internal static class BinaryFoldPage
{
    /// <summary>The page, from the folder of the generated pages.</summary>
    public const string LinkFromGeneratedRoot = "Derivations/BinaryTreeFolds.md";

    private const int Slots = FoldResidual.Slots;

    /// <summary>The page.</summary>
    public static string Render()
    {
        var looks = SymbolicVertex.LooksOfTheGeneralFold();
        var text = new StringBuilder(
            $$"""
            # From a fold over any graph to the program one writes by hand

            Not written by hand: `{{SpecializedSources.RefreshCommand}}`. Everything below comes out of running the general fold.

            Every row of this table can be used in place of every other, wherever its last column holds. The tests hold them all to
            the same results, and layers of different rows to the same results as well.

            | fold | what is fixed | what stays open | what falls away | why it may |
            |---|---|---|---|---|
            | `CheckedFold` | nothing | graph, order, algebra | | |
            | `DagFold` | no cycle | graph, order, algebra | the set of vertices that are open | no vertex is met again below itself |
            | `TreeFold` | one parent each | tree, order, algebra | the results kept for a second visit | no vertex is met twice |
            | `TwoSlotFoldRecurrence` | two places | tree or graph, algebra, recursion | the list of children, the loop, the array of results, {{looks - Slots}} of {{looks}} looks at a place | a place is taken or not, and that does not change while the vertex is worked on |
            | `BinaryPathSum` | the algebra | tree, semiring, weight | the call to the algebra, and the questions its laws make needless | see each sum below |
            | `WrittenOutPathSums` | the semiring and the nodes | nothing | the calls to the semiring, and what its laws make needless | see each sum below |

            The first two are one body, `FoldRecursion`, that is told what to remember, and `TreeFold` is that body with nothing to
            remember. The last three are worked out here: the general recurrence, `FoldRecurrence`, runs at a vertex about which
            nothing is known. It has to ask whether a place is taken, and it is run once for each way the answers can fall. What it
            gives is a formula in the results further down: `0` is "no way" and `1` "the empty way" of whatever semiring is used
            later, `+` chooses or adds up, `*` extends a way, `w` is the weight of the vertex, and `left` and `right` are the
            fold's own results there.

            Four LeetCode problems are such sums, and each is solved there by hand, by the general fold and by `BinaryPathSum`:
            104 (`Height`), 111 (`NearestLeaf`), 543 (`LongestPath`, less one to count edges) and 124 (`GreatestSum`).


            """);

        foreach (var fold in ClosedFold.All)
        {
            Append(text, fold);
        }

        return text.ToString().TrimEnd('\n') + "\n";
    }

    private static void Append(StringBuilder text, ClosedFold fold)
    {
        var residual = fold.Residual;
        text.Append(CultureInfo.InvariantCulture, $"## {fold.Name}\n\n{fold.Gives} It is {fold.Sum}.\n\n");
        text.Append("What the general fold gives after each answer:\n\n| left | right | result |\n|---|---|---|\n");

        foreach (var (taken, results) in Outcomes(fold.General, []))
        {
            text.Append(CultureInfo.InvariantCulture, $"| {Said(taken, 0)} | {Said(taken, 1)} | {string.Join(" and ", results.Select(result => $"`{Formula(result, fold)}`"))} |\n");
        }

        var absent = string.Join(" and ", residual.WhenAbsent.Select(value => $"`{Formula(value, fold)}`"));
        var needs = string.Join(" and ", residual.Rules.Select(rules => rules.Needs).Distinct());
        text.Append(residual.Program.Depth == 0
            ? $"\nThe four are one formula, with {absent} for the result at an empty place. That holds because {needs}.\n"
            : $"\nNo value for the empty places makes the four one formula, so {residual.Program.Outcomes} cases stay, with {absent} for the result at an empty place that is not asked about. That holds because {needs}.\n");
        text.Append(CultureInfo.InvariantCulture, $"\nIn the semiring's own operations, with what may be left out because {string.Join(" and ", fold.Shortest.Rules.Select(rules => rules.Needs).Distinct())}:\n\n```csharp\n{Dedented(fold.Method())}```\n\n");
    }

    private static IEnumerable<(Dictionary<int, bool> Taken, IEnumerable<ArithmeticExpression> Results)> Outcomes(Program program, Dictionary<int, bool> taken) =>
        program is Program.Query(var slot, var whenEmpty, var whenTaken)
            ? Outcomes(whenEmpty, new(taken) { [slot] = false }).Concat(Outcomes(whenTaken, new(taken) { [slot] = true }))
            : [(taken, ((Program.Leaf)program).Value)];

    private static string Said(Dictionary<int, bool> taken, int slot) => !taken.TryGetValue(slot, out var isTaken) ? "" : isTaken ? "taken" : "empty";

    private static string Formula(ArithmeticExpression formula, ClosedFold fold) => formula.Fold(new Reading(fold)).Text;

    private static string Dedented(string method) =>
        string.Concat(method.Split('\n').SkipLast(1).Select(line => (line.StartsWith("    ", StringComparison.Ordinal) ? line[4..] : line) + "\n"));

    private sealed class Reading(ClosedFold fold) : ArithmeticExpression.IReading<WrittenPart>
    {
        private const int Name = 2;

        public WrittenPart Variable(int index)
        {
            if (index == FoldResidual.Weight)
            {
                return new("w", Name);
            }

            var (slot, part) = FoldResidual.PlaceOf(index);
            return new(fold.Parts.IsEmpty ? FoldText.NameOf(slot) : $"{FoldText.NameOf(slot)}.{fold.Parts[part]}", Name);
        }

        public WrittenPart Constant(long value) => new(value.ToString(CultureInfo.InvariantCulture), Name);

        public WrittenPart Sum(WrittenPart left, WrittenPart right) => new($"{left.For(0)} + {right.For(1)}", 0);

        public WrittenPart Difference(WrittenPart left, WrittenPart right) => new($"{left.For(0)} - {right.For(1)}", 0);

        public WrittenPart Product(WrittenPart left, WrittenPart right) => new($"{left.For(1)} * {right.For(Name)}", 1);

        public WrittenPart Quotient(WrittenPart left, WrittenPart right) => new($"{left.For(1)} / {right.For(Name)}", 1);
    }
}
