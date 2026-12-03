namespace DSAExperimentation.Benchmarks.Catalog;

// The benchmark tier's own workload limit for one generated comparison (ARCHITECTURE 17.7, 17.13): the
// cases a solution's arms are timed over, applied after every strategy's own reach (LeetCodeReachAttribute)
// and kept apart from it, since which cases a comparison times is a measurement decision. It is applied at
// assembly level in CatalogComparisons.cs, beside every other per-comparison decision, and the generator
// reads it to choose CatalogColumns.ForComparison; at most one per solution.
[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true, Inherited = false)]
internal sealed class CatalogComparisonReachAttribute(Type solution, Type reach) : Attribute
{
    // The solution whose generated comparison the reach limits, named by typeof so a rename breaks the build.
    public Type Solution { get; } = solution;

    // The type whose IsWithin takes the strategy's inputs, as EliminationGameReach does.
    public Type Reach { get; } = reach;
}
