using System.Collections.Immutable;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

namespace DSAExperimentation.Learning.Specializations;

using Formulas = ImmutableArray<ArithmeticExpression>;
using Program = Transitions.Machines.OracleDecisionTree<int, System.Collections.Immutable.ImmutableArray<Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic.ArithmeticExpression>>;

// The general fold treats a vertex with one child and a vertex with two as different vertices, because they are. For many
// algebras the difference does not matter: what comes out with a place empty is what comes out with the place taken, if the
// result there is taken to be some fixed value. Then the question need not be asked, and one formula does for all. Whether
// it is so is worked out here, by putting the value in and looking whether the two formulas are the same. It holds for the
// height of a tree and fails for the depth of its nearest leaf, and that is the whole difference between the two programs.
//
// "No way" is the first value to try, and the laws of a semiring usually allow it. Where they allow "the empty way" too,
// that one is taken: it is an ordinary number, 0 for a longest path, and not the end of the type.
/// <summary>What is left of a fold at one vertex: the questions still to ask, and the formulas after them.</summary>
/// <param name="Program">The questions about places, and the results after the answers. A place not asked for has <paramref name="WhenAbsent"/> for its results when it is empty.</param>
/// <param name="WhenAbsent">What to take, for each part of the result, where a place is empty and was not asked for.</param>
/// <param name="Rules">For each part of the result, the weakest set of rules under which this is the same as the general fold.</param>
internal sealed record FoldResidual(Program Program, Formulas WhenAbsent, ImmutableArray<SemiringRules> Rules)
{
    /// <summary>The number of places below a vertex.</summary>
    public const int Slots = 2;

    /// <summary>The input that stands for the weight of the vertex.</summary>
    public const int Weight = 0;

    /// <summary>The input that stands for one part of the result at a place.</summary>
    public static int InputOf(int slot, int part) => 1 + slot + (Slots * part);

    /// <summary>The place and the part of its result that an input stands for.</summary>
    public static (int Slot, int Part) PlaceOf(int input) => ((input - 1) % Slots, (input - 1) / Slots);

    /// <summary>Leaves out the questions that need not be asked, by rules that hold in the semiring at hand.</summary>
    /// <param name="general">What the general fold does.</param>
    /// <param name="known">For each part of the result, the sets of rules that hold for it, the weakest first.</param>
    /// <param name="isOneWelcome">Whether "the empty way" is to be taken for an empty place where that is as good as "no way".</param>
    public static FoldResidual Of(Program general, ImmutableArray<ImmutableArray<SemiringRules>> known, bool isOneWelcome)
    {
        ImmutableArray<SemiringRules> strongest = [.. known.Select(sets => sets[^1])];
        var best = Choices(known.Length)
            .Select(absent => new FoldResidual(WithoutNeedless(general, absent, strongest), absent, strongest))
            .OrderBy(residual => residual.Program.Outcomes)
            .ThenBy(residual => residual.WhenAbsent.Count(value => value == FormulaArithmetic.One) * (isOneWelcome ? -1 : 1))
            .First();

        for (var part = 0; part < known.Length; part++)
        {
            var enough = known[part].First(rules =>
                WithoutNeedless(general, best.WhenAbsent, best.Rules.SetItem(part, rules)).Outcomes == best.Program.Outcomes);
            best = best with { Rules = best.Rules.SetItem(part, enough) };
        }

        return best;
    }

    /// <summary>The same with shorter formulas, by one set of rules for each part of the result.</summary>
    public FoldResidual Shortened(IReadOnlyList<SemiringRules> rules) => this with
    {
        Rules = [.. rules],
        Program = Program.Fold<Program>(
            results => new Program.Leaf([.. results.Zip(rules, (result, own) => own.Shorten(result))]),
            (slot, whenEmpty, whenTaken) => new Program.Query(slot, whenEmpty, whenTaken)),
    };

    private static IEnumerable<Formulas> Choices(int parts) =>
        Enumerable.Range(0, 1 << parts).Select(choice => ImmutableArray.CreateRange(
            Enumerable.Range(0, parts).Select(part => ((choice >> part) & 1) == 0 ? FormulaArithmetic.Zero : FormulaArithmetic.One)));

    private static Program WithoutNeedless(Program general, Formulas absent, ImmutableArray<SemiringRules> rules) =>
        general.Fold<Program>(
            results => new Program.Leaf(results),
            (slot, whenEmpty, whenTaken) =>
                whenEmpty is Program.Leaf(var empty) && whenTaken is Program.Leaf(var taken) && IsNeedless(slot, empty, taken, absent, rules)
                    ? whenTaken
                    : new Program.Query(slot, whenEmpty, whenTaken));

    private static bool IsNeedless(int slot, Formulas empty, Formulas taken, Formulas absent, ImmutableArray<SemiringRules> rules)
    {
        var filled = Enumerable.Range(0, absent.Length).ToDictionary(part => InputOf(slot, part), part => absent[part]);

        return empty.Zip(taken, rules).All(part => part.Third.Shorten(part.First) == part.Third.Shorten(TermNames.Substitute(part.Second, filled)));
    }
}
