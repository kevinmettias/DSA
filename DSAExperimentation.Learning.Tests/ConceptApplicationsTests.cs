using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Tests;

// The problems that apply a concept, grouped by variation (ARCHITECTURE 21.4, P1.5-W1): read from the
// curated reductions, so the monotone boundary search's four variations each hold the problems that
// take it that way, and every strategy travels with its roles, its verdict counts and its further
// required concepts.
public sealed partial class ConceptApplicationsTests
{
    private static readonly Lazy<IReadOnlyList<VariationApplications>> Monotone =
        new(() => ConceptApplications.Of(typeof(MonotoneBoundarySearch)));

    [Fact]
    public void Of_GroupsTheApplicationsByTheVariationEachTakes() =>
        Assert.Equal(
            ["Composed feasibility", "Computed feasibility", "Explicit sorted sequence", "Implicit numeric range", "Monotone matrix staircase", "Unimodal slope"],
            Monotone.Value.Select(group => group.Variation.Title));

    [Fact]
    public void Of_ListsEveryApplyingStrategyWithRolesAndOneCountPerVerdictClass()
    {
        var strategies = Monotone.Value.SelectMany(group => group.Problems).SelectMany(problem => problem.Strategies).ToList();

        Assert.NotEmpty(strategies);
        Assert.All(strategies, strategy => Assert.NotEmpty(strategy.Roles));
        // One per verdict class: judged, differential, execution only, not applicable, skipped and failed.
        Assert.All(strategies, strategy => Assert.Equal(6, strategy.VerdictCounts.Count));
    }

    [Fact]
    public void Of_NamesEachProblemsTitleSlugAndConstraints()
    {
        var problems = Monotone.Value.SelectMany(group => group.Problems).ToList();

        Assert.Contains(problems, problem => problem.TitleSlug == "search-insert-position");
        Assert.All(problems, problem => Assert.NotEmpty(problem.Title));
        Assert.All(problems, problem => Assert.NotEmpty(problem.Constraints));
    }

    [Fact]
    public void Of_AConceptNoReductionNames_IsEmpty() => Assert.Empty(ConceptApplications.Of(typeof(GraphFold)));
}
