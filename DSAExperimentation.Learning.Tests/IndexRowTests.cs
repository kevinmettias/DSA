using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Tests;

// One row of the generated index (P1.2): its line is the tab-separated file row and its sort key, so
// the sorted set of rows is the file.
public sealed partial class IndexRowTests
{
    [Fact]
    public void Line_JoinsTheFiveColumnsWithTabs() =>
        Assert.Equal("A.B\tuses\tC.D\tDerived\tthe source", Row().Line);

    [Fact]
    public void KindText_SpellsTheKindAsWords() =>
        Assert.Equal("benchmarked against", Row(RelationshipKind.BenchmarkedAgainst).KindText);

    [Fact]
    public void SpecializationRow_SpellsItsRecordKindAndLeavesRelationshipKindUnset()
    {
        var row = new IndexRow(
            new IndexEnds("Concept.From", "Concept.To"),
            SpecializationKind.Refinement,
            EvidenceClass.Declared,
            "specialization record, evidence Example.Benchmarks");

        Assert.Null(row.Kind);
        Assert.Equal(SpecializationKind.Refinement, row.Specialization);
        Assert.Equal("refinement", row.KindText);
        Assert.Equal("Concept.From\trefinement\tConcept.To\tDeclared\tspecialization record, evidence Example.Benchmarks", row.Line);
    }

    [Fact]
    public void ConfigurationFactRow_SpellsItsKindAndLeavesRelationshipAndSpecializationUnset()
    {
        var row = new IndexRow(
            new IndexEnds("Example.Family.Dedicated", "Verified"),
            "configuration status",
            EvidenceClass.Declared,
            "experiment declaration: Example.Family");

        Assert.Null(row.Kind);
        Assert.Null(row.Specialization);
        Assert.Equal("configuration status", row.FactKind);
        Assert.Equal("configuration status", row.KindText);
        Assert.Equal("Example.Family.Dedicated\tconfiguration status\tVerified\tDeclared\texperiment declaration: Example.Family", row.Line);
    }

    [Fact]
    public void FromAndToAndEnds_AreTheRowsEnds()
    {
        var row = Row();

        Assert.Equal("A.B", row.From);
        Assert.Equal("C.D", row.To);
        Assert.Equal("A.B", row.Ends.From);
        Assert.Equal("C.D", row.Ends.To);
    }

    [Fact]
    public void CompareTo_OrdersByTheLine()
    {
        var first = new IndexRow(new IndexEnds("A", "Z"), RelationshipKind.Uses, EvidenceClass.Derived, "src");
        var second = new IndexRow(new IndexEnds("B", "Z"), RelationshipKind.Uses, EvidenceClass.Derived, "src");

        Assert.True(first.CompareTo(second) < 0);
        Assert.True(second.CompareTo(first) > 0);
    }

    [Fact]
    public void ABlankSource_IsRefused() =>
        Assert.Throws<ArgumentException>(
            () => new IndexRow(new IndexEnds("A", "B"), RelationshipKind.Uses, EvidenceClass.Derived, " "));

    private static IndexRow Row(RelationshipKind kind = RelationshipKind.Uses) =>
        new(new IndexEnds("A.B", "C.D"), kind, EvidenceClass.Derived, "the source");
}
