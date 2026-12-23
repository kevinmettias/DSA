namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>An implicational propositional formula.</summary>
public abstract record PropositionalFormula;

/// <summary>An atomic proposition.</summary>
/// <param name="Name">The atom name.</param>
public sealed record PropositionalAtom(string Name) : PropositionalFormula;

/// <summary>A material implication.</summary>
/// <param name="Left">The antecedent.</param>
/// <param name="Right">The consequent.</param>
public sealed record PropositionalImplies(PropositionalFormula Left, PropositionalFormula Right) : PropositionalFormula;

/// <summary>One Hilbert-style proof line: a formula justified by an axiom or modus ponens.</summary>
/// <param name="Formula">The line's formula.</param>
/// <param name="IsAxiom">Whether the line is an axiom instance.</param>
/// <param name="Premises">The premise line indices for modus ponens, empty for an axiom.</param>
public sealed record HilbertLine(PropositionalFormula Formula, bool IsAxiom, IReadOnlyList<int> Premises);

/// <summary>An implicational Hilbert proof system with axioms K and S and modus ponens.</summary>
public static class HilbertSystem
{
    /// <summary>Checks whether a formula is an instance of the K or S axiom schemas.</summary>
    /// <param name="formula">The candidate formula.</param>
    /// <returns>True when it is a K or S instance.</returns>
    public static bool IsAxiom(PropositionalFormula formula) => IsK(formula) || IsS(formula);

    /// <summary>Checks a Hilbert-style proof line by line.</summary>
    /// <param name="lines">The proof lines in order.</param>
    /// <returns>True when every line is justified.</returns>
    public static bool Verify(IReadOnlyList<HilbertLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);

        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];

            if (line.IsAxiom)
            {
                if (!IsAxiom(line.Formula))
                {
                    return false;
                }

                continue;
            }

            if (line.Premises.Count != 2
                || line.Premises.Any(premise => premise < 0 || premise >= index))
            {
                return false;
            }

            if (lines[line.Premises[0]].Formula is not PropositionalImplies implication
                || !Equals(implication.Left, lines[line.Premises[1]].Formula)
                || !Equals(implication.Right, line.Formula))
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsK(PropositionalFormula formula) =>
        formula is PropositionalImplies(var first, PropositionalImplies(var inner, var second))
        && second == first;

    private static bool IsS(PropositionalFormula formula) =>
        formula is PropositionalImplies(
            PropositionalImplies(var first, PropositionalImplies(var second, var third)),
            PropositionalImplies(
                PropositionalImplies(var firstAgain, var secondAgain),
                PropositionalImplies(var firstAgainAgain, var thirdAgain)))
        && first == firstAgain
        && first == firstAgainAgain
        && second == secondAgain
        && third == thirdAgain;
}
