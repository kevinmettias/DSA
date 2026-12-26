using DSAExperimentation.Learning.Library;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Pages;
using DSAExperimentation.Learning.Tests.Concepts;

namespace DSAExperimentation.Learning.Tests;

// The concept page's text (ARCHITECTURE 21.4, P1.5-W1): its twelve authored sections in order with an
// absent one written as "not written yet", each evidence class under its name, a Proposed relationship
// named Proposed, a specialization record under its heading with its prose, an experiment that says it
// has no measured row rather than stating a measurement, and a restricted strategy's entry naming its
// domain type and not-applicable count beside a non-restricted entry that names none (P1.8). The page
// fixture omits most of the twelve, and the probe record is what the written heading pairs with.
public sealed partial class ConceptPageRendererTests
{
    private const string RefreshCommand = "dotnet run --project DSAExperimentation.Learning -- pages";

    private static readonly Lazy<string> Rendered = new(() => ConceptPageRenderer.Render(FixturePage(), RefreshCommand));

    [Fact]
    public void Render_PutsTheAuthoredSectionsInArchitecturesOrder()
    {
        var positions = ConceptSections.Titles.Select(title => Rendered.Value.IndexOf($"## {title}", StringComparison.Ordinal)).ToList();

        Assert.All(positions, position => Assert.True(position >= 0));
        Assert.Equal(positions.Order(), positions);
    }

    [Fact]
    public void Render_NamesEachFamilyWithItsStudyPath() =>
        AssertRendered("Families: [Boundary maintenance](../Study/path-boundary-maintenance.md).");

    [Fact]
    public void AnAuthoredSectionTheDocumentOmits_IsWrittenAsNotWrittenYet() =>
        AssertRendered($"## Preconditions\n\n{ConceptPageRenderer.NotWritten}");

    [Fact]
    public void AnAuthoredSectionTheDocumentCarries_IsWrittenFromTheMarkdown() =>
        AssertRendered("fixture's definition");

    [Fact]
    public void ARelationshipOfEachEvidenceClass_RendersUnderItsClass() =>
        Assert.All(Enum.GetValues<EvidenceClass>(), evidence => AssertRendered($"{evidence}: "));

    [Fact]
    public void AProposedRelationship_IsNamedProposed()
    {
        var line = LineContaining("[the proposed concept](SpecializedProbeConcept.md)");

        Assert.Contains(nameof(EvidenceClass.Proposed), line, StringComparison.Ordinal);
    }

    [Fact]
    public void ASpecializationRecord_RendersWithItsHeadingAndProse()
    {
        AssertRendered($"### {Heading()}");
        AssertRendered("The fixture names one guarantee a real record would state.");
        AssertRendered($"- kind: {SpecializationKindText.Of(FixturePage().Specializations[0].Record.Kind)}");
    }

    [Fact]
    public void AnExperimentWithAMeasuredRow_StatesTheDate() =>
        AssertRendered("measured 2026-01-02 (baseline.tsv)");

    [Fact]
    public void AnExperimentWithoutAMeasuredRow_SaysSo() =>
        AssertRendered("benchmarked against `Base.Unmeasured`: no measured row");

    [Fact]
    public void AProblemApplication_NamesItsStrategyRolesVerdictsAndConstraints()
    {
        AssertRendered("**[Fixture problem](../Problems/fixture-problem.md)** (`fixture-problem`)");
        AssertRendered("constraints: 1 <= n <= 10");
        AssertRendered("`FixtureStrategy` [Reference, Interview, with the library]");
        AssertRendered("judged 3");
        AssertRendered("execution only 2");
        AssertRendered("requires Some required concept");
    }

    [Fact]
    public void ARestrictedStrategy_NamesItsDomainTypeAndNotApplicableCount()
    {
        var line = LineContaining("RestrictedFixtureStrategy");

        Assert.Contains("Example.RestrictedDomain", line, StringComparison.Ordinal);
        Assert.Contains("4 not applicable", line, StringComparison.Ordinal);
    }

    [Fact]
    public void ANonRestrictedStrategy_NamesNoDomain()
    {
        var line = LineContaining("`FixtureStrategy`");

        Assert.DoesNotContain("domain", line, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void AnImplementation_NamesTheStrategiesTheIndexReachesItFrom() =>
        AssertRendered("`Example.Type` — reached by 5 enrolled strategies (derived)");

    [Fact]
    public void AConceptWithNoDirectProblems_LinksRelatedConceptsWhereProblemsAreGrouped()
    {
        var rendered = ConceptPageRenderer.Render(
            FixturePage() with
            {
                Applications = [],
                RelatedProblems = [new RelatedProblemsView(typeof(SpecializedProbeConcept), "Related probe concept", 3)],
            },
            RefreshCommand);

        Assert.Contains("No strategy reduces directly to this concept; problems are grouped under related concepts:", rendered, StringComparison.Ordinal);
        Assert.Contains("- [Related probe concept](SpecializedProbeConcept.md) — 3 problems", rendered, StringComparison.Ordinal);
    }

    [Fact]
    public void AProposedApplication_IsRenderedApartAndSaysItIsNotImplemented() =>
        AssertRendered(
            "**[Proposed problem](https://example.test/problems/proposed-problem/)** (`proposed-problem`) — not implemented; would apply Page fixture concept / First variation");

    [Fact]
    public void TheImplementationsSection_ExplainsItsTwoEvidenceForms() =>
        AssertRendered("A type's line names the curation that claims it, the derived count of enrolled");

    [Fact]
    public void ACuratedImplementation_NamesItsRelationshipSourceAndDerivedReach() =>
        AssertRendered(
            "`Curated.Type` — named by the curated implementation relationship (curated source)"
            + "; reached by 4 enrolled strategies (derived)");

    [Fact]
    public void ACuratedImplementation_NamesItsAlternativeImplementationAndSource() =>
        AssertRendered("; alternative implementation to `Alternative.Type` (`alternative source`)");

    [Fact]
    public void ACuratedImplementationNothingReaches_StatesOnlyItsRelationshipSource() =>
        AssertRendered("`Curated.Unreached` — named by the curated implementation relationship (curated source)\n");

    [Fact]
    public void AContract_NamesItsSourceTheTypesImplementingItAndTheContractsRefiningIt()
    {
        AssertRendered("- `Example.IContract` — stated in `contract source`\n");
        AssertRendered("  - implemented by `Example.Implementation`\n");
        AssertRendered("  - refined by `Example.IRefinement`\n");
    }

    [Fact]
    public void AContract_ComesBeforeTheImplementations()
    {
        var contract = Rendered.Value.IndexOf("## Contract", StringComparison.Ordinal);
        var implementations = Rendered.Value.IndexOf("## Implementations", StringComparison.Ordinal);

        Assert.InRange(contract, 0, implementations);
    }

    [Fact]
    public void AConceptNoContractStates_HasNoContractSection()
    {
        var rendered = ConceptPageRenderer.Render(FixturePage() with { Contracts = [] }, RefreshCommand);

        Assert.DoesNotContain("## Contract", rendered, StringComparison.Ordinal);
    }

    private static void AssertRendered(string fragment) =>
        Assert.Contains(fragment, Rendered.Value, StringComparison.Ordinal);

    private static string LineContaining(string fragment) =>
        Rendered.Value.Split('\n').Single(line => line.Contains(fragment, StringComparison.Ordinal));

    private static RelatedConcept Related(EvidenceClass evidence, string source, string toTitle) =>
        new(typeof(ProbeConcept), "Probe concept", typeof(SpecializedProbeConcept), $"the {toTitle} concept",
            RelationshipKind.Refines, evidence, source, null);

    private static ConceptPage FixturePage() =>
        new()
        {
            Title = "Page fixture concept",
            Families = [ConceptFamily.BoundaryMaintenance],
            AuthoredSections = ConceptSections.BodiesOf(File.ReadAllText(FixtureDocumentPath())),
            Related =
            [
                Related(EvidenceClass.Declared, "declared source", "defined"),
                Related(EvidenceClass.Derived, "derived source", "derived"),
                Related(EvidenceClass.Verified, "verified source", "verified"),
                Related(EvidenceClass.Measured, "measured source", "measured"),
                Related(EvidenceClass.Proposed, "proposed source", "proposed"),
            ],
            Specializations =
            [
                new(
                    ProbeConcept.ProbeSpecialization,
                    Heading(),
                    ConceptSections.BodyUnder(SpecializedProbeDocument(), Heading())),
            ],
            Contracts =
            [
                new ContractView("Example.IContract", "contract source", ["Example.Implementation"], ["Example.IRefinement"]),
            ],
            Implementations =
            [
                new ImplementationView("Example.Type", 5, null),
                new ImplementationView("Curated.Type", 4, "curated source", [("Alternative.Type", "alternative source")]),
                new ImplementationView("Curated.Unreached", 0, "curated source"),
            ],
            Experiments =
            [
                ("Arm.Measured", "Base.Measured", new DateOnly(2026, 1, 2)),
                ("Arm.Unmeasured", "Base.Unmeasured", null),
            ],
            Proposed = [new ProposedApplication("Proposed problem", "proposed-problem", "https://example.test/problems/proposed-problem/", "First variation")],
            Applications =
            [
                new(
                    ProbeConcept.FirstVariation,
                    [
                        new(
                            "Fixture problem",
                            "fixture-problem",
                            ["1 <= n <= 10"],
                            [
                                new(
                                    "FixtureStrategy",
                                    StrategyWay.UsesTheLibrary,
                                    ["Reference", "Interview"],
                                    [("judged", 3), ("differential", 1), ("execution only", 2), ("not applicable", 0), ("skipped", 0), ("failed", 0)],
                                    ["Some required concept"],
                                    null),
                                new(
                                    "RestrictedFixtureStrategy",
                                    StrategyWay.ByHand,
                                    ["Restricted"],
                                    [("judged", 1), ("differential", 0), ("execution only", 0), ("not applicable", 4), ("skipped", 0), ("failed", 0)],
                                    [],
                                    "Example.RestrictedDomain"),
                            ]),
                    ]),
            ],
        };

    private static string Heading() =>
        ConceptDocuments.SpecializationHeading(
            ConceptSet.InstanceOf(typeof(ProbeConcept)),
            ConceptSet.InstanceOf(typeof(SpecializedProbeConcept)));

    private static string SpecializedProbeDocument() =>
        File.ReadAllText(ConceptDocuments.PathOf(typeof(SpecializedProbeConcept), FixtureConceptsFolder()));

    private static string FixtureDocumentPath() =>
        ConceptDocuments.PathOf(typeof(PageFixtureConcept), FixtureConceptsFolder());

    private static string FixtureConceptsFolder() =>
        Path.Combine(TestRepository.FolderOf("DSAExperimentation.Learning.Tests"), "Concepts");
}
