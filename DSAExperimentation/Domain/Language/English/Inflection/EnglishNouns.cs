using System.Collections.Frozen;

namespace DSAExperimentation.Domain.Language.English.Inflection;

// A noun's plural is the regular -s but for a few closed groups: the Old English plurals ("men", "teeth",
// "children"), an f that turns to v, nouns that do not change, and Latin and Greek ones that keep their
// own. A compound inflects as its last word does, so "grandchild" and "midwife" are read by their ends;
// "human" only looks like a compound, and is listed to say so. Where usage allows two plurals the commoner
// in edited prose is given, so "indexes" but "matrices".
/// <summary>The plurals of English nouns.</summary>
public static class EnglishNouns
{
    // "Analysis", "analyses", from Greek; the shortest such noun is "basis".
    private const string GreekEnding = "sis";
    private const int ShortestGreek = 5;

    private static readonly FrozenDictionary<string, string> s_irregular = WordTable.EntriesOf("""
        child children|die dice|foot feet|goose geese|louse lice|man men|mouse mice|ox oxen|person people|tooth teeth
        woman women
        calf calves|elf elves|half halves|hoof hooves|knife knives|leaf leaves|life lives|loaf loaves|scarf scarves
        self selves|sheaf sheaves|shelf shelves|thief thieves|wife wives|wolf wolves
        bison bison|chassis chassis|deer deer|fish fish|moose moose|offspring offspring|salmon salmon|series series
        sheep sheep|species species|trout trout
        alga algae|alumna alumnae|alumnus alumni|axis axes|bacterium bacteria|cactus cacti|corpus corpora
        criterion criteria|datum data|focus foci|fungus fungi|genus genera|larva larvae|locus loci|matrix matrices
        medium media|nucleus nuclei|phenomenon phenomena|radius radii|simplex simplices|spectrum spectra
        stimulus stimuli|stratum strata|vertebra vertebrae|vertex vertices
        """).ToFrozenDictionary(pair => pair[0], pair => pair[1], StringComparer.Ordinal);

    // Words long enough to know at the end of a compound; "woman" stands before the "man" in it.
    private static readonly string[] s_heads =
        ["woman", "man", "child", "person", "tooth", "mouse", "foot", "wife", "knife", "leaf", "shelf", "self", "wolf", "loaf"];

    private static readonly FrozenSet<string> s_notCompounds =
        WordTable.WordsOf("ataman brahman caiman cayman german human norman ottoman roman shaman talisman");

    /// <summary>Finds a noun's plural.</summary>
    /// <param name="noun">The noun, singular and lowercase.</param>
    /// <returns>Its plural: "cats", "children", "halves", "sheep", "analyses".</returns>
    public static string Plural(string noun)
    {
        ArgumentException.ThrowIfNullOrEmpty(noun);

        if (s_irregular.TryGetValue(noun, out var plural))
        {
            return plural;
        }

        if (noun.Length >= ShortestGreek && noun.EndsWith(GreekEnding, StringComparison.Ordinal))
        {
            return noun[..^2] + "es";
        }

        // "Aircraft" and "hovercraft" do not change; "crafts" and "handicrafts" are the skills.
        if (noun.EndsWith("craft", StringComparison.Ordinal) && noun is not ("craft" or "handicraft"))
        {
            return noun;
        }

        var head = s_notCompounds.Contains(noun) ? null : Array.Find(s_heads, word => noun.EndsWith(word, StringComparison.Ordinal));

        return head is null ? SuffixSpelling.WithS(noun) : noun[..^head.Length] + s_irregular[head];
    }
}
