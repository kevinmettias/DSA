namespace DSAExperimentation.Learning.Model;

// A concept the repository teaches (ARCHITECTURE 21.4): a sealed type deriving from this one, its
// identity the type itself, so a relationship names it with typeof. It carries the title a page
// shows and the families it belongs to; its variations are static Variation properties declared on
// the concept type and found by ConceptSet, never listed by hand. The hierarchy is records because a
// concept is data and nothing else - the type is the identity, not the instance.
internal abstract record Concept
{
    public abstract string Title { get; }

    public abstract IReadOnlyList<ConceptFamily> Families { get; }
}
