using System.Collections.Immutable;
using DSAExperimentation.Recursion.Recurrences;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;
using DSAExperimentation.Relations.Graphs.Lines;

namespace DSAExperimentation.Learning.Specializations;

// The general recurrence runs here on the library's own line, at one place after another. The places are numbers as always.
// What is not known are the weights of the steps and the results at earlier places, so those are names, and what the
// recurrence gives is a formula in them. Past the place that the longest step reaches from the beginning, every place gives
// the same one. At that place itself the result at the beginning is a known number, so it is not the one to read it from.
//
// Before that a place has fewer steps to it, so it has a formula of its own, and those are what a program begins with. They
// are not needed where the formula of the later places gives the same, with "no way" for a place before the beginning. That
// may only be asked where no weight is, because a weight is defined for steps from places that exist.
/// <summary>What the sum over the walks along a line does at each place, for one length of the longest step.</summary>
/// <param name="Longest">The length of the longest step.</param>
/// <param name="First">The formulas of the places that not every step can reach, from the place 0 on.</param>
/// <param name="Later">The formula of every place after those.</param>
internal sealed record LineWalkProgram(int Longest, ImmutableArray<ArithmeticExpression> First, ArithmeticExpression Later)
{
    /// <summary>Runs the general recurrence.</summary>
    /// <param name="longest">The length of the longest step.</param>
    /// <param name="isFree">Whether steps of a length weigh nothing, so that their weight is the semiring's one.</param>
    public static LineWalkProgram Of(int longest, Predicate<int> isFree)
    {
        var steps = new Steps(longest, isFree);
        return new(longest, [.. Enumerable.Range(0, longest).Select(place => At(place, steps))], At(longest + 1, steps));
    }

    /// <summary>The input that stands for the weight of a step.</summary>
    public static int WeightOf(int length) => 2 * length;

    /// <summary>The input that stands for the result so many places back.</summary>
    public static int ResultBack(int length) => (2 * length) + 1;

    /// <summary>The length that an input is about, and whether it is the weight of the step or the result where it comes from.</summary>
    public static (int Length, bool IsWeight) Meaning(int input) => (input / 2, input % 2 == 0);

    /// <summary>Whether the first places need formulas of their own.</summary>
    public bool NeedsItsBeginning => !Enumerable.Range(1, Longest - 1).All(place => WithNothingBefore(place) == First[place]);

    /// <summary>The formula of the later places, at one of the first, with "no way" for the places before the beginning.</summary>
    private ArithmeticExpression? WithNothingBefore(int place)
    {
        var lengths = Enumerable.Range(place + 1, Longest - place).ToArray();
        var names = Later.FreeNames();

        return lengths.Any(length => names.Contains(WeightOf(length)))
            ? null
            : SemiringRules.Neutral.Shorten(TermNames.Substitute(
                Later,
                lengths.ToDictionary(ResultBack, _ => FormulaArithmetic.Zero).Append(new(ResultBack(place), FormulaArithmetic.One)).ToDictionary()));
    }

    private static ArithmeticExpression At(int place, Steps steps) =>
        new WalkSumRecurrence<
            LineOfSteps<ArithmeticExpression, Steps>, int, StepsBack<ArithmeticExpression, Steps>, OnlyEnd<FormulaArithmetic, int, ArithmeticExpression>,
            FormulaArithmetic, ArithmeticExpression>(new(steps), new(0)).Replay(place, new Earlier(place));

    private readonly struct Steps(int longest, Predicate<int> isFree) : IStepWeights<ArithmeticExpression>
    {
        public int Longest => longest;

        public ArithmeticExpression Of(int place, int length) =>
            isFree(length) ? FormulaArithmetic.One : new ArithmeticExpression.Variable(WeightOf(length));
    }

    // The result at the beginning is known: the one walk of no steps. The others have names.
    private sealed class Earlier(int place) : IRecurrence<int, ArithmeticExpression>
    {
        public ArithmeticExpression Replay(int state, IRecurrence<int, ArithmeticExpression> rest) =>
            state == 0 ? FormulaArithmetic.One : new ArithmeticExpression.Variable(ResultBack(place - state));
    }
}
