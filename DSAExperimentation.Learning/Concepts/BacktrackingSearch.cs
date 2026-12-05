using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The constraint-satisfaction family's general concept (ARCHITECTURE 21.4, the review's constraint
// satisfaction): exploring assignments by extension - take a partial assignment, offer the choices
// that keep it legal, choose one, explore, and unchoose it before trying the next - over one shared
// mutable state. The library's primitive is Backtrack: choose, explore and unchoose over a class
// state, with the recursion's unwinding supplying the undo point that an explicit worklist cannot.
internal sealed record BacktrackingSearch : Concept
{
    public override string Title => "Backtracking search";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.ConstraintSatisfaction];

    // The search stops at the first solution the caller accepts: the callback's true return is the
    // stop signal, which is what the Try-prefixed entry point is for.
    public static Variation FirstSolution { get; } = new()
    {
        Concept = typeof(BacktrackingSearch),
        Title = "First solution",
        Change = "a solution the callback accepts stops the search, so only the first one accepted is reported",
    };

    // The search runs every path and reports each solution: the counting and enumeration shape,
    // whose callback never signals a stop.
    public static Variation EverySolution { get; } = new()
    {
        Concept = typeof(BacktrackingSearch),
        Title = "Every solution",
        Change = "every path is explored and each solution reported, which is the counting and enumeration shape",
    };
}
