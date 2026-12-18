namespace DSAExperimentation.Learning.Model;

// A specialization record (ARCHITECTURE 21.4): why one implementation differs from another, not only
// that the two are related. C# carries what the compiler can check - the two concept ends, the
// implementations on each side, the evidence the record rests on and the kind of relationship it
// claims (refinement, representation, composition, reduction or alternative implementation), which
// the concept graph corroborates; the aspects (the guarantee added, the state and operations removed,
// the proof obligation, what fails when the guarantee is false, the complexity changed, the
// specialization mechanism, how each property is realized, the abstractions eliminated, and since
// ARCHITECTURE 21.10 the replaced contract, the dimensions bound and left open, and the resource
// change) are prose in the To concept's Markdown, under the heading ConceptDocuments pairs with this
// record, so no explanation is stored as a C# string.
internal sealed record SpecializationRecord
{
    private const string ConceptEndMessage =
        "A specialization record's ends are concepts, built with RelationshipEnd.Concept.";

    private const string EvidenceMessage = "A specialization record's evidence is a class.";

    private const string UnknownKindMessage = "Unknown specialization kind.";

    public RelationshipEnd From { get; }

    public RelationshipEnd To { get; }

    public IReadOnlyList<RelationshipEnd> FromImplementations { get; }

    public IReadOnlyList<RelationshipEnd> ToImplementations { get; }

    public Type Evidence { get; }

    public SpecializationKind Kind { get; }

    public SpecializationRecord(
        RelationshipEnd from,
        RelationshipEnd to,
        SpecializationImplementations implementations,
        Type evidence,
        SpecializationKind kind) =>
        (From, To, FromImplementations, ToImplementations, Evidence, Kind) = Validated(from, to, implementations, evidence, kind);

    private static (
        RelationshipEnd From,
        RelationshipEnd To,
        IReadOnlyList<RelationshipEnd> FromImplementations,
        IReadOnlyList<RelationshipEnd> ToImplementations,
        Type Evidence,
        SpecializationKind Kind)
        Validated(
            RelationshipEnd from,
            RelationshipEnd to,
            SpecializationImplementations implementations,
            Type evidence,
            SpecializationKind kind)
    {
        var sides = RequireImplementations(implementations);

        return (
            RequireConceptEnd(from, nameof(from)),
            RequireConceptEnd(to, nameof(to)),
            sides.From,
            sides.To,
            RequireClass(evidence),
            RequireKind(kind));
    }

    private static SpecializationImplementations RequireImplementations(
        SpecializationImplementations implementations)
    {
        ArgumentNullException.ThrowIfNull(implementations);

        return implementations;
    }

    private static RelationshipEnd RequireConceptEnd(RelationshipEnd end, string parameter)
    {
        if (end.Kind != RelationshipEndKind.Concept || end.Type is null)
        {
            throw new ArgumentException(ConceptEndMessage, parameter);
        }

        return end;
    }

    private static Type RequireClass(Type evidence)
    {
        ArgumentNullException.ThrowIfNull(evidence);

        if (!evidence.IsClass)
        {
            throw new ArgumentException(EvidenceMessage, nameof(evidence));
        }

        return evidence;
    }

    private static SpecializationKind RequireKind(SpecializationKind kind)
    {
        if (!Enum.IsDefined(kind))
        {
            throw new ArgumentOutOfRangeException(nameof(kind), kind, UnknownKindMessage);
        }

        return kind;
    }
}
