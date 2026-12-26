using System.Text;
using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.Learning.Documentation;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Library;

// The problems, sorted by the general computation that a strategy of theirs comes down to. A strategy stands under each
// computation on its way: a shortest path is under the shortest path, and under the search that any order of visits runs.
internal static class ProblemsByComputationPage
{
    public const string FileName = "ProblemsByComputation.md";

    // From the problem pages, to the section of one computation.
    public static string LinkFromProblems(string computation) => $"../Library/{FileName}#{ReferenceDocuments.AnchorOf($"`{computation}`")}";

    public static string Render()
    {
        var made = MadeProblems.All;
        var generals = made.Computations.Select(general => (General: general, Strategies: made.MadeFrom(general.GeneralType, general.Name)))
            .Select(entry => (entry.General, entry.Strategies, Problems: entry.Strategies.Select(strategy => strategy.Solution).Distinct().Count()))
            .OrderByDescending(entry => entry.Problems).ToList();
        var page = new StringBuilder("# Problems by the computation they are made from\n\n");
        LibraryPages.AppendNote(page);
        page.Append("Under each general computation are the problems that it solves once it has its parts, sorted by the parts. Two problems\n")
            .Append("under one computation differ in what stands before them here, and in the data. A problem stands under every computation\n")
            .Append("that its strategy comes down to, so the last ones on the way have the most. A part that a solution brings itself is not\n")
            .Append("named. A part that is passed as a function does not show here. The computations with the most problems come first.\n\n");
        AppendWays(page, made);

        foreach (var ((type, name), strategies, problems) in generals)
        {
            var folder = LibraryMap.FolderOf(LibraryMap.OutermostDefinition(type));
            var always = AlwaysChosen(strategies);
            page.Append($"\n## `{name}`\n\nIn {TypeText.LinkTo(folder)}, {(problems == 1 ? "1 problem" : $"{problems} problems")}.")
                .Append(always.Count > 0 ? $" Always with {string.Join(", ", always)}.\n\n" : "\n\n");

            foreach (var group in strategies.GroupBy(strategy => string.Join(", ", strategy.Parts.Select(MadeProblems.ChosenText).Except(always))).OrderBy(group => group.Key, StringComparer.Ordinal))
            {
                page.Append(group.Key.Length > 0 ? $"- {group.Key}: " : "- ").AppendJoin(", ", group.Select(strategy => LinkTo(strategy.Solution)).Distinct().Order(StringComparer.Ordinal)).Append('\n');
            }
        }

        return page.ToString();
    }

    public static string LinkTo(Type solution) =>
        $"[{LeetCodeCatalog.Question(ConceptApplications.SlugOf(solution)).Title}](../Problems/{ConceptApplications.SlugOf(solution)}.md)";

    // How the strategies are made, and for how many problems that is the closest anybody came to the library.
    private static void AppendWays(StringBuilder page, MadeProblems made)
    {
        var problems = made.Strategies.GroupBy(strategy => strategy.Solution).Select(strategies => strategies.Select(strategy => strategy.Making.Way).ToHashSet()).ToList();
        page.Append("| How a strategy is made | Strategies | Problems |\n| --- | ---: | ---: |\n");

        foreach (var way in Enum.GetValues<StrategyWay>())
        {
            page.Append($"| {Words(way)} | {made.Strategies.Count(strategy => strategy.Making.Way == way)} | {problems.Count(ways => ways.Contains(way))} |\n");
        }

        page.Append($"\n{problems.Count(ways => ways.SetEquals([StrategyWay.ByHand]))} of the {problems.Count} problems have only strategies written by hand.\n");
    }

    public static string Words(StrategyWay way) => way switch
    {
        StrategyWay.GivesParts => "from a general computation",
        StrategyWay.UsesTheLibrary => "with the library",
        StrategyWay.WrittenOut => "from what a program wrote out",
        StrategyWay.ByHand => "by hand",
        _ => throw new ArgumentOutOfRangeException(nameof(way), way, "Unknown way of making a strategy."),
    };

    private static IReadOnlyList<string> AlwaysChosen(IReadOnlyList<MadeStrategy> strategies) =>
        strategies.Count < 2
            ? []
            : [.. strategies.Skip(1).Aggregate(
                strategies[0].Parts.Where(part => !MadeProblems.IsTheProblemsOwn(part)).Select(MadeProblems.ChosenText),
                (common, strategy) => common.Intersect(strategy.Parts.Select(MadeProblems.ChosenText)).ToList())];
}
