using System.Text;

namespace DSAExperimentation.Learning.Library;

// Every special case that the library makes out of a general computation, found in the compiled code. A specialization
// record is written for the few that are worth an explanation. This page is where to look for the others, and for a general
// computation that nobody gives a part of their own.
internal static class GivenPartsPage
{
    public const string FileName = "GivenParts.md";

    public static string Render(LibraryMap map, TypeText text)
    {
        var generals = Made(map);
        var page = new StringBuilder("# What is made by giving a general computation its parts\n\n");
        LibraryPages.AppendNote(page);
        page.Append("A general computation leaves a part open and says which contract the part has to answer: an order, a guard, a store, a\n")
            .Append("ring. A special case is the same computation with that part chosen. Each entry is a general computation, and below it\n")
            .Append("each type that chooses a part for it, with the part and the place it takes. A dot stands for a type that the caller\n")
            .Append("chooses. A part that is passed as a function, or handed over while the program runs, does not show here.\n\n")
            .Append($"{generals.Count} general computations, {generals.SelectMany(general => general.Users).Select(user => user.Type).Distinct().Count()} types that choose parts for them.\n");

        foreach (var top in generals.GroupBy(general => LibraryPages.TopOf(LibraryMap.FolderOf(general.Type))))
        {
            page.Append($"\n## {top.Key}\n\n");

            foreach (var general in top)
            {
                page.Append($"- `{general.Name}` in {TypeText.LinkTo(LibraryMap.FolderOf(general.Type))}\n");

                foreach (var made in general.Users.Select(user => $"  - {text.NameOf(user.Type)}: {Shown(user.Parts)}\n").Distinct())
                {
                    page.Append(made);
                }
            }
        }

        return page.ToString();
    }

    public static string Shown(IReadOnlyList<ChosenPart> parts) =>
        string.Join(", ", parts.Select(part => $"`{TypeText.Written(part.Part)}` as `{part.Place}`"));

    // Each general computation with its users, in the order of the library's folders.
    internal static IReadOnlyList<GeneralComputation> Made(LibraryMap map) =>
        [.. map.Types.SelectMany(type => type.Given, (type, given) => (User: type.Type, Given: given))
            .GroupBy(pair => pair.Given.General)
            .Select(users => new GeneralComputation(users.First().Given.GeneralType, users.First().Given.Name, [.. users.Select(user => (user.User, user.Given.Parts))]))
            .OrderBy(general => LibraryMap.FolderOf(general.Type), StringComparer.Ordinal)
            .ThenBy(general => general.Name, StringComparer.Ordinal)];

    internal sealed record GeneralComputation(Type Type, string Name, IReadOnlyList<(Type Type, IReadOnlyList<ChosenPart> Parts)> Users);
}
