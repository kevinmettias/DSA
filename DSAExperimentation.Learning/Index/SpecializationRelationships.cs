using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Index;

// The specialization records as rows of the derived index (ARCHITECTURE 21.4): each record's general and
// specialized concepts, its stated kind, Declared evidence and the record's evidence class as its source.
// The kind column keeps the record's own wording (refinement, representation, composition, reduction or
// alternative implementation), so the index exports the record's semantic kind rather than collapsing it
// into the concept graph's relationship vocabulary.
internal static class SpecializationRelationships
{
    internal const string SourcePrefix = "specialization record, evidence ";

    internal static IEnumerable<IndexRow> Of(IEnumerable<SpecializationRecord> records) =>
        records.Select(record => new IndexRow(
            new IndexEnds(record.From.Identity, record.To.Identity),
            record.Kind,
            EvidenceClass.Declared,
            SourcePrefix + (record.Evidence.FullName ?? record.Evidence.Name)));
}
