using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// Randomized sampling: one of the direct computations recorded beside the core concept families.
internal sealed record RandomizedSampling : Concept
{
    public override string Title => "Randomized sampling";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.NumericAndRandomizedComputation];

    public static Variation BlacklistRemapSampling { get; } = new()
    {
        Concept = typeof(RandomizedSampling),
        Title = "Blacklist remap sampling",
        Change = "blacklisted values are remapped above the allowed prefix so uniform draws from the reduced range avoid them, or rejection retries bad draws",
    };

    public static Variation CircleRejectionSampling { get; } = new()
    {
        Concept = typeof(RandomizedSampling),
        Title = "Circle rejection sampling",
        Change = "points are drawn uniformly from the enclosing square and rejected until one falls inside the circle, or sampled directly by polar angle",
    };

    public static Variation FisherYatesShuffle { get; } = new()
    {
        Concept = typeof(RandomizedSampling),
        Title = "Fisher-Yates shuffle",
        Change = "each position swaps with a uniformly chosen remaining position, producing every permutation with equal probability",
    };

    public static Variation RejectionSamplingUniform { get; } = new()
    {
        Concept = typeof(RandomizedSampling),
        Title = "Rejection-sampling uniform range",
        Change = "independent uniform draws are mapped into a target range and rejected when they fall in an incomplete rejection region",
    };

    public static Variation ReservoirSamplingPick { get; } = new()
    {
        Concept = typeof(RandomizedSampling),
        Title = "Reservoir sampling pick",
        Change = "a single pass keeps a candidate with probability one over the number of qualifying elements seen so far",
    };

    public static Variation SwapRemoveGridFlip { get; } = new()
    {
        Concept = typeof(RandomizedSampling),
        Title = "Swap-remove grid flip",
        Change = "unchosen cells are tracked in an index array with swap-remove so each random flip chooses a uniform remaining cell",
    };
}
