using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The constraint-satisfaction family's rule concept (ARCHITECTURE 21.4, the review's Domain passage):
// a rule over a run of values - no two equal, or no value more often than a limit - stated once over
// the element's own equality and checked by a strategy chosen per workload. The library states the
// two rules as IAllDifferent and IMaximumMultiplicity, and each strategy as a struct witness whose
// own law - equality alone, an ordering consistent with it, or a hash consistent with it - is the
// strategy's requirement, never the rule's.
internal sealed record ConstraintRule : Concept
{
    public override string Title => "Constraint rule";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.ConstraintSatisfaction];

    // Compare every pair of values: the rule's equality alone, no allocation, quadratic work - what
    // a short run should pay.
    public static Variation PairwiseChecking { get; } = new()
    {
        Concept = typeof(ConstraintRule),
        Title = "Pairwise checking",
        Change = "every pair of values is compared under the element's equality, with no order or hash needed",
    };

    // Sort a copy and compare neighbours: an ordering consistent with equality, one array and a
    // sort's comparisons - what a long run with a useful order should pay.
    public static Variation SortedChecking { get; } = new()
    {
        Concept = typeof(ConstraintRule),
        Title = "Sorted checking",
        Change = "a copy is sorted and each value compared with its neighbour, which needs an ordering consistent with the element's equality",
    };

    // Count each value in a hash table: a hash consistent with equality, no order, expected linear
    // work - what a long run without a useful order should pay.
    public static Variation HashedChecking { get; } = new()
    {
        Concept = typeof(ConstraintRule),
        Title = "Hashed checking",
        Change = "each value is counted in a hash table, which needs a hash consistent with the element's equality and no ordering",
    };
}
