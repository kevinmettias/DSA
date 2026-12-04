using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Tests;

// A declared comparison the baseline table measured (P1.2): both arms measured gives a Measured row
// with the table's date; a comparison one or neither arm measured stays only Declared.
public sealed partial class MeasuredRelationshipsTests
{
    private static readonly IndexRow MeasuredComparison = new(
        new IndexEnds("A.B.Class.Tree", "A.B.Class.Dag"), RelationshipKind.BenchmarkedAgainst, EvidenceClass.Declared, "declared");

    [Fact]
    public void Of_AComparisonBothArmsMeasured_BecomesMeasured()
    {
        var rows = MeasuredRelationships.Of([MeasuredComparison], MeasurementsOf("A.B.Class.Tree", "A.B.Class.Dag")).ToList();
        var expected = new IndexRow(
            MeasuredComparison.Ends, RelationshipKind.BenchmarkedAgainst, EvidenceClass.Measured, "baseline.tsv (2026-10-03)");

        Assert.Equal([expected], rows);
    }

    [Fact]
    public void Of_AComparisonOneArmMeasured_StatesNothing() =>
        Assert.Empty(MeasuredRelationships.Of([MeasuredComparison], MeasurementsOf("A.B.Class.Tree")));

    private static BaselineMeasurements MeasurementsOf(params string[] arms)
    {
        var path = Path.Combine(AppContext.BaseDirectory, $"measured-probe-{Guid.NewGuid():N}.tsv");
        var rows = arms.Select(arm => $"{arm}(Size: 4)\t1.0\t2");
        File.WriteAllText(path, $"# captured 2026-10-03\n{string.Join('\n', rows)}\n");

        try
        {
            return BaselineMeasurements.Read(path);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
