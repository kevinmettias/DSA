using System.Globalization;
using DSAExperimentation.Products.Sequences.Decoding;

namespace DSAExperimentation.Domain.Science.Chemistry;

/// <summary>A parsed chemical formula: element symbol to atom count.</summary>
/// <param name="Counts">The atom count per element symbol.</param>
public sealed record ChemicalComposition(IReadOnlyDictionary<string, int> Counts)
{
    /// <summary>Gets the count of one element in the formula.</summary>
    /// <param name="symbol">The element symbol.</param>
    /// <returns>The atom count, zero when absent.</returns>
    public int this[string symbol] => Counts.TryGetValue(symbol, out var count) ? count : 0;
}

/// <summary>Parser for nested chemical formula notation ((element, count) multisets).</summary>
public static class ChemicalFormula
{
    /// <summary>Parses a chemical formula such as Ca(OH)2 or C6H12O6.</summary>
    /// <param name="formula">The formula text.</param>
    /// <returns>The element-count composition.</returns>
    public static ChemicalComposition Parse(string formula)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(formula);
        return new ChemicalComposition(RepeatedGroups.Count<ElementSymbols>(formula));
    }

    /// <summary>Checks whether a reaction equation is balanced by element counts.</summary>
    /// <param name="equation">An equation such as 2H2 + O2 = 2H2O.</param>
    /// <returns>True when both sides have equal counts of every element.</returns>
    public static bool IsBalanced(string equation)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(equation);
        var sides = equation.Split('=');
        if (sides.Length != 2)
        {
            throw new FormatException("A chemical equation needs exactly one '='.");
        }

        var left = SumSide(sides[0]);
        var right = SumSide(sides[1]);
        return left.Count == right.Count && left.All(pair => right.TryGetValue(pair.Key, out var count) && count == pair.Value);
    }

    // Every term's atoms, each term's count multiplied by its leading coefficient.
    private static Dictionary<string, int> SumSide(string side) =>
        side.Split('+', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .SelectMany(AtomsOf)
            .GroupBy(atoms => atoms.Symbol, atoms => atoms.Count, StringComparer.Ordinal)
            .ToDictionary(atoms => atoms.Key, atoms => atoms.Sum(), StringComparer.Ordinal);

    private static IEnumerable<(string Symbol, int Count)> AtomsOf(string term)
    {
        var digits = term.TakeWhile(char.IsAsciiDigit).Count();
        var coefficient = digits == 0 ? 1 : int.Parse(term.AsSpan(0, digits), CultureInfo.InvariantCulture);
        return Parse(term[digits..]).Counts.Select(atoms => (atoms.Key, checked(atoms.Value * coefficient)));
    }

    // An element's symbol: one letter, or two when the second is lower case.
    private readonly struct ElementSymbols : ISymbolLexer
    {
        public static int LengthOfSymbolAt(ReadOnlySpan<char> text)
        {
            var length = text.Length > 1 && char.IsLower(text[1]) ? 2 : 1;
            return ChemicalElements.BySymbol(text[..length].ToString()) is null ? 0 : length;
        }
    }
}
