using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Tests;

// P1.3's curation over the two slices (ARCHITECTURE 21.4): every strategy of every slice problem has at
// least one role and reduces to a concept through one of that concept's own variations, nothing is
// curated outside the slices, and the folds refine from graph through DAG and tree to binary tree. None
// of the seven restricted strategies is a slice strategy, so a slice strategy carrying Restricted is
// still caught here (P1.8). A relationship's variation is checked against its concept's
// own variations here, so the model itself does not derive the concept end from the variation it checks.
public sealed partial class CuratedRelationshipsTests
{
    private const string RestrictedRoleName = "Restricted";

    [Fact]
    public void EveryReductionWithAVariation_TakesOneOfTheConceptsOwnVariations()
    {
        var findings = new List<string>();

        foreach (var relationship in CuratedRelationships.All)
        {
            if (relationship.Variation is not { } variation)
            {
                continue;
            }

            if (!ConceptSet.VariationsOf(relationship.To.Type).Contains(variation))
            {
                findings.Add(
                    $"{relationship.From.Identity} reduces to {relationship.To.Identity} through"
                    + $" {variation.Title}, which is not one of the concept's variations.");
            }
        }

        AssertNoFindings(findings);
    }

    [Fact]
    public void EverySliceStrategy_HasAReductionAndAtLeastOneRole()
    {
        var reductions = CuratedRelationships.All
            .Where(relationship => relationship.Kind == RelationshipKind.ReducesTo
                && relationship.From.Kind == RelationshipEndKind.Strategy)
            .Select(relationship => relationship.From.Identity)
            .ToHashSet(StringComparer.Ordinal);
        var findings = new List<string>();

        foreach (var problem in SliceProblems.All)
        {
            foreach (var strategy in StrategySet.NamesIn(problem))
            {
                if (!reductions.Contains($"{problem.FullName}.{strategy}"))
                {
                    findings.Add($"{problem.FullName}.{strategy} has no reduction to a concept.");
                }

                if (StrategySet.RolesOf(problem, strategy).Count == 0)
                {
                    findings.Add($"{problem.FullName}.{strategy} carries no strategy role.");
                }
            }
        }

        AssertNoFindings(findings);
    }

    [Fact]
    public void EveryCuratedStrategy_BelongsToASliceProblem()
    {
        var sliceProblems = SliceProblems.All.ToHashSet();

        AssertNoFindings(
            CuratedRelationships.All
                .Where(relationship => relationship.From.Kind == RelationshipEndKind.Strategy
                    && !sliceProblems.Contains(relationship.From.Type))
                .Select(relationship => $"{relationship.From.Identity} is curated outside the two slices.")
                .ToList());
    }

    [Fact]
    public void NoSliceStrategy_CarriesTheRestrictedRole()
    {
        var findings = new List<string>();

        foreach (var problem in SliceProblems.All)
        {
            foreach (var strategy in StrategySet.NamesIn(problem))
            {
                if (StrategySet.RolesOf(problem, strategy).Contains(RestrictedRoleName, StringComparer.Ordinal))
                {
                    findings.Add($"{problem.FullName}.{strategy} carries the restricted role; no slice strategy may be restricted.");
                }
            }
        }

        AssertNoFindings(findings);
    }

    [Fact]
    public void TheFoldConcepts_RefineFromGraphThroughDagAndTreeToBinaryTree()
    {
        var refinements = CuratedRelationships.All
            .Where(relationship => relationship.Kind == RelationshipKind.Refines)
            .Select(relationship => (From: relationship.From.Type, To: relationship.To.Type))
            .ToList();

        Assert.Contains((From: typeof(DagFold), To: typeof(GraphFold)), refinements);
        Assert.Contains((From: typeof(TreeFold), To: typeof(DagFold)), refinements);
        Assert.Contains((From: typeof(BinaryTreeFold), To: typeof(TreeFold)), refinements);
    }

    // The sources are the evidence a curated relationship states: a source that names a repository file
    // must still name one, so a moved or renamed file cannot leave a relationship resting on nothing.
    [Fact]
    public void EveryCuratedSource_ThatNamesARepositoryFile_Exists()
    {
        var findings = new List<string>();

        foreach (var relationship in CuratedRelationships.All)
        {
            if (!relationship.Source.Contains('/', StringComparison.Ordinal))
            {
                continue;
            }

            var path = Path.Combine(TestRepository.Root(), relationship.Source);

            if (!File.Exists(path))
            {
                findings.Add(
                    $"{relationship.From.Identity} to {relationship.To.Identity} cites {relationship.Source}, which does not exist.");
            }
        }

        AssertNoFindings(findings);
    }

    [Fact]
    public void EveryProposedRelationship_IsAQuestionEndedReductionToAConcept() =>
        AssertNoFindings(
            CuratedRelationships.All
                .Where(relationship => relationship.Evidence == EvidenceClass.Proposed)
                .Where(relationship => relationship.Kind != RelationshipKind.ReducesTo
                    || relationship.From.Kind != RelationshipEndKind.Question
                    || relationship.To.Kind != RelationshipEndKind.Concept)
                .Select(relationship => $"{relationship.From.Identity} is Proposed but is not a question-ended reduction to a concept.")
                .ToList());

    private static void AssertNoFindings(IReadOnlyCollection<string> findings)
    {
        var report = string.Join(Environment.NewLine, findings);

        Assert.True(findings.Count == 0, report);
    }
}
