using System.Text;

namespace DSAExperimentation.Learning.Library;

// One page for each folder at the top of the library: every type under it, what it is built from and what is built from
// it.
internal static class StructurePage
{
    private const int MostUsersNamed = 12;

    public static string Render(string top, LibraryMap map, TypeText text)
    {
        var page = new StringBuilder($"# {top}\n\n");
        LibraryPages.AppendNote(page);
        page.Append("Each type with the contracts it *answers*, the contracts whose parts it *takes* from whoever uses it, the\n")
            .Append("library's own types it is *built from*, and the types it is a *part of*. A type with none of these stands alone.\n\n");

        foreach (var folder in map.Types.Where(type => LibraryPages.TopOf(type.Folder) == top).GroupBy(type => type.Folder))
        {
            page.Append($"## {folder.Key}\n\n{TypeText.LinkTo(folder.Key)}\n\n");

            foreach (var type in folder)
            {
                page.Append($"- {text.NameOf(type.Type)}{Clauses(type, map, text)}\n");
            }

            page.Append('\n');
        }

        return page.ToString();
    }

    private static string Clauses(LibraryType type, LibraryMap map, TypeText text)
    {
        var users = map.UsersOf(type.Type).ToList();
        var more = users.Count > MostUsersNamed ? $" and {users.Count - MostUsersNamed} more" : string.Empty;
        string[] clauses =
        [
            Clause(type.Type.IsInterface ? "refines" : "answers", type.Answers, text),
            Clause("takes", type.Takes, text),
            Clause("built from", type.BuiltFrom, text),
            Clause("part of", users.Take(MostUsersNamed), text) + more,
        ];

        var said = clauses.Where(clause => clause.Length > 0).ToList();
        return said.Count == 0 ? string.Empty : ": " + string.Join("; ", said);
    }

    private static string Clause(string verb, IEnumerable<Type> types, TypeText text) =>
        text.ListOf(types) is { Length: > 0 } list ? $"{verb} {list}" : string.Empty;
}
