using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Index;

// A declared comparison the benchmark tier has measured (ARCHITECTURE 21.4, Measured evidence): the
// same benchmarked-against statement as the Declared row, with the measurement's evidence and its
// table's date for a source. Only a comparison both of whose arms the table measured becomes a row,
// since a ratio needs the two times the baseline table holds; the Declared row still states the
// comparison where it was never run.
internal static class MeasuredRelationships
{
    internal static IEnumerable<IndexRow> Of(IEnumerable<IndexRow> benchmarkedAgainstRows, BaselineMeasurements measurements) =>
        benchmarkedAgainstRows
            .Where(row => row.Evidence == EvidenceClass.Declared)
            .Where(row => measurements.ArmIdentities.Contains(row.From) && measurements.ArmIdentities.Contains(row.To))
            .Select(row => new IndexRow(
                row.Ends,
                row.Kind ?? throw new InvalidOperationException("A measured comparison row names a relationship kind."),
                EvidenceClass.Measured,
                measurements.Source));
}
