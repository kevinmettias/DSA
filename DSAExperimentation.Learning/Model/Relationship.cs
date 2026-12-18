namespace DSAExperimentation.Learning.Model;

// One relationship of the concept index (ARCHITECTURE 21.4): the statement it makes, the class of
// evidence for it, and the source - the file, analysis or measurement - it came from. A strategy's
// reduction to a concept also names the variation it takes of that concept, which is what groups the
// problems that apply a concept on its page; every other relationship carries none. Potential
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
    private const string VariationOnNonQualifyingMessage = "Only a reduction to a concept or a concept composition carries a variation.";
    private const string ReductionWithoutVariationMessage = "A strategy's reduction to a concept names the variation it takes.";

    public RelationshipStatement Statement { get; }

    public EvidenceClass Evidence { get; }

    public string Source { get; }

    // The variation a strategy takes of the concept it reduces to (ARCHITECTURE 21.4); null on every
    // other relationship. A test checks that it is one of that concept's own variations.
    public Variation? Variation { get; }

    public RelationshipEnd From => Statement.From;

    public RelationshipKind Kind => Statement.Kind;

    public RelationshipEnd To => Statement.To;

    internal Relationship(
        RelationshipStatement statement,
        EvidenceClass evidence,
        string source,
        Variation? variation = null)
    {
        Statement = statement;
        Evidence = evidence;
        Source = source;
        Variation = variation;
        RequireValid(statement, evidence, source);
        RequireVariation(statement, variation);
    }

    // A curated reduction: the strategy takes one named variation of the concept it reduces to. The
    // strategy is stated as its solution type and method, and the variation apart from the concept end,
    // so the test that checks the two agree is not reading a value the factory derived from itself.
    internal static Relationship ReducesTo(
        (Type Solution, string Method) strategy,
        Type concept,
        Variation variation,
        string source)
    {
        var strategyEnd = RelationshipEnd.Strategy(strategy.Solution, strategy.Method);

        return new(
            new RelationshipStatement(strategyEnd, RelationshipKind.ReducesTo, RelationshipEnd.Concept(concept)),
            EvidenceClass.Declared,
            source,
            variation);
    }

    // A curated refinement: the specialised concept adds a guarantee the general one does not state.
    internal static Relationship Refines(Type specialised, Type general, string source) =>
        new(
            new RelationshipStatement(
                RelationshipEnd.Concept(specialised),
                RelationshipKind.Refines,
                RelationshipEnd.Concept(general)),
            EvidenceClass.Declared,
            source);

    // A curated reduction between concepts: the general computation is reformulated in terms of the
    // specialized one, so the general concept reduces to the specialized concept. It carries no
    // variation: a variation accompanies only a strategy's reduction to a concept.
    internal static Relationship ReducesTo(Type general, Type specialized, string source) =>
        ConceptPair(general, RelationshipKind.ReducesTo, specialized, source);

    // A curated conceptual representation: the representation concept presents the represented
    // concept through a chosen representation, as a witness represents a structure under its contract.
    // The representation is the first end, as a witness is the first end of its Represents row.
    internal static Relationship Represents(Type representation, Type represented, string source) =>
        ConceptPair(representation, RelationshipKind.Represents, represented, source);

    // A curated proposed reduction: a question the library could answer through a concept, where no
    // strategy does it yet. It is never an implemented reduction - the evidence class is Proposed and
    // the page separates it from the problems the code answers - and the question end names the
    // problem, since there is no strategy method to name.
    internal static Relationship ProposedReduction(
        Type question, Type concept, Variation? variation, string source) =>
        new(
            new RelationshipStatement(
                RelationshipEnd.Question(question),
                RelationshipKind.ReducesTo,
                RelationshipEnd.Concept(concept)),
            EvidenceClass.Proposed,
            source,
            variation);

    // A curated alternative: two concepts answer one question by different mechanisms, and a caller
    // weighs them. The first is the one the source's structure states; the relationship itself is
    // symmetric, but the ends keep a stable order so a page reads the same every run.
    internal static Relationship AlternativeTo(Type first, Type second, string source) =>
        ConceptPair(first, RelationshipKind.AlternativeTo, second, source);

    // A curated alternative between two library types: both realize one overlapping capability by
    // different mechanisms, with neither refining the other. The first is the one the curation's
    // structure states; the relationship is symmetric, and the ends keep a stable order.
    internal static Relationship AlternativeImplementation(Type first, Type second, string source) =>
        new(
            new RelationshipStatement(
                RelationshipEnd.LibraryType(first),
                RelationshipKind.AlternativeTo,
                RelationshipEnd.LibraryType(second)),
            EvidenceClass.Declared,
            source);

    // A curated equivalence: two concepts are two formulations of one computation, neither derived
    // from the other. The relationship is symmetric; the ends keep the order the source states, so a
    // page reads the same every run.
    internal static Relationship EquivalentTo(Type first, Type second, string source) =>
        ConceptPair(first, RelationshipKind.EquivalentTo, second, source);

    // A curated composition: the first concept's computation uses the second's as a sub-computation,
    // so the whole is the first and the part the second.
    internal static Relationship Composes(Type whole, Type part, string source) =>
        ConceptPair(whole, RelationshipKind.Composes, part, source);

    // A curated composition scoped to one variation of the whole concept, for a concept whose
    // configurations do not all compose the same part.
    internal static Relationship Composes(Type whole, Type part, Variation variation, string source) =>
        new(
            new RelationshipStatement(
                RelationshipEnd.Concept(whole),
                RelationshipKind.Composes,
                RelationshipEnd.Concept(part)),
            EvidenceClass.Declared,
            source,
            variation);

    // A curated requirement: the first concept's computation depends on the second's law or
    // capability, which a reader meets first. The source is where the dependency is stated.
    internal static Relationship Requires(Type dependent, Type required, string source) =>
        ConceptPair(dependent, RelationshipKind.Requires, required, source);

    // A curated implementation: a library type realizes a concept. It is the one relationship a
    // concept page's implementations section can show for a concept no specialization record names,
    // and its evidence is declared - the type and the concept are both checked at compile time, the
    // claim that the type realizes the concept is the curation's. The source is the type's own file.
    internal static Relationship Implements(Type libraryType, Type concept, string source) =>
        new(
            new RelationshipStatement(
                RelationshipEnd.LibraryType(libraryType),
                RelationshipKind.Implements,
                RelationshipEnd.Concept(concept)),
            EvidenceClass.Declared,
            source);

    // A curated statement (owner, 2026-12-08): a contract - an interface of the library - states a concept in
    // code, its operations and the laws its contract suite holds implementations to. The concept is knowledge,
    // the contract is code, and this relationship is what connects them without collapsing one into the other.
    // Evidence is declared: both ends are checked at compile time, and the claim that the interface states the
    // concept is the curation's. The source is the interface's own file.
    internal static Relationship States(Type contract, Type concept, string source) =>
        Stated(RelationshipEnd.LibraryType(RequireContract(contract)), concept, source);

    // A curated statement whose contract is a Domain model, as the algebraic laws' are.
    internal static Relationship StatesDomain(Type contract, Type concept, string source) =>
        Stated(RelationshipEnd.DomainModel(RequireContract(contract)), concept, source);

    // A curated implementation whose type is a Domain model: the constraint capabilities live in
    // Domain/Mathematics/Constraints rather than a library tier, and a concept page's implementations
    // section states them the same way.
    internal static Relationship ImplementsDomain(Type domainType, Type concept, string source) =>
        new(
            new RelationshipStatement(
                RelationshipEnd.DomainModel(domainType),
                RelationshipKind.Implements,
                RelationshipEnd.Concept(concept)),
            EvidenceClass.Declared,
            source);


    private static void RequireVariation(RelationshipStatement statement, Variation? variation)
    {
        var variationQualifiesTheStatement = variation is null
            || (statement.Kind == RelationshipKind.ReducesTo && statement.To.Kind == RelationshipEndKind.Concept)
            || (statement.Kind == RelationshipKind.Composes
                && statement.From.Kind == RelationshipEndKind.Concept
                && statement.To.Kind == RelationshipEndKind.Concept);
        var strategyReductionNamesItsVariation = statement.Kind != RelationshipKind.ReducesTo
            || statement.From.Kind != RelationshipEndKind.Strategy
            || statement.To.Kind != RelationshipEndKind.Concept
            || variation is not null;

        if (!variationQualifiesTheStatement)
        {
            throw new ArgumentException(VariationOnNonQualifyingMessage, nameof(variation));
        }

        if (!strategyReductionNamesItsVariation)
        {
            throw new ArgumentException(ReductionWithoutVariationMessage, nameof(variation));
        }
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


    private static Relationship Stated(RelationshipEnd contract, Type concept, string source) =>
        new(
            new RelationshipStatement(contract, RelationshipKind.States, RelationshipEnd.Concept(concept)),
            EvidenceClass.Declared,
            source);

    // Only an interface states a contract; a class or struct implements one.
    private static Type RequireContract(Type contract)
    {
        ArgumentNullException.ThrowIfNull(contract);

        if (!contract.IsInterface)
        {
            throw new ArgumentException($"{contract.FullName} is not an interface, so it states no contract.", nameof(contract));
        }

        return contract;
    }

    private static Relationship ConceptPair(Type from, RelationshipKind kind, Type to, string source) =>
        new(
            new RelationshipStatement(
                RelationshipEnd.Concept(from),
                kind,
                RelationshipEnd.Concept(to)),
            EvidenceClass.Declared,
            source);
}
