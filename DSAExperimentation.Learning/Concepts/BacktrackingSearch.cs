using DSAExperimentation.Benchmarks.ProblemSolutions;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Recursion.Backtracking;
using DSAExperimentation.Relations.Constraints.ExactCovers;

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

    // The cover-matrix refinement (ARCHITECTURE 21.4): the constraints become a 0/1 matrix whose
    // primary columns are met exactly once and secondary columns at most once, and Knuth's Algorithm X
    // over dancing links chooses rows from the sparsest uncovered primary column, compiling the legal
    // choice and its undo into cover-and-restore. Backtrack is the general primitive; AlgorithmX is
    // the refined engine over ExactCover's problem model, and SudokuSolverBenchmarks exercises its
    // ExactCover arm. CoverBacktracking is Backtrack given the same problems: it makes the choices
    // Algorithm X makes, in the same order, without its links.
    public static SpecializationRecord ToExactCoverSearch { get; } = new(
        RelationshipEnd.Concept(typeof(BacktrackingSearch)),
        RelationshipEnd.Concept(typeof(ExactCoverSearch)),
        new SpecializationImplementations(
            [RelationshipEnd.LibraryType(typeof(Backtrack))],
            [
                RelationshipEnd.LibraryType(typeof(AlgorithmX)),
                RelationshipEnd.LibraryType(typeof(CoverBacktracking)),
            ]),
        typeof(SudokuSolverBenchmarks),
        SpecializationKind.Refinement);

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

    // Every subset of a fixed small mask is visited once by descending the submask identity
    // (subset - 1) & mask, so each choice of included elements is examined exactly once.
    public static Variation SubmaskEnumeration { get; } = new()
    {
        Concept = typeof(BacktrackingSearch),
        Title = "Submask enumeration",
        Change = "every subset of a fixed small mask is visited once by the descending identity (subset - 1) & mask instead of a recursive choose-and-unchoose walk",
    };

    // Fixed-size combinations are enumerated by nested ascending-index loops (or recursive
    // digit choices), examining each candidate selection exactly once.
    public static Variation NestedCombinationEnumeration { get; } = new()
    {
        Concept = typeof(BacktrackingSearch),
        Title = "Nested combination enumeration",
        Change = "fixed-size combinations or digit strings are enumerated directly by nested choices in ascending order, visiting every candidate selection once",
    };
}
