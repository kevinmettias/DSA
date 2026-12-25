namespace DSAExperimentation.Products.Sequences.Decoding;

// Where one symbol of an alphabet ends when its symbols are spelled with different numbers of characters
// and written with nothing between them.
/// <summary>Reads one symbol off the front of a text, as a static strategy.</summary>
public interface ISymbolLexer
{
    /// <summary>Measures the symbol a text starts with.</summary>
    /// <param name="text">The text left to read, never empty.</param>
    /// <returns>The symbol's length in characters, or 0 when no symbol starts here.</returns>
    static abstract int LengthOfSymbolAt(ReadOnlySpan<char> text);
}
