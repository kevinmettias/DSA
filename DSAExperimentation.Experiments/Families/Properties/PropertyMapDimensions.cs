using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Properties;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class PropertyMapDimensions() : FamilyDimensions(typeof(PropertyMapConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("PropertyMap",
            Rung.Closed,
            "A finite key-to-value map held in one of several table or list layouts.",
            Bound(StrategyDimension.Identity, "integer keys", "integer keys"),
            Bound(StrategyDimension.Topology, "a finite key-to-value map", "finite key-to-value map"),
            Open(StrategyDimension.Storage, "the entry storage layout", "chained hash map", "BCL dictionary", "open-addressed table", "dense direct-addressed array", "sorted array", "association list"),
            NotApplicable(StrategyDimension.Balance, "a map has no tree shape to balance"),
            Open(StrategyDimension.Access, "the lookup path through the layout", "hash bucket scan", "hash lookup", "probe sequence", "direct index", "binary search", "linear scan"),
            Bound(StrategyDimension.Algebra, "key-to-value assignment", "key-to-value assignment"),
            Bound(StrategyDimension.Workspace, "key and value entries", "key and value entries"),
            Bound(StrategyDimension.Execution, "property lookup and assignment", "property lookup and assignment")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("ChainedHashMap", "PropertyMap",
            Select(StrategyDimension.Identity, "integer keys"),
            Select(StrategyDimension.Topology, "finite key-to-value map"),
            Select(StrategyDimension.Storage, "chained hash map"),
            Select(StrategyDimension.Access, "hash bucket scan"),
            Select(StrategyDimension.Algebra, "key-to-value assignment"),
            Select(StrategyDimension.Workspace, "key and value entries"),
            Select(StrategyDimension.Execution, "property lookup and assignment")),
        Configure("Dictionary", "PropertyMap",
            Select(StrategyDimension.Identity, "integer keys"),
            Select(StrategyDimension.Topology, "finite key-to-value map"),
            Select(StrategyDimension.Storage, "BCL dictionary"),
            Select(StrategyDimension.Access, "hash lookup"),
            Select(StrategyDimension.Algebra, "key-to-value assignment"),
            Select(StrategyDimension.Workspace, "key and value entries"),
            Select(StrategyDimension.Execution, "property lookup and assignment")),
        Configure("OpenAddressing", "PropertyMap",
            Select(StrategyDimension.Identity, "integer keys"),
            Select(StrategyDimension.Topology, "finite key-to-value map"),
            Select(StrategyDimension.Storage, "open-addressed table"),
            Select(StrategyDimension.Access, "probe sequence"),
            Select(StrategyDimension.Algebra, "key-to-value assignment"),
            Select(StrategyDimension.Workspace, "key and value entries"),
            Select(StrategyDimension.Execution, "property lookup and assignment")),
        Configure("DirectAddressing", "PropertyMap",
            Select(StrategyDimension.Identity, "integer keys"),
            Select(StrategyDimension.Topology, "finite key-to-value map"),
            Select(StrategyDimension.Storage, "dense direct-addressed array"),
            Select(StrategyDimension.Access, "direct index"),
            Select(StrategyDimension.Algebra, "key-to-value assignment"),
            Select(StrategyDimension.Workspace, "key and value entries"),
            Select(StrategyDimension.Execution, "property lookup and assignment")),
        Configure("SortedArray", "PropertyMap",
            Select(StrategyDimension.Identity, "integer keys"),
            Select(StrategyDimension.Topology, "finite key-to-value map"),
            Select(StrategyDimension.Storage, "sorted array"),
            Select(StrategyDimension.Access, "binary search"),
            Select(StrategyDimension.Algebra, "key-to-value assignment"),
            Select(StrategyDimension.Workspace, "key and value entries"),
            Select(StrategyDimension.Execution, "property lookup and assignment")),
        Configure("Association", "PropertyMap",
            Select(StrategyDimension.Identity, "integer keys"),
            Select(StrategyDimension.Topology, "finite key-to-value map"),
            Select(StrategyDimension.Storage, "association list"),
            Select(StrategyDimension.Access, "linear scan"),
            Select(StrategyDimension.Algebra, "key-to-value assignment"),
            Select(StrategyDimension.Workspace, "key and value entries"),
            Select(StrategyDimension.Execution, "property lookup and assignment")),
    ];
}
