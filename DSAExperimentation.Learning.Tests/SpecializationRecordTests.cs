using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Tests.Concepts;
using DSAExperimentation.Algorithms.Graphs.Reducing;

namespace DSAExperimentation.Learning.Tests;

// A specialization record's shape (ARCHITECTURE 21.4, P1.4-W1): its two concept ends, the
// implementations on each side and the evidence it rests on, each refused unless it is of the kind
// the record claims. The probe concepts are its data until P1.3 creates the slices' concepts.
public sealed partial class SpecializationRecordTests
{
    [Fact]
    public void TheProbeRecord_CarriesItsTwoConceptEnds()
    {
        var record = ProbeConcept.ProbeSpecialization;

        Assert.Equal(RelationshipEndKind.Concept, record.From.Kind);
        Assert.Equal(RelationshipEndKind.Concept, record.To.Kind);
    }

    [Fact]
    public void TheProbeRecord_CarriesAnImplementationOnEachSide()
    {
        var record = ProbeConcept.ProbeSpecialization;

        Assert.NotEmpty(record.FromImplementations);
        Assert.NotEmpty(record.ToImplementations);
    }

    [Fact]
    public void TheProbeRecord_RestsOnAClassAsItsEvidence()
    {
        var record = ProbeConcept.ProbeSpecialization;

        Assert.True(record.Evidence.IsClass);
    }

    [Fact]
    public void TheProbeRecord_CarriesItsDeclaredKind() =>
        Assert.Equal(SpecializationKind.Refinement, ProbeConcept.ProbeSpecialization.Kind);

    [Fact]
    public void AKindOutsideTheEnum_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => ProbeRecord(kind: (SpecializationKind)int.MaxValue));

    [Fact]
    public void From_AnEndThatIsNotAConcept_IsRefused() =>
        Assert.Throws<ArgumentException>(
            () => ProbeRecord(from: RelationshipEnd.LibraryType(typeof(Reduce))));

    [Fact]
    public void To_AnEndThatIsNotAConcept_IsRefused() =>
        Assert.Throws<ArgumentException>(
            () => ProbeRecord(to: RelationshipEnd.LibraryType(typeof(Reduce))));

    [Fact]
    public void Implementations_AnEndThatIsNeitherALibraryTypeNorAStrategy_IsRefused() =>
        Assert.Throws<ArgumentException>(
            () => ProbeRecord(
                implementations: new SpecializationImplementations(
                    [RelationshipEnd.Concept(typeof(ProbeConcept))],
                    [RelationshipEnd.LibraryType(typeof(Reduce))])));

    [Fact]
    public void Implementations_ANamedSideWithNoImplementation_IsRefused() =>
        Assert.Throws<ArgumentException>(
            () => ProbeRecord(
                implementations: new SpecializationImplementations(
                    [],
                    [RelationshipEnd.LibraryType(typeof(Reduce))])));

    [Fact]
    public void Evidence_ATypeThatIsNotAClass_IsRefused() =>
        Assert.Throws<ArgumentException>(
            () => ProbeRecord(evidence: typeof(RelationshipEndKind)));

    private static SpecializationRecord ProbeRecord(
        RelationshipEnd? from = null,
        RelationshipEnd? to = null,
        SpecializationImplementations? implementations = null,
        Type? evidence = null,
        SpecializationKind kind = SpecializationKind.Refinement) =>
        new(
            from ?? RelationshipEnd.Concept(typeof(ProbeConcept)),
            to ?? RelationshipEnd.Concept(typeof(SpecializedProbeConcept)),
            implementations ?? new SpecializationImplementations(
                [RelationshipEnd.LibraryType(typeof(Reduce))],
                [RelationshipEnd.LibraryType(typeof(Reduce))]),
            evidence ?? typeof(SpecializationRecordTests),
            kind);
}
