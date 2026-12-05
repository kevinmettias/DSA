using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The state-space-optimization family's concept (ARCHITECTURE 21.4, the review's state-space
// optimization): an optimum over a space of states, stated as a recurrence - a state's result from
// its sub-states' results - and evaluated once per state by remembering what has been computed.
// The library's engine is Memoizer over IRecurrence for arbitrary states, and DenseMemoizer for the
// states a dense integer range enumerates; the cache's representation is the variation.
internal sealed record MemoizedRecurrence : Concept
{
    public override string Title => "Memoized recurrence";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.StateSpaceOptimization];

    // States are an arbitrary caller type, valued on first reach, the cache a dictionary: pays per
    // state reached, which costs nothing for the states the search never visits.
    public static Variation DictionaryStates { get; } = new()
    {
        Concept = typeof(MemoizedRecurrence),
        Title = "Dictionary states",
        Change = "states are an arbitrary caller type valued when first reached, and the cache is a dictionary keyed by state",
    };

    // States are the integers of a declared range, the cache an array indexed by state: pays for
    // every state in the range up front and then nothing per lookup but an index.
    public static Variation DenseStates { get; } = new()
    {
        Concept = typeof(MemoizedRecurrence),
        Title = "Dense states",
        Change = "states are the integers of a declared range, and the cache is an array indexed by state",
    };
}
