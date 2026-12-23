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
        var position = 0;
        var counts = ParseSequence(formula, ref position, closing: null);

        if (position != formula.Length)
        {
            throw new FormatException($"Unexpected trailing text in formula '{formula}'.");
        }

        return new ChemicalComposition(counts);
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

    private static Dictionary<string, int> SumSide(string side)
    {
        var totals = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var term in side.Split('+', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            var digits = term.TakeWhile(char.IsDigit).ToArray();
            var coefficientText = new string(digits);
            var coefficient = coefficientText.Length == 0 ? 1 : int.Parse(coefficientText, System.Globalization.CultureInfo.InvariantCulture);
            var formulaText = term[coefficientText.Length..];
            var parsed = Parse(formulaText);
            foreach (var (symbol, count) in parsed.Counts)
            {
                totals[symbol] = totals.GetValueOrDefault(symbol) + (count * coefficient);
            }
        }

        return totals;
    }

    private static Dictionary<string, int> ParseSequence(string text, ref int position, char? closing)
    {
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);

        while (position < text.Length)
        {
            var character = text[position];
            if (character == closing)
            {
                position++;
                return counts;
            }

            if (character == '(')
            {
                position++;
                var inner = ParseSequence(text, ref position, ')');
                var multiplier = ReadCount(text, ref position);
                foreach (var (innerSymbol, innerCount) in inner)
                {
                    counts[innerSymbol] = counts.GetValueOrDefault(innerSymbol) + (innerCount * multiplier);
                }

                continue;
            }

            if (character == ')' || character == '=' || character == '+')
            {
                throw new FormatException($"Unexpected '{character}' in formula '{text}'.");
            }

            var symbolStart = position;
            position++;
            if (position < text.Length && char.IsLower(text[position]))
            {
                position++;
            }

            var symbol = text[symbolStart..position];
            if (ChemicalElements.BySymbol(symbol) is null)
            {
                throw new FormatException($"Unknown element symbol '{symbol}'.");
            }

            var atomCount = ReadCount(text, ref position);
            counts[symbol] = counts.GetValueOrDefault(symbol) + atomCount;
        }

        if (closing is not null)
        {
            throw new FormatException("Unclosed parenthesis in formula.");
        }

        return counts;
    }

    private static int ReadCount(string text, ref int position)
    {
        var start = position;
        while (position < text.Length && char.IsDigit(text[position]))
        {
            position++;
        }

        return position == start ? 1 : int.Parse(text[start..position], System.Globalization.CultureInfo.InvariantCulture);
    }
}
