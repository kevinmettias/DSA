using System.Text;
using DSAExperimentation.Learning.Library;

namespace DSAExperimentation.Learning.Pages;

// What a problem's page says of how one of its strategies is made: from the computation it calls down to the most general one,
// with the part that is chosen at each step, and which problems are one part away.
internal static class MakingText
{
    private const int MostNeighbours = 6;

    public static void Append(StringBuilder text, Type solution, string strategy)
    {
        var making = StrategyMaking.Of(solution, strategy);
        text.Append("- made: ").Append(ProblemsByComputationPage.Words(making.Way));

        if (making.WrittenFrom is { } general)
        {
            text.Append(" of `").Append(TypeText.Written(general)).Append('`');
        }

        text.Append('\n');

        foreach (var step in making.Steps)
        {
            AppendStep(text, step, depth: 1);
        }

        if (making.Uses.Count > 0)
        {
            text.Append("- ").Append(making.Steps.Count > 0 ? "also uses" : "uses").Append(": ")
                .AppendJoin(", ", making.Uses.Select(type => $"`{TypeText.Written(type)}`")).Append('\n');
        }

        if (MadeProblems.All.OnePartAway(solution, making) is { } neighbours)
        {
            AppendNeighbours(text, neighbours);
        }
    }

    private static void AppendStep(StringBuilder text, MakingStep step, int depth)
    {
        text.Append(' ', 2 * depth).Append(depth == 1 ? "- [`" : "- which is [`").Append(step.Name).Append("`](").Append(ProblemsByComputationPage.LinkFromProblems(step.Name)).Append(") with ")
            .AppendJoin(", ", step.Parts.Select(part => MadeProblems.IsTheProblemsOwn(part) ? $"its own `{TypeText.AsAPart(part.Part)}` as `{part.Place}`" : MadeProblems.ChosenText(part)))
            .Append('\n');

        foreach (var below in step.Below)
        {
            AppendStep(text, below, depth + 1);
        }
    }

    private static void AppendNeighbours(StringBuilder text, Neighbours neighbours)
    {
        var left = MostNeighbours;
        text.Append("- one part away, in `").Append(neighbours.Computation).Append("`:\n");

        foreach (var (part, solutions) in neighbours.By.OrderBy(by => by.Solutions.Count).ThenBy(by => by.Part, StringComparer.Ordinal).TakeWhile(_ => left > 0))
        {
            var shown = solutions.Take(left).ToList();
            left -= shown.Count;
            text.Append("  - ").Append(part).Append(" makes ").AppendJoin(", ", shown.Select(ProblemsByComputationPage.LinkTo))
                .Append(shown.Count < solutions.Count ? $" and {solutions.Count - shown.Count} more\n" : "\n");
        }
    }
}
