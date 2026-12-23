namespace DSAExperimentation.Domain.Mathematics.Category;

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

/// <summary>A natural-deduction checker for the implicational fragment.</summary>
public static class NaturalDeduction
{
    /// <summary>Verifies a proof by checking each rule application against earlier lines.</summary>
    /// <param name="lines">The proof lines in order.</param>
    /// <returns>True when every line is valid.</returns>
    public static bool Verify(IReadOnlyList<NaturalDeductionLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        var discharged = new HashSet<int>();

        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            if (line.Premises.Any(premise => premise < 0 || premise >= index))
            {
                return false;
            }

            switch (line.Rule)
            {
                case "assume":
                    if (line.Premises.Count != 0 || line.Discharged.HasValue)
                    {
                        return false;
                    }

                    break;
                case "impElim":
                    if (line.Premises.Count != 2
                        || lines[line.Premises[0]].Formula is not PropositionalImplies implication
                        || !Equals(implication.Left, lines[line.Premises[1]].Formula)
                        || !Equals(implication.Right, line.Formula))
                    {
                        return false;
                    }

                    break;
                case "impIntro":
                    if (line.Discharged is not { } assumption || assumption >= index
                        || !discharged.Add(assumption)
                        || lines[assumption].Rule != "assume"
                        || line.Premises.Count != 1
                        || lines[line.Premises[0]].Formula is not { } body
                        || line.Formula is not PropositionalImplies resultImplication
                        || !Equals(resultImplication.Left, lines[assumption].Formula)
                        || !Equals(resultImplication.Right, body))
                    {
                        return false;
                    }

                    break;
                default:
                    return false;
            }
        }

        return true;
    }
}
