using System.Collections.Frozen;
using System.Collections.Immutable;

namespace DSAExperimentation.Domain.Language.English.Inflection;

// The lists of exceptions are kept as running text, words apart by spaces and entries by bars or lines,
// so a list of a hundred verbs reads as a grammar book prints it.
/// <summary>Reads lists of words written as text.</summary>
internal static class WordTable
{
    private static readonly char[] s_betweenEntries = ['|', '\r', '\n'];
    private static readonly char[] s_betweenWords = [' ', '\r', '\n'];

    /// <summary>Reads a set of words.</summary>
    /// <param name="text">The words, apart by spaces or lines.</param>
    /// <returns>The set.</returns>
    public static FrozenSet<string> WordsOf(string text) =>
        text.Split(s_betweenWords, StringSplitOptions.RemoveEmptyEntries).ToFrozenSet(StringComparer.Ordinal);

    /// <summary>Reads entries of several words each.</summary>
    /// <param name="text">The entries, apart by bars or lines.</param>
    /// <returns>Each entry's words, in order.</returns>
    public static ImmutableArray<string[]> EntriesOf(string text) =>
    [
        .. text.Split(s_betweenEntries, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(entry => entry.Split(' ')),
    ];
}
