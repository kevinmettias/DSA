using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The candidate-dominance family's concept (ARCHITECTURE 21.4, the review's candidate dominance):
// among candidates in arrival order, one an arriving candidate dominates - no more extreme, and
// younger - can never answer a later query, so it is dropped permanently and the front of what
// remains is the extremum. The library states it as MonotonicDeque over an order witness, with
// MaxWindowOrder and MinWindowOrder as the two witnesses the set closes over, MinMaxWindow as the
// pair kept together when a window is bounded by the distance between its extrema, and ParetoFrontier
// as the partial-order form, where the frontier is a set because no single candidate dominates.
internal sealed record CandidateDominance : Concept
{
    public override string Title => "Candidate dominance";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.CandidateDominance];

    // The arriving key rules out every resident no larger: the front is the window's maximum, and
    // equal keys are represented by the newest, which stays in the window longest.
    public static Variation WindowMaximum { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Window maximum",
        Change = "an arriving key dominates every resident no larger, so the front is the window's maximum",
    };

    // The mirror order: the arriving key rules out every resident no smaller.
    public static Variation WindowMinimum { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Window minimum",
        Change = "an arriving key dominates every resident no smaller, so the front is the window's minimum",
    };

    // A window bounded by the spread between its extrema rather than by its width needs both fronts:
    // the minimum and the maximum are advanced together as the left edge steps forward.
    public static Variation PairedExtrema { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Paired extrema",
        Change = "both a maximum and a minimum front are kept together, so a window is bounded by the distance between its extrema",
    };
}
