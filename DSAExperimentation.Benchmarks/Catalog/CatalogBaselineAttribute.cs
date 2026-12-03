namespace DSAExperimentation.Benchmarks.Catalog;

// The baseline of one generated catalog comparison (ARCHITECTURE 17.7, 17.13, 21.5): the strategy whose
// time the class's other arms are reported against. A baseline belongs to a comparison, not to a strategy,
// and its identity does not depend on the order the strategies are declared in, so a comparison names it
// here rather than the generator deriving it from declaration order. The strategy is named with
// nameof(<solution>.<strategy>), never a string literal, so a rename breaks the build. The entries are
// applied at assembly level in CatalogComparisons.cs; the generator reads them, and a comparison of two or
// more arms with no entry, or an entry naming no arm, is a build error beside DSACAT001.
[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true, Inherited = false)]
internal sealed class CatalogBaselineAttribute(Type solution, string strategy) : Attribute
{
    // The solution whose generated comparison the baseline belongs to, named by typeof.
    public Type Solution { get; } = solution;

    // The strategy the comparison reports its other arms against, named by nameof.
    public string Strategy { get; } = strategy;
}
