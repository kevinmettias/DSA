namespace DSAExperimentation.Learning.Model;

// The implementations on each side of a specialization record (ARCHITECTURE 21.4): the libraries or
// strategies that realize the From concept and those that realize the To concept, each a library type
// or a strategy end. The two sides travel together, so a record's constructor states them as one
// group rather than four unrelated parameters.
internal sealed record SpecializationImplementations
{
    private const string ImplementationEndMessage =
        "A specialization record's implementations are library types or strategies.";

    private const string NoImplementationMessage =
        "A specialization record names an implementation on each side.";

    public IReadOnlyList<RelationshipEnd> From { get; }

    public IReadOnlyList<RelationshipEnd> To { get; }

    public SpecializationImplementations(
        IReadOnlyList<RelationshipEnd> from,
        IReadOnlyList<RelationshipEnd> to)
    {
        From = RequireImplementations(from, nameof(from));
        To = RequireImplementations(to, nameof(to));
    }

    private static IReadOnlyList<RelationshipEnd> RequireImplementations(
        IReadOnlyList<RelationshipEnd> implementations,
        string parameter)
    {
        ArgumentNullException.ThrowIfNull(implementations);

        if (implementations.Count == 0)
        {
            throw new ArgumentException(NoImplementationMessage, parameter);
        }

        if (implementations.Any(end => end.Kind is not (RelationshipEndKind.LibraryType or RelationshipEndKind.Strategy)))
        {
            throw new ArgumentException(ImplementationEndMessage, parameter);
        }

        return implementations.ToArray();
    }
}
