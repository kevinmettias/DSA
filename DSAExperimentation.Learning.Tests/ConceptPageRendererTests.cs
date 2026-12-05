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
        var line = LineContaining("Probe concept refines the proposed concept");

        Assert.Contains(nameof(EvidenceClass.Proposed), line, StringComparison.Ordinal);
    }

    [Fact]
    public void ASpecializationRecord_RendersWithItsHeadingAndProse()
    {
        AssertRendered($"### {Heading()}");
        AssertRendered("The fixture names one guarantee a real record would state.");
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
        AssertRendered("`FixtureStrategy` [Reference, Interview]");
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
    public void AProposedApplication_IsRenderedApartAndSaysItIsNotImplemented() =>
        AssertRendered(
            "**Proposed problem** (`proposed-problem`) — not implemented; would apply Page fixture concept / First variation");

    [Fact]
    public void ACuratedImplementation_NamesItsRelationshipSource() =>
        AssertRendered("`Curated.Type` — named by the curated implementation relationship (curated source)");

    private static void AssertRendered(string fragment) =>
        Assert.Contains(fragment, Rendered.Value, StringComparison.Ordinal);

    private static string LineContaining(string fragment) =>
        Rendered.Value.Split('\n').Single(line => line.Contains(fragment, StringComparison.Ordinal));

    private static ConceptPage FixturePage() =>
        new()
        {
            Title = "Page fixture concept",
            AuthoredSections = ConceptSections.BodiesOf(File.ReadAllText(FixtureDocumentPath())),
            Related =
            [
                new("Probe concept refines the declared concept", RelationshipKind.Refines, EvidenceClass.Declared, "declared source"),
                new("Probe concept refines the derived concept", RelationshipKind.Refines, EvidenceClass.Derived, "derived source"),
                new("Probe concept refines the verified concept", RelationshipKind.Refines, EvidenceClass.Verified, "verified source"),
                new("Probe concept refines the measured concept", RelationshipKind.Refines, EvidenceClass.Measured, "measured source"),
                new("Probe concept refines the proposed concept", RelationshipKind.Refines, EvidenceClass.Proposed, "proposed source"),
            ],
            Specializations =
            [
                new(
                    ProbeConcept.ProbeSpecialization,
                    Heading(),
                    ConceptSections.BodyUnder(SpecializedProbeDocument(), Heading())),
            ],
            Implementations =
            [
                new ImplementationView("Example.Type", 5, null),
                new ImplementationView("Curated.Type", null, "curated source"),
            ],
            Experiments =
            [
                ("Arm.Measured", "Base.Measured", new DateOnly(2026, 1, 2)),
                ("Arm.Unmeasured", "Base.Unmeasured", null),
            ],
            Proposed = [new ProposedApplication("Proposed problem", "proposed-problem", "First variation")],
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
                                    ["Reference", "Interview"],
                                    [("judged", 3), ("differential", 1), ("execution only", 2), ("not applicable", 0), ("skipped", 0), ("failed", 0)],
                                    ["Some required concept"],
                                    null),
                                new(
                                    "RestrictedFixtureStrategy",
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
