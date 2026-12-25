using DSAExperimentation.Benchmarks.ProblemSolutions;
using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Recursion.BranchAndBound;
using DSAExperimentation.Recursion.Recurrences;
using DSAExperimentation.Relations.Graphs.ShortestPaths;
using DSAExperimentation.Transitions.Games;

namespace DSAExperimentation.Learning.Concepts;

// The state-space-optimization family's concept (ARCHITECTURE 21.4, the review's state-space
// optimization): an optimum over a space of states, stated as a recurrence - a state's result from
// its sub-states' results - and evaluated once per state by remembering what has been computed.
// The library's engines are Memoizer over IRecurrence for arbitrary states, DenseMemoizer for the
// states a dense integer range enumerates, Tabulation for the ascending explicit order with no
// recursion, and RollingTabulation for the same order keeping only the last window of results; the
// cache's representation and the evaluation order are the variations.
internal sealed record MemoizedRecurrence : Concept
{
    public override string Title => "Memoized recurrence";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.StateSpaceOptimization];

    // The adversarial-search composition (ARCHITECTURE 21.4): an alternating zero-sum game's value
    // is a recurrence over its positions, and Negamax runs that best-reply recurrence through
    // Memoizer, so each distinct position is valued once by the memoized engine.
    // StoneGameIIIBenchmarks exercises its Negamax arm.
    public static SpecializationRecord ToAdversarialSearch { get; } = new(
        RelationshipEnd.Concept(typeof(MemoizedRecurrence)),
        RelationshipEnd.Concept(typeof(AdversarialSearch)),
        new SpecializationImplementations(
            [
                RelationshipEnd.LibraryType(typeof(Memoizer)),
                RelationshipEnd.LibraryType(typeof(DenseMemoizer)),
                RelationshipEnd.LibraryType(typeof(Tabulation)),
                RelationshipEnd.LibraryType(typeof(RollingTabulation)),
            ],
            [RelationshipEnd.LibraryType(typeof(Negamax))]),
        typeof(StoneGameIIIBenchmarks),
        SpecializationKind.Composition);

    // The shortest-path alternative (ARCHITECTURE 21.4): the same optimum over a state space is
    // stated two ways - a state's result from its sub-states' results by a memoized recurrence, or
    // the least cost from a source over weighted transitions by shortest-path relaxation. ShortestWalk
    // is the recurrence asked for a path: a graph may have cycles and a recurrence may not, so its state
    // is a vertex with the edges still allowed. ShortestPathHeuristicBenchmarks measures the refined
    // engine's arms.
    public static SpecializationRecord ToShortestPathRelaxation { get; } = new(
        RelationshipEnd.Concept(typeof(MemoizedRecurrence)),
        RelationshipEnd.Concept(typeof(ShortestPathRelaxation)),
        new SpecializationImplementations(
            [
                RelationshipEnd.LibraryType(typeof(Memoizer)),
                RelationshipEnd.LibraryType(typeof(DenseMemoizer)),
                RelationshipEnd.LibraryType(typeof(Tabulation)),
                RelationshipEnd.LibraryType(typeof(RollingTabulation)),
            ],
            [
                RelationshipEnd.LibraryType(typeof(ShortestPath)),
                RelationshipEnd.LibraryType(typeof(ShortestWalk)),
            ]),
        typeof(ShortestPathHeuristicBenchmarks),
        SpecializationKind.AlternativeImplementation);

    // The branch-and-bound alternative (ARCHITECTURE 21.4): the same optimum over a finite state
    // space can be found exactly by evaluating each state's recurrence once, or by a best-bound-first
    // search with an admissible lower bound and an incumbent pruning partial states; the recurrence
    // is right for a small space, branch-and-bound for one too large to enumerate.
    // ExhaustiveSearch takes the same rules with no bound and values each state once through Memoizer,
    // so it says what the pruned search must find. EditDistanceBenchmarks exercises the recurrence side.
    public static SpecializationRecord ToBoundedOptimization { get; } = new(
        RelationshipEnd.Concept(typeof(MemoizedRecurrence)),
        RelationshipEnd.Concept(typeof(BoundedOptimization)),
        new SpecializationImplementations(
            [
                RelationshipEnd.LibraryType(typeof(Memoizer)),
                RelationshipEnd.LibraryType(typeof(DenseMemoizer)),
                RelationshipEnd.LibraryType(typeof(Tabulation)),
                RelationshipEnd.LibraryType(typeof(RollingTabulation)),
            ],
            [
                RelationshipEnd.LibraryType(typeof(BranchAndBound)),
                RelationshipEnd.LibraryType(typeof(ExhaustiveSearch)),
            ]),
        typeof(EditDistanceBenchmarks),
        SpecializationKind.AlternativeImplementation);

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

    // The states are filled in ascending order instead of being recursed from the asked-for one:
    // every state computed once with no call frame, and a dependency on a higher state reported.
    public static Variation AscendingTabulation { get; } = new()
    {
        Concept = typeof(MemoizedRecurrence),
        Title = "Ascending tabulation",
        Change = "every state of the range is filled in ascending order, so the evaluation recurses nowhere and a forward dependency is reported",
    };

    // The ascending order with only the last window of results kept: memory is the window's rather
    // than the range's, and a read that reaches outside the window is reported.
    public static Variation RollingWindow { get; } = new()
    {
        Concept = typeof(MemoizedRecurrence),
        Title = "Rolling window",
        Change = "only the last window of results is kept, so memory is the window's rather than the range's and a read outside it is reported",
    };

    // The exponent is halved while the base is squared, and the result is multiplied by the
    // current base whenever the low bit is set, giving O(log exponent) recurrence steps.
    public static Variation ExponentiationBySquaring { get; } = new()
    {
        Concept = typeof(MemoizedRecurrence),
        Title = "Exponentiation by squaring",
        Change = "the exponent is halved while the base is squared, multiplying the result on each set bit to evaluate a power in logarithmic steps",
    };

    // Exponent digits are folded left to right via result' = result^10 * base^digit, with
    // each small power computed by repeated squaring modulo the modulus.
    public static Variation DigitHornerExponentiation { get; } = new()
    {
        Concept = typeof(MemoizedRecurrence),
        Title = "Digit-Horner exponentiation",
        Change = "exponent digits fold left to right as result' = result^10 * base^digit modulo the modulus, where each small power uses squaring",
    };

    // The surviving run stays an arithmetic progression while each pass halves its length,
    // doubles the step, and conditionally shifts the head, yielding the survivor in O(log n).
    public static Variation HalvingRunShrink { get; } = new()
    {
        Concept = typeof(MemoizedRecurrence),
        Title = "Halving-run shrink",
        Change = "each elimination pass halves the surviving run's length and doubles its step while conditionally shifting the head, reducing the process to O(log n) recurrence steps",
    };
}
