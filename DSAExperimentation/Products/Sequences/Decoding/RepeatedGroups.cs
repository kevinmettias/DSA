using System.Globalization;

namespace DSAExperimentation.Products.Sequences.Decoding;

// Texts that write a multiset with repetition counts: symbols side by side, each followed by how many times
// it occurs, and a parenthesized group followed by how many times the whole group does - Ca(OH)2. A missing
// count is one. The value is the free commutative monoid's: writing side by side adds counts and a group's
// repetition multiplies them, so nesting is a product along the path to a symbol. Open groups are kept on
// a stack rather than the call stack, so nesting is bounded by memory alone.
//
// Complexity law: O(length) symbols read, plus a merge of each group's distinct symbols when it closes.
/// <summary>Counts the symbols of a text written with repetition counts and nested groups.</summary>
public static class RepeatedGroups
{
    private const char Open = '(';
    private const char Close = ')';

    /// <summary>Counts how many times each symbol occurs once every repetition is written out.</summary>
    /// <typeparam name="TLexer">How the text's symbols are spelled.</typeparam>
    /// <param name="text">The text.</param>
    /// <returns>Each symbol's count.</returns>
    /// <exception cref="FormatException">A parenthesis has no partner, or no symbol starts where one must.</exception>
    /// <exception cref="OverflowException">A count is past what an int holds.</exception>
    public static Dictionary<string, int> Count<TLexer>(string text)
        where TLexer : struct, ISymbolLexer
    {
        ArgumentNullException.ThrowIfNull(text);
        var enclosing = new Stack<Dictionary<string, int>>();
        var counts = NewCounts();
        var position = 0;

        // Each step reads one symbol or one parenthesis and gives back the counts of the group then open.
        while (position < text.Length)
        {
            counts = text[position] switch
            {
                Open => OpenGroup(enclosing, counts, ref position),
                Close => CloseGroup(enclosing, counts, text, ref position),
                _ => AddSymbol<TLexer>(counts, text, ref position),
            };
        }

        if (enclosing.Count > 0)
        {
            throw new FormatException($"Unclosed '{Open}' in '{text}'.");
        }

        return counts;
    }

    private static Dictionary<string, int> OpenGroup(
        Stack<Dictionary<string, int>> enclosing, Dictionary<string, int> counts, ref int position)
    {
        position++;
        enclosing.Push(counts);

        return NewCounts();
    }

    // Adds the group just closed, as often as the count after it says, to the one around it, which it returns.
    private static Dictionary<string, int> CloseGroup(
        Stack<Dictionary<string, int>> enclosing, Dictionary<string, int> group, string text, ref int position)
    {
        if (!enclosing.TryPop(out var outer))
        {
            throw new FormatException($"Unexpected '{Close}' in '{text}'.");
        }

        position++;
        var repetitions = ReadCount(text, ref position);

        foreach (var (symbol, count) in group)
        {
            Add(outer, symbol, checked(count * repetitions));
        }

        return outer;
    }

    private static Dictionary<string, int> AddSymbol<TLexer>(Dictionary<string, int> counts, string text, ref int position)
        where TLexer : struct, ISymbolLexer
    {
        var symbol = ReadSymbol<TLexer>(text, ref position);
        var count = ReadCount(text, ref position);
        Add(counts, symbol, count);

        return counts;
    }

    private static string ReadSymbol<TLexer>(string text, ref int position)
        where TLexer : struct, ISymbolLexer
    {
        var rest = text.AsSpan(position);
        var length = TLexer.LengthOfSymbolAt(rest);

        if (length == 0)
        {
            throw new FormatException($"No symbol starts at '{rest}' in '{text}'.");
        }

        position += length;

        return rest[..length].ToString();
    }

    private static Dictionary<string, int> NewCounts() => new(StringComparer.Ordinal);

    private static int ReadCount(string text, ref int position)
    {
        var start = position;

        while (position < text.Length && char.IsAsciiDigit(text[position]))
        {
            position++;
        }

        var digits = text.AsSpan(start, position - start);

        return digits.IsEmpty ? 1 : int.Parse(digits, CultureInfo.InvariantCulture);
    }

    private static void Add(Dictionary<string, int> counts, string symbol, int count) =>
        counts[symbol] = checked(counts.GetValueOrDefault(symbol) + count);
}
