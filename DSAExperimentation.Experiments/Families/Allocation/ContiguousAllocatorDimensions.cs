using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Allocation;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class ContiguousAllocatorDimensions() : FamilyDimensions(typeof(ContiguousAllocatorConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("ContiguousAllocator",
            Rung.Closed,
            "Contiguous identity allocation by first fit or best fit over a free list, cell flags or a size index.",
            Bound(StrategyDimension.Identity, "contiguous identities", "contiguous identities"),
            Bound(StrategyDimension.Topology, "a linear address space", "linear address space"),
            Open(StrategyDimension.Storage, "the free-space storage", "free-list first fit", "cell flags", "free-list best fit", "size-indexed free runs"),
            NotApplicable(StrategyDimension.Balance, "the address space is linear and never balanced"),
            Open(StrategyDimension.Access, "the run-selection scan", "first-fit scan", "cell flag scan", "best-fit scan", "size-indexed lookup"),
            Bound(StrategyDimension.Algebra, "free-run merging", "free-run merging"),
            Open(StrategyDimension.Workspace, "the allocator's free-space structure", "free list", "cell flags", "size-indexed order-statistic treap", "size-indexed sorted array"),
            Bound(StrategyDimension.Execution, "allocate and free", "allocate and free")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("FirstFit", "ContiguousAllocator",
            Select(StrategyDimension.Identity, "contiguous identities"),
            Select(StrategyDimension.Topology, "linear address space"),
            Select(StrategyDimension.Storage, "free-list first fit"),
            Select(StrategyDimension.Access, "first-fit scan"),
            Select(StrategyDimension.Algebra, "free-run merging"),
            Select(StrategyDimension.Workspace, "free list"),
            Select(StrategyDimension.Execution, "allocate and free")),
        Configure("CellScan", "ContiguousAllocator",
            Select(StrategyDimension.Identity, "contiguous identities"),
            Select(StrategyDimension.Topology, "linear address space"),
            Select(StrategyDimension.Storage, "cell flags"),
            Select(StrategyDimension.Access, "cell flag scan"),
            Select(StrategyDimension.Algebra, "free-run merging"),
            Select(StrategyDimension.Workspace, "cell flags"),
            Select(StrategyDimension.Execution, "allocate and free")),
        Configure("BestFit", "ContiguousAllocator",
            Select(StrategyDimension.Identity, "contiguous identities"),
            Select(StrategyDimension.Topology, "linear address space"),
            Select(StrategyDimension.Storage, "free-list best fit"),
            Select(StrategyDimension.Access, "best-fit scan"),
            Select(StrategyDimension.Algebra, "free-run merging"),
            Select(StrategyDimension.Workspace, "free list"),
            Select(StrategyDimension.Execution, "allocate and free")),
        Configure("SizeIndexedInTreap", "ContiguousAllocator",
            Select(StrategyDimension.Identity, "contiguous identities"),
            Select(StrategyDimension.Topology, "linear address space"),
            Select(StrategyDimension.Storage, "size-indexed free runs"),
            Select(StrategyDimension.Access, "size-indexed lookup"),
            Select(StrategyDimension.Algebra, "free-run merging"),
            Select(StrategyDimension.Workspace, "size-indexed order-statistic treap"),
            Select(StrategyDimension.Execution, "allocate and free")),
        Configure("SizeIndexedInSortedArray", "ContiguousAllocator",
            Select(StrategyDimension.Identity, "contiguous identities"),
            Select(StrategyDimension.Topology, "linear address space"),
            Select(StrategyDimension.Storage, "size-indexed free runs"),
            Select(StrategyDimension.Access, "size-indexed lookup"),
            Select(StrategyDimension.Algebra, "free-run merging"),
            Select(StrategyDimension.Workspace, "size-indexed sorted array"),
            Select(StrategyDimension.Execution, "allocate and free")),
    ];
}
