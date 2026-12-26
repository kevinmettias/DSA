using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Library;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Pages;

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
    public void EveryCuratedRelationship_RendersOnTheGeneratedPagesItJoins()
    {
        var conceptPages = ConceptPages.Render()
            .ToDictionary(page => page.RelativePath, page => page.Content, StringComparer.Ordinal);
        var problemPages = ProblemPages.Render()
            .ToDictionary(page => page.RelativePath, page => page.Content, StringComparer.Ordinal);
        var findings = new List<string>();

        foreach (var relationship in CuratedRelationships.All)
        {
            var statement = $"{relationship.From.Identity} to {relationship.To.Identity} ({relationship.Kind})";

            if (relationship.From.Kind == RelationshipEndKind.Concept
                && relationship.To.Kind == RelationshipEndKind.Concept)
            {
                var fromPage = conceptPages[ConceptPages.RelativePathOf(relationship.From.Type)];
                var toPage = conceptPages[ConceptPages.RelativePathOf(relationship.To.Type)];

                if (!fromPage.Contains(relationship.Source, StringComparison.Ordinal)
                    || !toPage.Contains(relationship.Source, StringComparison.Ordinal))
                {
                    findings.Add($"{statement} does not render its source on both concept pages.");
                }
            }
            else if (relationship.Kind == RelationshipKind.States)
            {
                var page = conceptPages[ConceptPages.RelativePathOf(relationship.To.Type)];
                var expected = $"- `{relationship.From.Identity}` — stated in `{relationship.Source}`";

                if (!page.Contains(expected, StringComparison.Ordinal))
                {
                    findings.Add($"{statement} does not render its contract statement on its concept page.");
                }
            }
            else if (relationship.Kind == RelationshipKind.Implements)
            {
                var page = conceptPages[ConceptPages.RelativePathOf(relationship.To.Type)];

                if (!page.Contains(relationship.From.Identity, StringComparison.Ordinal)
                    || !page.Contains(relationship.Source, StringComparison.Ordinal))
                {
                    findings.Add($"{statement} does not render its implementation on its concept page.");
                }
            }
            else if (relationship.Kind == RelationshipKind.ReducesTo
                && relationship.From.Kind == RelationshipEndKind.Strategy)
            {
                var conceptPage = conceptPages[ConceptPages.RelativePathOf(relationship.To.Type)];
                var problemPage = problemPages[ProblemPages.RelativePathOf(relationship.From.Type)];
                var slug = ConceptApplications.SlugOf(relationship.From.Type);
                var conceptTitle = ConceptSet.InstanceOf(relationship.To.Type).Title;

                if (relationship.Variation is not { } variation
                    || !problemPage.Contains(
                        $"- applies [{conceptTitle}](../Concepts/{relationship.To.Type.Name}.md) / {variation.Title}",
                        StringComparison.Ordinal)
                    || !conceptPage.Contains($"../Problems/{slug}.md", StringComparison.Ordinal))
                {
                    findings.Add($"{statement} is not rendered on its problem and concept pages.");
                }
            }
            else if (relationship.Kind == RelationshipKind.ReducesTo
                && relationship.From.Kind == RelationshipEndKind.Question)
            {
                var page = conceptPages[ConceptPages.RelativePathOf(relationship.To.Type)];
                var conceptTitle = ConceptSet.InstanceOf(relationship.To.Type).Title;

                if (!page.Contains($"would apply {conceptTitle}", StringComparison.Ordinal))
                {
                    findings.Add($"{statement} is not rendered as a proposed application on its concept page.");
                }
            }
        }

        AssertNoFindings(findings);
    }

    [Fact]
    public void EveryRelationshipWithAVariation_TakesOneOfItsConceptsOwnVariations()
    {
        var findings = new List<string>();

        foreach (var relationship in CuratedRelationships.All)
        {
            if (relationship.Variation is not { } variation)
            {
                continue;
            }

            var qualified = relationship.Kind == RelationshipKind.Composes
                ? relationship.From.Type
                : relationship.To.Type;

            if (!ConceptSet.VariationsOf(qualified).Contains(variation))
            {
                findings.Add(
                    $"{relationship.From.Identity} to {relationship.To.Identity} names"
                    + $" {variation.Title}, which is not one of the qualified concept's variations.");
            }
        }

        AssertNoFindings(findings);
    }

    [Fact]
    public void TheRangeAggregationComposition_IsScopedToTheSegmentTreeVariation() =>
        Assert.Contains(
            CuratedRelationships.All,
            relationship => relationship.Kind == RelationshipKind.Composes
                && relationship.From.Type == typeof(RangeAggregation)
                && relationship.To.Type == typeof(TreeFold)
                && relationship.Variation == RangeAggregation.HierarchicalHalving);

    [Fact]
    public void TheRangeConfigurations_StateFenwickAndSegmentTreesAsAlternativeImplementations() =>
        Assert.Contains(
            CuratedRelationships.All,
            relationship => relationship.Kind == RelationshipKind.AlternativeTo
                && relationship.From.Kind == RelationshipEndKind.LibraryType
                && relationship.To.Kind == RelationshipEndKind.LibraryType
                && relationship.From.Type == typeof(DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick.FenwickTree<,>)
                && relationship.To.Type == typeof(DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment.SegmentTree<,>));

    // The code of a strategy that uses the library says how it is made. One written by hand says nothing, so it has to say
    // what it is for.
    [Fact]
    public void EverySliceStrategy_HasAReductionAndARoleWhenItIsWrittenByHand()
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

                if (StrategyMaking.Of(problem, strategy).Way == StrategyWay.ByHand && StrategySet.RolesOf(problem, strategy).Count == 0)
                {
                    findings.Add($"{problem.FullName}.{strategy} is written by hand and carries no strategy role.");
                }
            }
        }

        AssertNoFindings(findings);
    }

    [Fact]
    public void EveryCuratedStrategy_BelongsToACuratedProblem()
    {
        var curatedProblems = CuratedProblems.All.ToHashSet();

        AssertNoFindings(
            CuratedRelationships.All
                .Where(relationship => relationship.From.Kind == RelationshipEndKind.Strategy
                    && !curatedProblems.Contains(relationship.From.Type))
                .Select(relationship => $"{relationship.From.Identity} is curated outside the curated problems.")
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

    // Competing claims about one concept pair are conflated meanings: the lower bound cannot be both
    // a refinement of the general boundary search and equivalent to it, nor a representation both a
    // refinement and an alternative.
    [Fact]
    public void NoConceptPair_IsStatedWithTwoCompetingKinds()
    {
        var competing = new HashSet<RelationshipKind>
        {
            RelationshipKind.Refines,
            RelationshipKind.Represents,
            RelationshipKind.ReducesTo,
            RelationshipKind.AlternativeTo,
            RelationshipKind.EquivalentTo,
        };
        var findings = CuratedRelationships.All
            .Where(relationship => relationship.From.Kind == RelationshipEndKind.Concept
                && relationship.To.Kind == RelationshipEndKind.Concept
                && competing.Contains(relationship.Kind))
            .GroupBy(relationship => PairOf(relationship.From.Type, relationship.To.Type))
            .Where(group => group.Select(relationship => relationship.Kind).Distinct().Count() > 1)
            .Select(group => $"{group.Key.First} and {group.Key.Second} are stated as {string.Join(" and ", group.Select(relationship => relationship.Kind).Distinct())}.")
            .ToList();

        AssertNoFindings(findings);
    }

    private static (string First, string Second) PairOf(Type first, Type second) =>
        string.CompareOrdinal(first.FullName, second.FullName) <= 0
            ? (first.FullName ?? first.Name, second.FullName ?? second.Name)
            : (second.FullName ?? second.Name, first.FullName ?? first.Name);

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

    // A concept document opens by naming the concept it specializes; that claim is either a curated
    // refinement or a curated equivalence, so a specialization stated only in prose cannot fall out of
    // the index - the answer search's page stated one the index did not record.
    [Fact]
    public void EveryStatedSpecialization_IsCuratedAsARefinementOrAnEquivalence()
    {
        var conceptsDirectory = Path.Combine(TestRepository.FolderOf("DSAExperimentation.Learning"), "Concepts");
        var curated = CuratedConceptPairs();
        var findings = new List<string>();

        foreach (var conceptType in ConceptSet.TypesIn(typeof(Concept).Assembly))
        {
            var document = File.ReadAllText(ConceptDocuments.PathOf(conceptType, conceptsDirectory));

            foreach (var generalType in StatedSpecializations(document))
            {
                if (!curated.Contains((conceptType, generalType)))
                {
                    findings.Add(
                        $"{conceptType.Name} states a specialization of {generalType.Name} that the index does not record.");
                }
            }
        }

        AssertNoFindings(findings);
    }

    // The concept-to-concept pairs the index records as a refinement or an equivalence, in either
    // direction, since a document names the general concept and an equivalence has no direction.
    private static HashSet<(Type Specialized, Type General)> CuratedConceptPairs() =>
        [.. CuratedRelationships.All
            .Where(relationship => relationship.Kind is RelationshipKind.Refines or RelationshipKind.EquivalentTo
                && relationship.From.Kind == RelationshipEndKind.Concept
                && relationship.To.Kind == RelationshipEndKind.Concept)
            .SelectMany(relationship => new[]
            {
                (Specialized: relationship.From.Type, General: relationship.To.Type),
                (Specialized: relationship.To.Type, General: relationship.From.Type),
            })];

    // The concepts a document names as the one it specializes: "the specialization of [title](Type.md)",
    // where the link's file stem is the concept type's name.
    private static IReadOnlyList<Type> StatedSpecializations(string document) =>
        [.. System.Text.RegularExpressions.Regex
            .Matches(document, @"specialization of \[[^\]]+\]\((?<file>[A-Za-z0-9]+)\.md\)")
            .Select(match => ConceptSet.TypesIn(typeof(Concept).Assembly)
                .Single(type => type.Name == match.Groups["file"].Value))];

    // The review's potential applicability (ARCHITECTURE 21.4): a proposed application names a question
    // a concept could answer where no strategy does, and the question sits outside the slices - a
    // proposed edge over an implemented pair would present code the repository already has as missing.
    [Fact]
    public void EveryProposedApplication_NamesAQuestionNoStrategyImplementsAndOutsideTheSlices()
    {
        var implemented = CuratedRelationships.All
            .Where(relationship => relationship.Kind == RelationshipKind.ReducesTo
                && relationship.From.Kind == RelationshipEndKind.Strategy)
            .Select(relationship => (relationship.From.Type, relationship.To.Type))
            .ToHashSet();
        var slices = SliceProblems.All.ToHashSet();
        var findings = CuratedRelationships.All
            .Where(relationship => relationship.Evidence == EvidenceClass.Proposed)
            .SelectMany(relationship => new[]
            {
                implemented.Contains((relationship.From.Type, relationship.To.Type))
                    ? $"{relationship.From.Identity} is proposed for {relationship.To.Identity}, but a strategy implements that reduction."
                    : null,
                slices.Contains(relationship.From.Type)
                    ? $"{relationship.From.Identity} is proposed but belongs to the slices."
                    : null,
            })
            .OfType<string>()
            .ToList();

        AssertNoFindings(findings);
    }

    [Fact]
    public void EveryConceptReduction_MatchesTheProblemsSpecializationChain()
    {
        var expectedComputations = new Dictionary<Type, string[]>
        {
            [typeof(CandidateDominance)] =
            [
                "Candidate dominance on a sliding window over arrival order",
                "Monotonic-stack span resolution over arrival order",
                "Nested window scanning with running state",
            ],
            [typeof(SuffixTextIndex)] =
            [
                "Suffix indexing over one text or a collection of words",
                "Linear-time string matching and prefix/palindrome indexing",
                "Trie-indexed prefix lookups over string keys",
            ],
            [typeof(PrefixDifference)] = ["Prefix-difference range queries over group-valued sequences"],
            [typeof(BisectionSearch)] = ["Binary search over a monotone ordered domain"],
            [typeof(BoundedIntegerArithmetic)] = ["Bounded integer arithmetic and enumeration"],
            [typeof(CharacterSequenceScanning)] = ["Character-sequence scanning and parsing"],
            [typeof(ComparisonSorting)] = ["Sorting and ordered traversal over a finite sequence"],
            [typeof(GeometricComputation)] = ["Geometric predicate and measurement over coordinates"],
            [typeof(GridTraversal)] = ["Two-dimensional grid traversal and coordinate processing"],
            [typeof(HashBackedLookup)] = ["Hash-backed membership and frequency lookup"],
            [typeof(LinearSequenceScan)] = ["Single-pass sequence scan with running state"],
            [typeof(LinkedListTraversal)] = ["Linked-list traversal and pointer manipulation"],
            [typeof(PairCancellation)] = ["Pair cancellation over candidate values"],
            [typeof(PrefixAccumulation)] = ["Running prefix-state accumulation and difference scanning"],
            [typeof(RandomizedSampling)] = ["Randomized uniform sampling and permutation"],
            [typeof(SortedGreedySelection)] = ["Sorted greedy selection over candidates"],
            [typeof(SortedTwoPointer)] = ["Sorted two-pointer convergence over ordered candidates"],
            [typeof(StackCollisionResolution)] = ["Stack-based collision resolution"],
            [typeof(StateMachineSimulation)] = ["Sequential state-machine simulation"],
            [typeof(StatefulDataStructure)] = ["Stateful data-structure operation maintenance"],
            [typeof(SuffixExtremumGreedy)] = ["Suffix-extremum greedy cutting"],
            [typeof(TreePathTraversal)] = ["Rooted binary-tree path traversal"],
            [typeof(TwoLargestBoundGain)] = ["Two-largest blocking-bound gain scan"],
        };
        var findings = new List<string>();

        foreach (var relationship in CuratedRelationships.All
            .Where(relationship => relationship.Kind == RelationshipKind.ReducesTo
                && relationship.From.Kind == RelationshipEndKind.Strategy
                && expectedComputations.ContainsKey(relationship.To.Type)))
        {
            var specialization = ProblemSpecializations.Of(relationship.From.Type);

            if (specialization is null)
            {
                findings.Add($"{relationship.From.Identity} has no problem specialization.");
                continue;
            }

            var allowed = expectedComputations[relationship.To.Type];

            if (!allowed.Contains(specialization.SharedComputation, StringComparer.Ordinal))
            {
                findings.Add(
                    $"{relationship.From.Identity} reduces to {relationship.To.Identity} but its specialization"
                    + $" chain is '{specialization.SharedComputation}'.");
            }
        }

        AssertNoFindings(findings);
    }

    private static void AssertNoFindings(IReadOnlyCollection<string> findings)
    {
        var report = string.Join(Environment.NewLine, findings);

        Assert.True(findings.Count == 0, report);
    }
}
