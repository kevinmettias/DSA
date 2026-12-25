using System.Text;

namespace DSAExperimentation.Learning.Library;

// Which structures can take each other's place. Two can when they answer the same contract about the same types; two
// monoids over different numbers answer one contract and cannot.
internal static class ReplacementPage
{
    private const string Kept = "Replacements.md";

    public static string FileName => Kept;

    public static string Render(LibraryMap map, TypeText text)
    {
        var page = new StringBuilder("# What can replace what\n\n");
        LibraryPages.AppendNote(page);
        page.Append("Each contract that several types answer about the same types, with the types that ask for such a part. A dot stands\n")
            .Append("for a type that the caller chooses. A contract that has one answer, or a different one for each type, is left out.\n\n");

        foreach (var contract in map.Types.Where(type => type.Type.IsInterface))
        {
            var groups = AnswersTo(contract.Type, map);

            if (groups.Count == 0)
            {
                continue;
            }

            page.Append($"## {text.NameOf(contract.Type)}\n\n{TypeText.LinkTo(contract.Folder)}\n\n");

            foreach (var (form, types) in groups)
            {
                page.Append($"- `{form}`: {text.ListOf(types)}\n");
            }

            var askers = map.Types.Where(type => type.Takes.Contains(contract.Type)).Select(type => type.Type).ToList();
            page.Append(askers.Count > 0 ? $"\nAsked for by {text.ListOf(askers)}.\n\n" : "\n");
        }

        return page.ToString();
    }

    // The groups of at least two types that answer one form of the contract.
    public static IReadOnlyList<(string Form, IReadOnlyList<Type> Types)> AnswersTo(Type contract, LibraryMap map) =>
        [.. map.Types.Where(type => !type.Type.IsInterface)
            .SelectMany(type => type.Type.GetInterfaces(), (type, answered) => (type.Type, Answered: answered))
            .Where(pair => (pair.Answered.IsGenericType ? pair.Answered.GetGenericTypeDefinition() : pair.Answered) == contract)
            .GroupBy(pair => TypeText.Written(pair.Answered), pair => pair.Type, StringComparer.Ordinal)
            .Where(form => form.Distinct().Count() > 1)
            .OrderBy(form => form.Key, StringComparer.Ordinal)
            .Select(form => (form.Key, (IReadOnlyList<Type>)[.. form.Distinct()]))];
}
