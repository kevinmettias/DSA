using DSAExperimentation.Benchmarks.ProblemSolutions;
using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Transitions.Games;

namespace DSAExperimentation.Learning.Concepts;

// The adversarial-search family's general concept (ARCHITECTURE 21.4, the review's adversarial
// search): valuing a position of a two-player alternating game as the most the mover can force,
// by one recursion that maximizes over the mover's moves and negates the opponent's result - so both
// players share the loop because every value is the mover's. The library states it as Negamax over
// Memoizer, AlphaBeta with a depth limit and a static evaluation, and the contracts the search reads:
// IAlternatingGame, IStaticEvaluation, IMoveOrdering, ICutoffRule and a transposition table.
internal sealed record AdversarialSearch : Concept
{
    public override string Title => "Adversarial search";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.AdversarialSearch];

    // The solved-game refinement (ARCHITECTURE 21.4): a finite, fully enumerated game graph is valued
    // backward from the positions the rules decide, giving every position's outcome and best-play
    // length before play begins and classifying cycles as draws. Negamax and AlphaBeta are the forward
    // search's implementations; RetrogradeAnalysis is the refined engine, and
    // RetrogradeAnalysisBenchmarks is its evidence. IterativeDeepening is the way from one to the
    // other: Negamax under a growing move limit, which RetrogradeAnalysis is checked against.
    public static SpecializationRecord ToRetrogradeAnalysis { get; } = new(
        RelationshipEnd.Concept(typeof(AdversarialSearch)),
        RelationshipEnd.Concept(typeof(DSAExperimentation.Learning.Concepts.RetrogradeAnalysis)),
        new SpecializationImplementations(
            [
                RelationshipEnd.LibraryType(typeof(Negamax)),
                RelationshipEnd.LibraryType(typeof(AlphaBeta)),
            ],
            [
                RelationshipEnd.LibraryType(typeof(DSAExperimentation.Transitions.Games.RetrogradeAnalysis)),
                RelationshipEnd.LibraryType(typeof(IterativeDeepening)),
            ]),
        typeof(RetrogradeAnalysisBenchmarks),
        SpecializationKind.Refinement);

    // The impartial-game refinement (ARCHITECTURE 21.4): both players share their moves and normal play
    // decides the winner, so a position's value is its Grundy number - the minimum excludant of its
    // options' numbers - whose zero test is the win/loss verdict and whose exclusive or composes
    // independent games. Negamax and AlphaBeta remain the general side; SpragueGrundy is the refined
    // engine and NimGameBenchmarks exercises its arm.
    public static SpecializationRecord ToImpartialGameValue { get; } = new(
        RelationshipEnd.Concept(typeof(AdversarialSearch)),
        RelationshipEnd.Concept(typeof(ImpartialGameValue)),
        new SpecializationImplementations(
            [
                RelationshipEnd.LibraryType(typeof(Negamax)),
                RelationshipEnd.LibraryType(typeof(AlphaBeta)),
            ],
            [RelationshipEnd.LibraryType(typeof(SpragueGrundy))]),
        typeof(NimGameBenchmarks),
        SpecializationKind.Refinement);

    // Values terminal positions by the rules alone, memoizing every position so a position reached
    // by two move orders is valued once: exact, and bounded by the game's position count.
    public static Variation ExhaustiveValue { get; } = new()
    {
        Concept = typeof(AdversarialSearch),
        Title = "Exhaustive value",
        Change = "terminal positions alone are valued by the rules, and each position is memoized so it is valued once",
    };

    // Searches to a fixed depth and replaces the value at the limit with a static evaluation, the
    // search a game too large to value every position needs.
    public static Variation DepthLimitedEvaluation { get; } = new()
    {
        Concept = typeof(AdversarialSearch),
        Title = "Depth-limited evaluation",
        Change = "the search stops at a fixed depth and a static evaluation stands in for the value at the limit",
    };

    // Tracks the window a position's value must lie in and skips every move whose result cannot
    // leave it: the same value from fewer positions, when the moves are tried best first.
    public static Variation WindowPruning { get; } = new()
    {
        Concept = typeof(AdversarialSearch),
        Title = "Window pruning",
        Change = "a value's window prunes every remaining move whose result cannot change the answer",
    };

    // Each player's moves are independent of the other's pieces, so counting how many moves
    // each player can ever make decides the winner when the starting player runs out first.
    public static Variation MoveBudgetComparison { get; } = new()
    {
        Concept = typeof(AdversarialSearch),
        Title = "Move-budget comparison",
        Change = "each player's possible moves depend only on their own pieces, so comparing the two move budgets decides the alternating game",
    };

    // A hidden state answers queries with a similarity score; each reply eliminates every
    // candidate inconsistent with its score against the guess, shrinking the candidate pool.
    public static Variation CandidatePoolElimination { get; } = new()
    {
        Concept = typeof(AdversarialSearch),
        Title = "Candidate-pool elimination",
        Change = "each query reply eliminates every candidate whose score against the guess differs, shrinking the consistent pool until the hidden state is identified",
    };

    // Items are sorted by their combined value to both players, then claimed alternately;
    // taking the largest swing first is optimal for both and collapses the game to a scan.
    public static Variation SortedTurnGreedy { get; } = new()
    {
        Concept = typeof(AdversarialSearch),
        Title = "Sorted-turn greedy",
        Change = "items are sorted by the combined value their owner would gain and their opponent would be denied, then claimed alternately in that order",
    };

    // Every turn consumes a fixed resource combination, so the total number of affordable turns
    // is fixed by the piles and the winner follows from turn parity alone.
    public static Variation DeterministicTurnParity { get; } = new()
    {
        Concept = typeof(AdversarialSearch),
        Title = "Deterministic turn parity",
        Change = "each turn consumes a fixed combination of resources, so the affordable turn count is fixed and its parity decides the winner",
    };

    // Friends stand in a circle while a counting step rotates the queue past counted friends
    // and removes the landing friend until one survivor remains.
    public static Variation CircleCountingElimination { get; } = new()
    {
        Concept = typeof(AdversarialSearch),
        Title = "Circle counting elimination",
        Change = "friends in a circle rotate a queue past counted members and remove the landing friend repeatedly until one survivor remains",
    };

    // Alternating moves update running row, column, and diagonal tallies; a line is won the
    // moment one tally reaches the board size in a player's favor.
    public static Variation LineTallyReplay { get; } = new()
    {
        Concept = typeof(AdversarialSearch),
        Title = "Line-tally replay",
        Change = "alternating moves update running line tallies, and a line is won the moment one tally reaches the board size in a player's favor",
    };
}
