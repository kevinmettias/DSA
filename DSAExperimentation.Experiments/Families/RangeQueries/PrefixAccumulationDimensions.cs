using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.RangeQueries;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class PrefixAccumulationDimensions() : FamilyDimensions(typeof(PrefixAccumulationConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("Scan",
            Rung.ProblemMinimal,
            "A fixed-length sequence's range is scanned from a plain array on each query.",
            Bound(StrategyDimension.Identity, "integer values", "integer values"),
            Bound(StrategyDimension.Topology, "a fixed-length sequence", "fixed-length sequence"),
            Bound(StrategyDimension.Storage, "a plain array holds the values", "plain array"),
            NotApplicable(StrategyDimension.Balance, "a sequence has no tree shape to balance"),
            Bound(StrategyDimension.Access, "the range is read by scanning the array", "range scan"),
            Bound(StrategyDimension.Algebra, "addition combines the range", "addition"),
            Eliminated(StrategyDimension.Workspace, "no partials are stored: each query scans the range"),
            Bound(StrategyDimension.Execution, "scan the range on each query", "scan range on each query")),
        Template("PrefixAccumulation",
            Rung.Closed,
            "A fixed-length sequence's range is answered from stored prefix totals or low-bit blocks under addition.",
            Bound(StrategyDimension.Identity, "integer values", "integer values"),
            Bound(StrategyDimension.Topology, "a fixed-length sequence", "fixed-length sequence"),
            Open(StrategyDimension.Storage, "the partials are stored as prefix totals or low-bit blocks", "prefix totals array", "low-bit blocks", "dedicated sum low-bit blocks"),
            NotApplicable(StrategyDimension.Balance, "a sequence has no tree shape to balance"),
            Open(StrategyDimension.Access, "a range is read by prefix difference or low-bit block walks", "difference of prefix totals", "low-bit block walks", "hand-written low-bit loops"),
            Bound(StrategyDimension.Algebra, "addition combines the range", "addition"),
            Open(StrategyDimension.Workspace, "the stored partials", "prefix totals array", "low-bit blocks", "low-bit slots"),
            Open(StrategyDimension.Execution, "the query procedure", "subtract prefix totals", "low-bit block walks", "hand-written low-bit loops")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("Scan", "Scan",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Topology, "fixed-length sequence"),
            Select(StrategyDimension.Storage, "plain array"),
            Select(StrategyDimension.Access, "range scan"),
            Select(StrategyDimension.Algebra, "addition"),
            Select(StrategyDimension.Execution, "scan range on each query")),
        Configure("PrefixSums", "PrefixAccumulation",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Topology, "fixed-length sequence"),
            Select(StrategyDimension.Storage, "prefix totals array"),
            Select(StrategyDimension.Access, "difference of prefix totals"),
            Select(StrategyDimension.Algebra, "addition"),
            Select(StrategyDimension.Workspace, "prefix totals array"),
            Select(StrategyDimension.Execution, "subtract prefix totals")),
        Configure("Fenwick", "PrefixAccumulation",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Topology, "fixed-length sequence"),
            Select(StrategyDimension.Storage, "low-bit blocks"),
            Select(StrategyDimension.Access, "low-bit block walks"),
            Select(StrategyDimension.Algebra, "addition"),
            Select(StrategyDimension.Workspace, "low-bit blocks"),
            Select(StrategyDimension.Execution, "low-bit block walks")),
        Configure("SumFenwick", "PrefixAccumulation",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Topology, "fixed-length sequence"),
            Select(StrategyDimension.Storage, "dedicated sum low-bit blocks"),
            Select(StrategyDimension.Access, "hand-written low-bit loops"),
            Select(StrategyDimension.Algebra, "addition"),
            Select(StrategyDimension.Workspace, "low-bit slots"),
            Select(StrategyDimension.Execution, "hand-written low-bit loops")),
    ];
}
