using System.Text;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Pages;
using DSAExperimentation.Relations.Graphs.Reducing;
using DSAExperimentation.Tests.Operations;

namespace DSAExperimentation.Learning.Library;

// The `library` command's output: the views of the library that its folders cannot show. A type has one place, by the
// structure it is built from; what it is a part of, what can take its place and which field knows it are other questions,
// and each gets a page. No page decides who may use what.
internal static class LibraryPages
{
    public const string RefreshCommand = "dotnet run --project DSAExperimentation.Learning -- library";

    public const string LinkFromGeneratedRoot = Folder + "/" + ReadmeFile;

    private const string Folder = "Library";
    private const string ReadmeFile = "README.md";

    public static IReadOnlyList<GeneratedPage> Render(string root)
    {
        var map = LibraryMap.Read(typeof(Reduce).Assembly);
        var text = new TypeText(map);
        var records = EvidenceOf(map, TestsOfTheLibrary(), root);
        var tops = map.Types.Select(type => TopOf(type.Folder)).Distinct().ToList();

        return
        [
            Page(ReadmeFile, Readme(map, tops)),
            Page(ReplacementPage.FileName, ReplacementPage.Render(map, text)),
            Page(DerivationPage.FileName, DerivationPage.Render(map, text, records)),
            Page(GivenPartsPage.FileName, GivenPartsPage.Render(map, text)),
            Page(ProblemsByComputationPage.FileName, ProblemsByComputationPage.Render()),
            Page(FieldPage.FileName, FieldPage.Render(root)),
            .. tops.Select(top => Page($"{top}.md", StructurePage.Render(top, map, text))),
        ];
    }

    // The library's tests, with the declared configurations that many of them take their subjects from.
    public static TestReach TestsOfTheLibrary() => TestReach.Read(typeof(LawStrengthTests).Assembly, typeof(FamilyAttribute).Assembly);

    public static IReadOnlyList<RecordEvidence> EvidenceOf(LibraryMap map, TestReach tests, string root) =>
        RecordEvidence.Read(map, tests, SpecializationIndex.Records(), BaselineMeasurements.Read(GeneratedIndex.BaselinePathIn(root)));

    public static string TopOf(string folder) => folder.Split('/')[0];

    public static void AppendNote(StringBuilder page) => GeneratedNote.Append(page, RefreshCommand);

    private static GeneratedPage Page(string file, string content) =>
        new(Path.Combine(LearningConstants.LearningFolder, LearningConstants.GeneratedFolder, Folder, file), content);

    private static string Readme(LibraryMap map, IReadOnlyList<string> tops)
    {
        var page = new StringBuilder("# The library, seen from other sides\n\n");
        AppendNote(page);
        page.Append("A type lives in one folder, by the structure it is built from. These pages answer the other questions.\n\n")
            .Append("- What is it built from, and what is built from it? One page for each folder at the top, in the table.\n")
            .Append($"- What can take its place? [What can replace what]({ReplacementPage.FileName}).\n")
            .Append($"- Is a special case built from the general one? [What is built from what it is a case of]({DerivationPage.FileName}).\n")
            .Append($"- Which special cases does a general computation have? [What is made by giving it its parts]({GivenPartsPage.FileName}).\n")
            .Append($"- Where did a field's ideas go? [Where each field's ideas are]({FieldPage.FileName}).\n")
            .Append($"- Which problems does a general computation solve? [Problems by the computation they are made from]({ProblemsByComputationPage.FileName}).\n")
            .Append("- Which problem uses it? [The problem index](../Problems/README.md).\n")
            .Append("- Which idea is it? [The concept index](../README.md).\n\n")
            .Append("| Folder | Types | Contracts | Answer a contract | Take a part | Built from others | Stand alone |\n")
            .Append("| --- | ---: | ---: | ---: | ---: | ---: | ---: |\n");

        foreach (var top in tops)
        {
            AppendRow(page, $"[{top}]({top}.md)", map, type => TopOf(type.Folder) == top);
        }

        AppendRow(page, "All", map, _ => true);
        page.Append("\nA type stands alone when it answers no contract, takes no part and neither uses another type of the library nor is used\n")
            .Append("by one.\n");
        return page.ToString();
    }

    private static void AppendRow(StringBuilder page, string name, LibraryMap map, Func<LibraryType, bool> isIn)
    {
        var all = map.Types.Where(isIn).ToList();
        var types = all.Where(type => !type.Type.IsInterface).ToList();
        int[] counts =
        [
            types.Count,
            all.Count - types.Count,
            types.Count(type => type.Answers.Count > 0),
            types.Count(type => type.Takes.Count > 0),
            types.Count(type => type.BuiltFrom.Count > 0),
            types.Count(type => type.Answers.Count + type.Takes.Count + type.BuiltFrom.Count == 0 && !map.UsersOf(type.Type).Any()),
        ];

        page.Append($"| {name} | {string.Join(" | ", counts)} |\n");
    }
}
