using System.Text;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Pages;
using DSAExperimentation.Learning.Specializations;

namespace DSAExperimentation.Learning.Library;

// Whether the library is composed where it says it is. How many versions of a family can be swapped for one another says
// nothing about it: five heaps that pass the same tests may hold five copies of one loop. So the two questions are kept
// apart. The coverage pages count what can be swapped and is tested, and this page asks what is built from what.
internal static class DerivationPage
{
    public const string FileName = "Derivations.md";

    private const string CoveragePage = "../Coverage/README.md";
    private const string RecordsPage = "../" + SpecializationIndex.LinkFromGeneratedRoot;
    private const int MostPartsNamed = 6;
    private const int MostTestsNamed = 2;

    public static string Render(LibraryMap map, TypeText text, IReadOnlyList<RecordEvidence> records)
    {
        var page = new StringBuilder("# What is built from what it is a case of\n\n");
        LibraryPages.AppendNote(page);
        page.Append($"How many versions of a family are tested against one another is in the [coverage pages]({CoveragePage}). That says that\n")
            .Append("they agree, and not that they share anything: five versions may be five copies of one loop. This page is read from the\n")
            .Append("compiled code and says what each is built from. It shows that a part is named, not that the part decides the answer.\n")
            .Append($"Only a test that puts another part in its place shows that. [What is made by giving a general computation its parts]({GivenPartsPage.FileName})\n")
            .Append("has every special case that the library makes, and not only those that a record explains.\n\n");
        AppendEvidence(page, records);
        AppendSpecializations(page, text, records);
        AppendWrittenOut(page, text);
        AppendFamilies(page, map, text);

        return page.ToString();
    }

    // Each kind of evidence is counted for itself, because none of them stands for another.
    private static void AppendEvidence(StringBuilder page, IReadOnlyList<RecordEvidence> records)
    {
        (string Says, Func<RecordEvidence, bool> Holds)[] kinds =
        [
            ("Somebody wrote down how the two ideas are related", _ => true),
            ("The two sides use one part", record => record.Link.Kind != LinkKind.Apart),
            ("One side is built from the other", record => record.IsBuiltFromTheOther),
            ("On the way it chooses a part that the other leaves open", record => record.ChoosesAPart),
            ("One test runs two of the versions", record => record.IsRunBesideAnother),
            ("Times were taken and kept", record => record.HasTimes),
        ];

        page.Append("## What is known of the special cases\n\n")
            .Append($"What the code, the tests and the kept times say about the {records.Count} [specialization records]({RecordsPage}). Each line is\n")
            .Append("evidence of its own: that two versions use one part does not make one a case of the other, and that they agree does not\n")
            .Append("either.\n\n| What is known | Records |\n| --- | ---: |\n");

        foreach (var (says, holds) in kinds)
        {
            page.Append($"| {says} | {records.Count(holds)} |\n");
        }

        page.Append('\n');
    }

    private static void AppendSpecializations(StringBuilder page, TypeText text, IReadOnlyList<RecordEvidence> records)
    {
        page.Append("## The special case and the general one\n\n")
            .Append("Each record, with the shortest way from one side's code to the other's, the parts that are chosen on that way, a test that\n")
            .Append("runs two of its versions, and the benchmark that compares them.\n\n");

        foreach (var kind in Enum.GetValues<LinkKind>())
        {
            page.Append($"- {Heading(kind)}: {records.Count(entry => entry.Link.Kind == kind)}\n");
        }

        foreach (var kind in Enum.GetValues<LinkKind>().Where(kind => records.Any(entry => entry.Link.Kind == kind)))
        {
            page.Append($"\n### {Heading(kind)}\n\n");

            foreach (var entry in records.Where(entry => entry.Link.Kind == kind))
            {
                AppendRecord(page, text, entry);
            }
        }

        page.Append('\n');
    }

    private static void AppendRecord(StringBuilder page, TypeText text, RecordEvidence entry)
    {
        var (record, link) = (entry.Record, entry.Link);

        page.Append($"- {TitleOf(record.From)} to {TitleOf(record.To)} ({SpecializationKindText.Of(record.Kind)})")
            .Append(link.Types.Count == 0 ? "\n" : $": {Shown(link, text)}\n");

        foreach (var chosen in entry.Chosen.Select(given => $"  - Chosen in `{given.Name}`: {GivenPartsPage.Shown(given.Parts)}\n").Distinct())
        {
            page.Append(chosen);
        }

        var more = entry.Tests.Count > MostTestsNamed ? $" and {entry.Tests.Count - MostTestsNamed} more" : string.Empty;
        page.Append(entry.Tests.Count == 0 ? "  - No test runs two of the versions.\n" : $"  - Run together by {string.Join(", ", entry.Tests.Take(MostTestsNamed).Select(test => $"`{test}`"))}{more}\n")
            .Append($"  - {(entry.HasTimes ? "Timed by" : "No times kept yet from")} [{entry.Times.ShortName}]({EvidencePage.LinkFromConcepts(entry.Times)})\n");
    }

    private static void AppendWrittenOut(StringBuilder page, TypeText text)
    {
        page.Append("## What a program wrote\n\n")
            .Append("These call nothing of the general computation and are worked out from it all the same: a program ran the general one on\n")
            .Append("formulas and wrote down what it did.\n\n");

        foreach (var (written, general) in WrittenOut.Types)
        {
            page.Append($"- {text.NameOf(written)} from {text.NameOf(general)}\n");
        }

        page.Append('\n');
    }

    private static void AppendFamilies(StringBuilder page, LibraryMap map, TypeText text)
    {
        var families = Families(map);
        var together = families.Sum(family => family.Together.Count);
        var apart = families.Sum(family => family.Apart.Count);

        page.Append("## The answers to one contract\n\n")
            .Append("The types that can take each other's place, where at least two of them do work of their own: a loop or a recursion\n")
            .Append("in their own code. One of these is *together* with the others when it is built from another of them, or from a part that\n")
            .Append("another is built from too, and *apart* when it shares nothing. Apart is right where the ways are different ones. It is\n")
            .Append("also what a copied loop looks like, so this is where to look for one.\n\n")
            .Append($"{families.Count} families: {together} types together, {apart} apart.\n\n");

        foreach (var family in families)
        {
            page.Append($"- {text.NameOf(family.Contract)} (`{family.Form}`): {family.Together.Count} together, {family.Apart.Count} apart");
            page.Append(family.Shared.Count > 0 ? $"; shared {Some(family.Shared, text)}" : string.Empty)
                .Append(family.Apart.Count > 0 ? $"; apart {text.ListOf(family.Apart)}" : string.Empty)
                .Append('\n');
        }
    }

    // The families with the most types apart come first.
    internal static IReadOnlyList<Family> Families(LibraryMap map) =>
        [.. map.Types.Where(type => type.Type.IsInterface)
            .SelectMany(contract => ReplacementPage.AnswersTo(contract.Type, map), (contract, group) => FamilyOf(map, contract.Type, group.Form, group.Types))
            .Where(family => family.Together.Count + family.Apart.Count > 1)
            .GroupBy(family => string.Join('|', family.Together.Concat(family.Apart).Select(type => type.FullName).Order(StringComparer.Ordinal)))
            .Select(sameTypes => sameTypes.OrderByDescending(family => family.Contract.GetInterfaces().Length).ThenBy(family => family.Form, StringComparer.Ordinal).First())
            .OrderByDescending(family => family.Apart.Count)
            .ThenBy(family => family.Contract.FullName, StringComparer.Ordinal)
            .ThenBy(family => family.Form, StringComparer.Ordinal)];

    private static Family FamilyOf(LibraryMap map, Type contract, string form, IReadOnlyList<Type> answers)
    {
        var working = answers.Where(type => map.Of(type).Repeats).ToList();
        var shared = Derivation.SharedParts(map, answers);
        var isTogether = working.ToLookup(type =>
            map.Of(type).BuiltFrom.Any(part => shared.Contains(part) || answers.Contains(part))
            || answers.Any(other => map.Of(other).BuiltFrom.Contains(type)));

        return new(contract, form, [.. isTogether[true]], [.. isTogether[false]], shared);
    }

    internal static Link LinkOf(LibraryMap map, SpecializationRecord record)
    {
        var (general, special) = (RecordEvidence.LibraryTypes(record.FromImplementations), RecordEvidence.LibraryTypes(record.ToImplementations));

        if (Shortest(map, special, general) is { } down)
        {
            return new(LinkKind.SpecialUsesGeneral, down);
        }

        if (Shortest(map, general, special) is { } up)
        {
            return new(LinkKind.GeneralUsesSpecial, up);
        }

        // A part counts when both sides use it. Two of one side sharing it says nothing about the other.
        var shared = Derivation.SharedParts(map, [.. general, .. special])
            .Where(part => new[] { general, special }.All(side => side.Any(type => map.Of(type).BuiltFrom.Contains(part))))
            .ToList();

        return shared.Count > 0 ? new(LinkKind.BothUseOnePart, shared) : new(LinkKind.Apart, []);
    }

    private static IReadOnlyList<Type>? Shortest(LibraryMap map, IReadOnlyList<Type> from, IReadOnlyList<Type> to) =>
        from.SelectMany(_ => to, (first, last) => Derivation.Way(map, first, last))
            .Where(way => way is not null)
            .OrderBy(way => way!.Count)
            .ThenBy(way => string.Join('|', way!.Select(type => type.FullName)), StringComparer.Ordinal)
            .FirstOrDefault();

    private static string Shown(Link link, TypeText text) =>
        link.Kind == LinkKind.BothUseOnePart ? Some(link.Types, text) : string.Join(" → ", link.Types.Select(text.NameOf));

    private static string Some(IReadOnlyList<Type> types, TypeText text) =>
        text.ListOf(types.Take(MostPartsNamed)) + (types.Count > MostPartsNamed ? $" and {types.Count - MostPartsNamed} more" : string.Empty);

    private static string TitleOf(RelationshipEnd concept) =>
        $"[{ConceptSet.InstanceOf(concept.Type).Title}](../Concepts/{concept.Type.Name}.md)";

    private static string Heading(LinkKind kind) => kind switch
    {
        LinkKind.SpecialUsesGeneral => "The special one is built from the general one",
        LinkKind.GeneralUsesSpecial => "The general one is built from the special one",
        LinkKind.BothUseOnePart => "Both are built from one part",
        _ => "Written apart",
    };

    internal enum LinkKind
    {
        SpecialUsesGeneral,
        GeneralUsesSpecial,
        BothUseOnePart,
        Apart,
    }

    // The way from one side to the other, or the parts that both sides use.
    internal sealed record Link(LinkKind Kind, IReadOnlyList<Type> Types);

    internal sealed record Family(
        Type Contract, string Form, IReadOnlyList<Type> Together, IReadOnlyList<Type> Apart, IReadOnlyList<Type> Shared);
}
