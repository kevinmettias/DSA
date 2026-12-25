using System.Collections.Immutable;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

/// <summary>The cheapest of several equal formulas, with the reasons for the choice.</summary>
/// <param name="Formula">The formula that was chosen.</param>
/// <param name="Cost">What it costs.</param>
/// <param name="Measurement">Where that cost comes from.</param>
/// <param name="Steps">The rules that lead to it from the formula that was asked about, each with its law.</param>
/// <param name="IsComplete">Whether every formula the rules reach was compared, and not only as many as were allowed.</param>
public sealed record ChosenFormula(
    ArithmeticExpression Formula, double Cost, string Measurement, ImmutableArray<ArithmeticRule> Steps, bool IsComplete);
