using System.Text;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Pages;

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

    public static string Render(LibraryMap map, TypeText text)
    {
        var page = new StringBuilder("# What is built from what it is a case of\n\n");
        LibraryPages.AppendNote(page);
        page.Append($"How many versions of a family are tested against one another is in the [coverage pages]({CoveragePage}). That says that\n")
            .Append("they agree, and not that they share anything: five versions may be five copies of one loop. This page is read from the\n")
            .Append("compiled code and says what each is built from. It shows that a part is named, not that the part decides the answer.\n")
            .Append("Only a test that puts another part in its place shows that.\n\n");
        AppendSpecializations(page, map, text);
        AppendFamilies(page, map, text);

        return page.ToString();
    }

    private static void AppendSpecializations(StringBuilder page, LibraryMap map, TypeText text)
    {
        var found = SpecializationIndex.Records().Select(record => (Record: record, Link: LinkOf(map, record))).ToList();

        page.Append("## The special case and the general one\n\n")
            .Append($"Each [specialization record]({RecordsPage}), with the shortest way from one side's code to the other's.\n\n");

        foreach (var kind in Enum.GetValues<LinkKind>())
        {
            page.Append($"- {Heading(kind)}: {found.Count(entry => entry.Link.Kind == kind)}\n");
        }

        foreach (var kind in Enum.GetValues<LinkKind>().Where(kind => found.Exists(entry => entry.Link.Kind == kind)))
        {
            page.Append($"\n### {Heading(kind)}\n\n");

            foreach (var (record, link) in found.Where(entry => entry.Link.Kind == kind))
            {
                page.Append($"- {TitleOf(record.From)} to {TitleOf(record.To)} ({SpecializationKindText.Of(record.Kind)})")
                    .Append(link.Types.Count == 0 ? "\n" : $": {Shown(link, text)}\n");
            }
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
        var (general, special) = (Types(record.FromImplementations), Types(record.ToImplementations));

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

    // A strategy is a method of a judged solution. No record names one so far, and the library's map does not hold them.
    private static List<Type> Types(IReadOnlyList<RelationshipEnd> ends) =>
        [.. ends.Where(end => end.Kind == RelationshipEndKind.LibraryType).Select(end => end.Type)];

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
