using DSAExperimentation.Algorithms.Reducing;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Tests.Concepts;

namespace DSAExperimentation.Learning.Tests;

// One relationship (ARCHITECTURE 21.4): every kind and evidence class is constructible over a probe
// concept, and a Proposed relationship is never stored as Uses or Implements. Potential applicability
// is a Proposed reduction - an unimplemented one - not a claim that the code already does it.
public sealed partial class RelationshipTests
{
    private const string Source = "Relationships/Probe.cs";

    [Fact]
    public void EveryRelationshipKind_IsConstructibleOverAProbeConcept() =>
        Assert.All(
            Enum.GetValues<RelationshipKind>(),
            kind =>
            {
                var relationship = new Relationship(StatementOf(kind), EvidenceClass.Declared, Source);

                Assert.Equal(kind, relationship.Kind);
                Assert.Equal(kind, relationship.Statement.Kind);
                Assert.Equal(typeof(ProbeConcept), relationship.From.Type);
                Assert.Equal(typeof(Reduce), relationship.To.Type);
            });

    [Fact]
    public void EveryEvidenceClass_IsConstructibleOverAProbeConcept() =>
        Assert.All(
            Enum.GetValues<EvidenceClass>(),
            evidence =>
            {
                var relationship = new Relationship(StatementOf(RelationshipKind.Refines), evidence, Source);

                Assert.Equal(evidence, relationship.Evidence);
            });

    [Fact]
    public void AProposedUse_IsRefused() =>
        Assert.Throws<ArgumentException>(
            () => new Relationship(StatementOf(RelationshipKind.Uses), EvidenceClass.Proposed, Source));

    [Fact]
    public void AProposedImplementation_IsRefused() =>
        Assert.Throws<ArgumentException>(
            () => new Relationship(StatementOf(RelationshipKind.Implements), EvidenceClass.Proposed, Source));

    [Fact]
    public void APotentialApplicability_IsRecordedAsAProposedReduction()
    {
        var relationship = new Relationship(StatementOf(RelationshipKind.ReducesTo), EvidenceClass.Proposed, Source);

        Assert.Equal(RelationshipKind.ReducesTo, relationship.Kind);
        Assert.Equal(EvidenceClass.Proposed, relationship.Evidence);
    }

    [Fact]
    public void ARelationshipWithoutASource_IsRefused() =>
        Assert.Throws<ArgumentException>(
            () => new Relationship(StatementOf(RelationshipKind.Refines), EvidenceClass.Declared, " "));

    [Fact]
    public void Relationship_FromAndTo_AreTheStatementsOwnEnds()
    {
        var statement = StatementOf(RelationshipKind.Refines);
        var relationship = new Relationship(statement, EvidenceClass.Declared, Source);

        Assert.Equal(statement.From, relationship.From);
        Assert.Equal(statement.To, relationship.To);
    }

    [Fact]
    public void RelationshipKinds_AreExactlySectionsTwelve() =>
        Assert.Equal(
            [
                "Refines",
                "Composes",
                "Implements",
                "Represents",
                "ReducesTo",
                "Requires",
                "Eliminates",
                "AlternativeTo",
                "Uses",
                "BenchmarkedAgainst",
                "EquivalentTo",
                "DualOf",
            ],
            Enum.GetNames<RelationshipKind>());

    [Fact]
    public void EvidenceClasses_AreExactlySectionsFive() =>
        Assert.Equal(
            ["Declared", "Derived", "Verified", "Measured", "Proposed"],
            Enum.GetNames<EvidenceClass>());

    private static RelationshipStatement StatementOf(RelationshipKind kind) =>
        new(RelationshipEnd.Concept(typeof(ProbeConcept)), kind, RelationshipEnd.LibraryType(typeof(Reduce)));
}
