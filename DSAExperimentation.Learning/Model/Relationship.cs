namespace DSAExperimentation.Learning.Model;

// One relationship of the concept index (ARCHITECTURE 21.4): the statement it makes, the class of
// evidence for it, and the source - the file, analysis or measurement - it came from. Potential
// applicability is a Proposed relationship: an unimplemented reduction, such as a question solvable by
// a concept no strategy uses. Uses and Implements say the code already does it, so Proposed is refused
// with either kind.
internal readonly record struct Relationship
{
    private const string BothEndsMessage = "A relationship states both of its ends.";
    private const string UnknownKindMessage = "Unknown relationship kind.";
    private const string UnknownEvidenceMessage = "Unknown evidence class.";
    private const string ProposedReductionNote = "potential applicability is recorded as an unimplemented reduction (ARCHITECTURE 21.4).";
    private const string NoSourceMessage = "A relationship names its source.";

    public RelationshipStatement Statement { get; }

    public EvidenceClass Evidence { get; }

    public string Source { get; }

    public RelationshipEnd From => Statement.From;

    public RelationshipKind Kind => Statement.Kind;

    public RelationshipEnd To => Statement.To;

    internal Relationship(RelationshipStatement statement, EvidenceClass evidence, string source)
    {
        Statement = statement;
        Evidence = evidence;
        Source = source;
        RequireValid(statement, evidence, source);
    }

    private static void RequireValid(RelationshipStatement statement, EvidenceClass evidence, string source)
    {
        var statesBothEnds = statement.From.Type is not null && statement.To.Type is not null;
        var knownKind = Enum.IsDefined(statement.Kind);
        var knownEvidence = Enum.IsDefined(evidence);
        var proposedIsNoImplementedFact = evidence != EvidenceClass.Proposed
            || statement.Kind is not (RelationshipKind.Uses or RelationshipKind.Implements);
        var hasSource = !string.IsNullOrWhiteSpace(source);

        if (!statesBothEnds)
        {
            throw new ArgumentException(BothEndsMessage, nameof(statement));
        }

        if (!knownKind)
        {
            throw new ArgumentOutOfRangeException(nameof(statement), statement.Kind, UnknownKindMessage);
        }

        if (!knownEvidence)
        {
            throw new ArgumentOutOfRangeException(nameof(evidence), evidence, UnknownEvidenceMessage);
        }

        if (!proposedIsNoImplementedFact)
        {
            throw new ArgumentException(
                $"A Proposed relationship cannot be {statement.Kind}, which says the code does it; {ProposedReductionNote}",
                nameof(statement));
        }

        if (!hasSource)
        {
            throw new ArgumentException(NoSourceMessage, nameof(source));
        }
    }
}
