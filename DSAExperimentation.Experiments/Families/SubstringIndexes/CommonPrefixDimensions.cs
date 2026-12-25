using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.SubstringIndexes;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class CommonPrefixDimensions() : FamilyDimensions(typeof(CommonPrefixConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("LongestCommonPrefixQueries",
            Rung.StaticallyComposed,
            "Builds the suffix array and answers common-prefix queries through a range-minimum structure over adjacent lcp values.",
            Bound(StrategyDimension.Identity, "text positions are the suffix identities", "fixed text positions"),
            Bound(StrategyDimension.Topology, "the suffix array and its adjacent common-prefix array answer queries", "suffix array with lcp table"),
            Open(StrategyDimension.Storage, "the range-minimum structure can be a recursive segment tree, bottom-up tree or sparse table", "segment tree", "bottom-up segment tree", "sparse table"),
            NotApplicable(StrategyDimension.Balance, "the lcp range structure's shape is fixed by index arithmetic; no balancing policy"),
            Bound(StrategyDimension.Access, "a query reads the range between two suffixes", "suffix range between two suffixes"),
            Bound(StrategyDimension.Algebra, "range minimum over the lcp array gives the common prefix", "range minimum over adjacent lcp"),
            Bound(StrategyDimension.Workspace, "the backing range-minimum structure holds the storage", "backing range-minimum structure"),
            Bound(StrategyDimension.Execution, "find each suffix then query the range minimum", "suffix array search then range-minimum query")),
        Template("HashedCommonPrefix",
            Rung.Closed,
            "Rolling prefix hashes answer common-prefix lengths by binary search on hash equality.",
            Bound(StrategyDimension.Identity, "text positions are the suffix identities", "fixed text positions"),
            NotApplicable(StrategyDimension.Topology, "rolling hashes answer over text positions; no index shape"),
            Bound(StrategyDimension.Storage, "rolling prefix hash arrays hold the text hashes", "prefix hash arrays"),
            NotApplicable(StrategyDimension.Balance, "rolling hashes keep no shape to balance"),
            Bound(StrategyDimension.Access, "a query checks hash equality of a prefix window", "hash equality of a prefix window"),
            Bound(StrategyDimension.Algebra, "polynomial hash equality compares substrings", "polynomial hash equality"),
            Bound(StrategyDimension.Workspace, "the prefix hash arrays are the storage", "prefix hash arrays"),
            Bound(StrategyDimension.Execution, "binary search on hash equality", "binary search on hash equality")),
        Template("DirectCommonPrefix",
            Rung.ProblemMinimal,
            "Compares the two text positions character by character.",
            Bound(StrategyDimension.Identity, "text positions are the suffix identities", "fixed text positions"),
            NotApplicable(StrategyDimension.Topology, "direct comparison has no index shape"),
            Bound(StrategyDimension.Storage, "the input text is read in place", "input text"),
            NotApplicable(StrategyDimension.Balance, "direct comparison keeps no structure to balance"),
            Bound(StrategyDimension.Access, "a query compares characters directly", "compare characters directly"),
            Bound(StrategyDimension.Algebra, "character equality ends the common prefix", "character equality"),
            Eliminated(StrategyDimension.Workspace, "no auxiliary storage: characters are compared in place"),
            Bound(StrategyDimension.Execution, "scan characters until the first mismatch", "direct character scan")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("SuffixArrayOverSegmentTree", "LongestCommonPrefixQueries",
            Select(StrategyDimension.Identity, "fixed text positions"),
            Select(StrategyDimension.Topology, "suffix array with lcp table"),
            Select(StrategyDimension.Storage, "segment tree"),
            Select(StrategyDimension.Access, "suffix range between two suffixes"),
            Select(StrategyDimension.Algebra, "range minimum over adjacent lcp"),
            Select(StrategyDimension.Workspace, "backing range-minimum structure"),
            Select(StrategyDimension.Execution, "suffix array search then range-minimum query")),
        Configure("SuffixArrayOverBottomUpTree", "LongestCommonPrefixQueries",
            Select(StrategyDimension.Identity, "fixed text positions"),
            Select(StrategyDimension.Topology, "suffix array with lcp table"),
            Select(StrategyDimension.Storage, "bottom-up segment tree"),
            Select(StrategyDimension.Access, "suffix range between two suffixes"),
            Select(StrategyDimension.Algebra, "range minimum over adjacent lcp"),
            Select(StrategyDimension.Workspace, "backing range-minimum structure"),
            Select(StrategyDimension.Execution, "suffix array search then range-minimum query")),
        Configure("SuffixArrayOverSparseTable", "LongestCommonPrefixQueries",
            Select(StrategyDimension.Identity, "fixed text positions"),
            Select(StrategyDimension.Topology, "suffix array with lcp table"),
            Select(StrategyDimension.Storage, "sparse table"),
            Select(StrategyDimension.Access, "suffix range between two suffixes"),
            Select(StrategyDimension.Algebra, "range minimum over adjacent lcp"),
            Select(StrategyDimension.Workspace, "backing range-minimum structure"),
            Select(StrategyDimension.Execution, "suffix array search then range-minimum query")),
        Configure("Hashed", "HashedCommonPrefix",
            Select(StrategyDimension.Identity, "fixed text positions"),
            Select(StrategyDimension.Storage, "prefix hash arrays"),
            Select(StrategyDimension.Access, "hash equality of a prefix window"),
            Select(StrategyDimension.Algebra, "polynomial hash equality"),
            Select(StrategyDimension.Workspace, "prefix hash arrays"),
            Select(StrategyDimension.Execution, "binary search on hash equality")),
        Configure("Direct", "DirectCommonPrefix",
            Select(StrategyDimension.Identity, "fixed text positions"),
            Select(StrategyDimension.Storage, "input text"),
            Select(StrategyDimension.Access, "compare characters directly"),
            Select(StrategyDimension.Algebra, "character equality"),
            Select(StrategyDimension.Execution, "direct character scan")),
    ];
}
