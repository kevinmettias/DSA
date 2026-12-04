using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Index;

// One row of the derived relationship index (ARCHITECTURE 21.4): the relationship's two ends by stable
// identity, its kind and evidence class, and the source that states it. The identities are full
// names, not Types, because a generated row has no typeof to name: a library type or Domain model is
// its full name, a strategy its solution type and method joined by a dot, a question its solution
// type, and a benchmark arm its class and method. One row is one line of relationships.tsv, and a
// row's identity is the line it writes, so the sorted set of rows is the file.
internal readonly record struct IndexRow : IComparable<IndexRow>
{
    private const string NoSourceMessage = "A relationship row names its source.";

    public IndexEnds Ends { get; }

    public string From => Ends.From;

    public RelationshipKind Kind { get; }

    public string To => Ends.To;

    public EvidenceClass Evidence { get; }

    public string Source { get; }

    // ARCHITECTURE 21.4's spelling: BenchmarkedAgainst is "benchmarked against" in the file.
    public string KindText => RelationshipKindText.Of(Kind);

    // The tab-separated row, which is also the sort key: the file is this line per row, sorted.
    public string Line => string.Join('\t', From, KindText, To, Evidence.ToString(), Source);

    public IndexRow(IndexEnds ends, RelationshipKind kind, EvidenceClass evidence, string source)
    {
        Ends = ends;
        Kind = kind;
        Evidence = evidence;
        Source = RequireSource(source);
    }

    public int CompareTo(IndexRow other) => string.CompareOrdinal(Line, other.Line);

    private static string RequireSource(string source)
    {
        if (string.IsNullOrWhiteSpace(source))
        {
            throw new ArgumentException(NoSourceMessage, nameof(source));
        }

        return source;
    }
}
