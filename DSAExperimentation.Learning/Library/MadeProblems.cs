using DSAExperimentation.LeetCode.Harness;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Library;

// Which strategies come down to which general computation, for every solved problem. It is read from the strategies' code, so
// two problems are neighbours when they are one computation with another part, whatever their titles and categories say.
internal sealed class MadeProblems
{
    private static readonly Lazy<MadeProblems> Everything = new(() => new(CuratedProblems.All));

    private readonly Dictionary<string, List<MadeStrategy>> _madeFrom = new(StringComparer.Ordinal);

    private MadeProblems(IReadOnlyList<Type> solutions)
    {
        Strategies = [.. solutions.SelectMany(solution => CatalogStrategy.Of(solution).Select(strategy => strategy.Name).Distinct(StringComparer.Ordinal), (solution, name) =>
            (Solution: solution, Name: name, Making: StrategyMaking.Of(solution, name)))];

        foreach (var (solution, name, making) in Strategies)
        {
            foreach (var step in making.Everything.DistinctBy(step => (step.GeneralType, step.Name)))
            {
                if (!_madeFrom.TryGetValue(KeyOf(step), out var made))
                {
                    _madeFrom[KeyOf(step)] = made = [];
                }

                made.Add(new(solution, name, step.Parts));
            }
        }

        Computations = [.. Strategies.SelectMany(strategy => strategy.Making.Everything).DistinctBy(KeyOf)
            .OrderBy(step => LibraryMap.FolderOf(LibraryMap.OutermostDefinition(step.GeneralType)), StringComparer.Ordinal)
            .ThenBy(step => step.Name, StringComparer.Ordinal)
            .Select(step => (step.GeneralType, step.Name))];
    }

    public static MadeProblems All => Everything.Value;

    public IReadOnlyList<(Type Solution, string Name, StrategyMaking Making)> Strategies { get; }

    public IReadOnlyList<(Type GeneralType, string Name)> Computations { get; }

    public IReadOnlyList<MadeStrategy> MadeFrom(Type generalType, string name) => _madeFrom[KeyOf(generalType, name)];

    // The strategies of other problems that give the same computation the same parts but one. Of the computations that the
    // strategy comes down to it is the first that has such neighbours, a method before a type that only stores something.
    public Neighbours? OnePartAway(Type solution, StrategyMaking making)
    {
        foreach (var step in making.Everything.OrderBy(step => step.Name.EndsWith('>')))
        {
            var others = _madeFrom[KeyOf(step)].Where(made => made.Solution != solution)
                .Select(made => (Made: made, Other: OnlyDifference(step.Parts, made.Parts)))
                .Where(pair => pair.Other is not null)
                .GroupBy(pair => ChosenText(pair.Other!), StringComparer.Ordinal)
                .OrderBy(group => group.Key, StringComparer.Ordinal)
                .Select(group => (group.Key, (IReadOnlyList<Type>)[.. group.Select(pair => pair.Made.Solution).Distinct().OrderBy(ConceptApplications.SlugOf, StringComparer.Ordinal)]))
                .ToList();

            if (others.Count > 0)
            {
                return new(step.Name, others);
            }
        }

        return null;
    }

    public static string ChosenText(ChosenPart part) =>
        IsTheProblemsOwn(part) ? $"a part of its own as `{part.Place}`" : $"`{TypeText.AsAPart(part.Part)}` as `{part.Place}`";

    // It is written for one problem, beside its solution.
    public static bool IsTheProblemsOwn(ChosenPart part) => part.Part.Module.Assembly == CatalogStrategy.SolutionsAssembly;

    // The other's part in the one place where the two differ, or null when they differ in none, in several, or in the places.
    private static ChosenPart? OnlyDifference(IReadOnlyList<ChosenPart> parts, IReadOnlyList<ChosenPart> others)
    {
        if (parts.Count != others.Count)
        {
            return null;
        }

        ChosenPart? different = null;

        foreach (var other in others)
        {
            if (parts.FirstOrDefault(part => part.Place == other.Place) is not { } part)
            {
                return null;
            }

            if (!part.IsTheSamePartAs(other))
            {
                if (different is not null)
                {
                    return null;
                }

                different = other;
            }
        }

        return different;
    }

    private static string KeyOf(MakingStep step) => KeyOf(step.GeneralType, step.Name);

    private static string KeyOf(Type generalType, string name) => $"{generalType.FullName} {name}";
}

// A strategy, and the parts that a general computation has in it.
internal sealed record MadeStrategy(Type Solution, string Name, IReadOnlyList<ChosenPart> Parts);

// The computation, and the problems that are the same computation with another part, by that part.
internal sealed record Neighbours(string Computation, IReadOnlyList<(string Part, IReadOnlyList<Type> Solutions)> By);
