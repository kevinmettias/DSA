namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

/// <summary>One line of a natural-deduction proof for implicational logic.</summary>
/// <param name="Rule">The rule: assume, implication introduction, or implication elimination.</param>
/// <param name="Formula">The line's formula.</param>
/// <param name="Premises">The premise line indices.</param>
/// <param name="Discharged">The assumption line discharged by implication introduction.</param>
public sealed record NaturalDeductionLine(
    string Rule,
    PropositionalFormula Formula,
    IReadOnlyList<int> Premises,
    int? Discharged = null);

// Each line carries the assumption lines it rests on. An assumption rests on itself, an elimination on what both its
// premises rest on, and an introduction on what its premise rests on less the assumption it discharges.
/// <summary>A natural-deduction checker for the implicational fragment.</summary>
public static class NaturalDeduction
{
    internal const string Assume = "assume";
    internal const string Elimination = "impElim";
    internal const string Introduction = "impIntro";

    /// <summary>Verifies a proof: every line follows its rule, and the last line rests on no assumption.</summary>
    /// <param name="lines">The proof lines in order.</param>
    /// <returns>True when the lines prove the last line's formula.</returns>
    public static bool Verify(IReadOnlyList<NaturalDeductionLine> lines) => OpenAssumptions(lines) is { Count: 0 };

    /// <summary>The assumptions the last line's formula is derived from.</summary>
    /// <param name="lines">The derivation lines in order.</param>
    /// <returns>The undischarged assumption lines, or null when a line breaks its rule or there are no lines.</returns>
    public static IReadOnlySet<int>? OpenAssumptions(IReadOnlyList<NaturalDeductionLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        var open = new List<HashSet<int>>();
        foreach (var line in lines)
        {
            if (line.Premises.Any(premise => premise < 0 || premise >= open.Count)
                || OpenAfter(line, lines, open) is not { } assumptions)
            {
                return null;
            }

            open.Add(assumptions);
        }

        return open.LastOrDefault();
    }

    // What the line at the end of the checked ones rests on, or null when it does not follow from them.
    private static HashSet<int>? OpenAfter(
        NaturalDeductionLine line, IReadOnlyList<NaturalDeductionLine> lines, List<HashSet<int>> open)
    {
        switch (line.Rule)
        {
            case Assume when line is { Premises: [], Discharged: null }:
                return [open.Count];
            case Elimination when line is { Premises: [var function, var argument], Discharged: null }
                && lines[function].Formula.Equals(new PropositionalImplies(lines[argument].Formula, line.Formula)):
                return [.. open[function], .. open[argument]];
            case Introduction when line is { Premises: [var body], Discharged: { } discharged }
                && lines.Take(open.Count).ElementAtOrDefault(discharged)?.Rule == Assume
                && line.Formula.Equals(new PropositionalImplies(lines[discharged].Formula, lines[body].Formula)):
                return [.. open[body].Where(assumption => assumption != discharged)];
            default:
                return null;
        }
    }
}
