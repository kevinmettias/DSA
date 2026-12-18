using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Index;

// One row of the derived relationship index (ARCHITECTURE 21.4): the relationship's two ends by stable
// identity, its kind and evidence class, and the source that states it. A row's kind is either one of
// the concept graph's relationship kinds or one of a specialization record's kinds, kept apart so the
// index can export both vocabularies without conflating them. The identities are full names, not
// Types, because a generated row has no typeof to name: a library type or Domain model is its full
// name, a strategy its solution type and method joined by a dot, a question its solution type, and a
// benchmark arm its class and method. One row is one line of relationships.tsv, and a row's identity
// is the line it writes, so the sorted set of rows is the file.
internal readonly record struct IndexRow : IComparable<IndexRow>
{
    private const string NoSourceMessage = "A relationship row names its source.";
    private const string NoFactKindMessage = "A configuration fact row names its kind.";
    private const string OneKindMessage = "A relationship row names exactly one kind, relationship, specialization or configuration fact.";

    public IndexEnds Ends { get; }

    public string From => Ends.From;

    public RelationshipKind? Kind { get; }

    public SpecializationKind? Specialization { get; }

    // A declared configuration fact's kind, such as "configuration status"; null on every relationship row.
    public string? FactKind { get; }

    public string To => Ends.To;

    public EvidenceClass Evidence { get; }

    public string Source { get; }

    // ARCHITECTURE 21.4's spelling: BenchmarkedAgainst is "benchmarked against" in the file, a specialization
    // record's kind is spelled by SpecializationKindText, and a configuration fact carries its own kind text.
    public string KindText => Kind is { } kind
        ? RelationshipKindText.Of(kind)
        : Specialization is { } specialization
            ? SpecializationKindText.Of(specialization)
            : FactKind ?? throw new InvalidOperationException(OneKindMessage);

    // The tab-separated row, which is also the sort key: the file is this line per row, sorted.
    public string Line => string.Join('\t', From, KindText, To, Evidence.ToString(), Source);

    public IndexRow(IndexEnds ends, RelationshipKind kind, EvidenceClass evidence, string source)
        : this(ends, kind, null, null, evidence, source)
    {
    }

    public IndexRow(IndexEnds ends, SpecializationKind specialization, EvidenceClass evidence, string source)
        : this(ends, null, specialization, null, evidence, source)
    {
    }

    public IndexRow(IndexEnds ends, string factKind, EvidenceClass evidence, string source)
        : this(ends, null, null, RequireFactKind(factKind), evidence, source)
    {
    }

    private IndexRow(
        IndexEnds ends,
        RelationshipKind? kind,
        SpecializationKind? specialization,
        string? factKind,
        EvidenceClass evidence,
        string source)
    {
        var kinds = (kind.HasValue ? 1 : 0) + (specialization.HasValue ? 1 : 0) + (factKind is not null ? 1 : 0);

        if (kinds != 1)
        {
            throw new ArgumentException(OneKindMessage, nameof(kind));
        }

        Ends = ends;
        Kind = kind;
        Specialization = specialization;
        FactKind = factKind;
        Evidence = evidence;
        Source = RequireSource(source);
    }

    public int CompareTo(IndexRow other) => string.CompareOrdinal(Line, other.Line);

    private static string RequireFactKind(string factKind)
    {
        if (string.IsNullOrWhiteSpace(factKind))
        {
            throw new ArgumentException(NoFactKindMessage, nameof(factKind));
        }

        return factKind;
    }

    private static string RequireSource(string source)
    {
        if (string.IsNullOrWhiteSpace(source))
        {
            throw new ArgumentException(NoSourceMessage, nameof(source));
        }

        return source;
    }
}
