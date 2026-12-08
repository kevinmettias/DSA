namespace DSAExperimentation.Learning.Model;

// A concept's prose lives in an authored Markdown file beside its class (ARCHITECTURE 21.4), named
// for the type. Stating the conventions here keeps the project's check and the tests that prove it
// reading one rule rather than two.
//
// A specialization record's prose is a heading, `Specialization: <From.Title> to <To.Title>`, in the
// To concept's document, with the aspects of ARCHITECTURE 21.4 and 21.10 as its subsections. The heading
// is written and read through this one class, so a future page writer and this pairing check cannot
// come to read different formats.
internal static class ConceptDocuments
{
    private const string Extension = ".md";
    private const char HeadingMarker = '#';
    private const string SpecializationPrefix = "Specialization: ";

    internal static string PathOf(Type conceptType, string conceptsDirectory) =>
        Path.Combine(conceptsDirectory, conceptType.Name + Extension);

    internal static IReadOnlyList<Type> WithoutDocument(IEnumerable<Type> conceptTypes, string conceptsDirectory) =>
        conceptTypes.Where(conceptType => !HasDocument(conceptType, conceptsDirectory)).ToList();

    private static bool HasDocument(Type conceptType, string conceptsDirectory)
    {
        var path = PathOf(conceptType, conceptsDirectory);

        return File.Exists(path);
    }

    internal static string SpecializationHeading(Concept from, Concept to) =>
        $"{SpecializationPrefix}{from.Title} to {to.Title}";

    internal static IReadOnlyList<string> SpecializationHeadingsIn(string document)
    {
        var headings = new List<string>();

        foreach (var line in document.Split('\n'))
        {
            var trimmed = line.Trim();

            if (trimmed.Length == 0 || trimmed[0] != HeadingMarker)
            {
                continue;
            }

            var text = trimmed.TrimStart(HeadingMarker).Trim();

            if (text.StartsWith(SpecializationPrefix, StringComparison.Ordinal))
            {
                headings.Add(text);
            }
        }

        return headings;
    }

    // The pairing check, both directions: every discovered record whose To concept is in the set
    // carries its heading in that concept's document, and every specialization heading in a document
    // of the set is claimed by a record. A record whose To lies outside the set is another
    // project's business and is not reported, since its document is not among those read.
    internal static IReadOnlyList<string> SpecializationFindings(
        IEnumerable<Type> conceptTypes,
        string conceptsDirectory)
    {
        var concepts = conceptTypes.Distinct().OrderBy(type => FullNameOf(type), StringComparer.Ordinal).ToList();
        var findings = new List<string>();
        var claimed = new Dictionary<Type, HashSet<string>>();

        foreach (var record in concepts.SelectMany(ConceptSet.SpecializationRecordsOf))
        {
            var to = record.To.Type;

            if (!concepts.Contains(to))
            {
                continue;
            }

            var heading = SpecializationHeading(ConceptSet.InstanceOf(record.From.Type), ConceptSet.InstanceOf(to));

            if (!claimed.TryGetValue(to, out var headings))
            {
                headings = new HashSet<string>(StringComparer.Ordinal);
                claimed[to] = headings;
            }

            headings.Add(heading);

            var document = DocumentAt(to, conceptsDirectory);

            if (!SpecializationHeadingsIn(document).Contains(heading, StringComparer.Ordinal))
            {
                findings.Add(
                    $"{FullNameOf(to)} lacks the specialization heading '{heading}' for the record declared on {FullNameOf(record.From.Type)}.");
            }
        }

        foreach (var conceptType in concepts)
        {
            var document = DocumentAt(conceptType, conceptsDirectory);

            foreach (var heading in SpecializationHeadingsIn(document))
            {
                if (!claimed.TryGetValue(conceptType, out var headings) || !headings.Contains(heading))
                {
                    findings.Add(
                        $"{FullNameOf(conceptType)} carries the specialization heading '{heading}' that no record claims.");
                }
            }
        }

        return findings.OrderBy(finding => finding, StringComparer.Ordinal).ToList();
    }

    private static string FullNameOf(Type type) => type.FullName ?? type.Name;

    private static string DocumentAt(Type conceptType, string conceptsDirectory)
    {
        var path = PathOf(conceptType, conceptsDirectory);

        return File.Exists(path) ? File.ReadAllText(path) : string.Empty;
    }
}
