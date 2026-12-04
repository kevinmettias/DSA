namespace DSAExperimentation.Learning.Model;

// The twelve authored sections a concept page carries first, in ARCHITECTURE 21.4's order, and the
// heading marker they are written under. The titles and the marker are declared once here: the page
// writer reads the concept's Markdown through BodiesOf rather than keeping a second list of titles,
// and a section the document omits comes back with a null body for the writer to fill in. The prose
// under any one heading is read by BodyUnder, which a specialization record's prose also uses.
internal static class ConceptSections
{
    internal const string Marker = "##";

    private const char HeadingChar = '#';

    private const int SectionLevel = 2;

    internal static IReadOnlyList<string> Titles { get; } =
    [
        "Definition",
        "Mathematical foundations",
        "Computational model",
        "Preconditions",
        "Invariants",
        "Derivation",
        "General implementation",
        "Specialization axes",
        "Failure conditions",
        "Deviations",
        "Complexity",
        "Interview derivation",
    ];

    // One entry per title, in the order the page writes them; Body is the authored prose under the
    // title's heading, or null when the document does not carry it.
    internal static IReadOnlyList<ConceptSection> BodiesOf(string document) =>
        [.. Titles.Select(title => new ConceptSection(title, BodyUnder(document, title)))];

    // The prose under a level-two heading whose text is headingText, up to the next heading of level
    // two or higher; a level-three subsection inside stays with the body. Null when the document does
    // not carry the heading, or carries it with no prose under it, which the page writes as "not
    // written yet" rather than trusting an empty section.
    internal static string? BodyUnder(string document, string headingText)
    {
        var lines = document.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');
        var heading = Array.FindIndex(lines, line => HeadingLevelOf(line) == SectionLevel && HeadingTextOf(line) == headingText);

        if (heading < 0)
        {
            return null;
        }

        var body = new List<string>();

        for (var index = heading + 1; index < lines.Length; index++)
        {
            var level = HeadingLevelOf(lines[index]);

            if (level is > 0 and <= SectionLevel)
            {
                break;
            }

            body.Add(lines[index]);
        }

        var trimmed = string.Join('\n', body).Trim('\n', ' ', '\t', '\r');

        if (trimmed.Length == 0)
        {
            return null;
        }

        return trimmed;
    }

    private static string? HeadingTextOf(string line)
    {
        var isHeading = HeadingLevelOf(line) > 0;

        if (!isHeading)
        {
            return null;
        }

        return line.Trim().TrimStart(HeadingChar).Trim();
    }

    private static int HeadingLevelOf(string line)
    {
        var trimmed = line.TrimStart();
        var level = 0;

        while (level < trimmed.Length && trimmed[level] == HeadingChar)
        {
            level++;
        }

        return level;
    }
}
