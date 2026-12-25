using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.GameSearch;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class BitboardGameContractsDimensions() : FamilyDimensions(typeof(BitboardGameContractsConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("BitboardGame",
            Rung.Closed,
            "A bitboard game stores board occupancy in masks and detects victory by mask operations.",
            Bound(StrategyDimension.Identity, "positions are board bits", "bitboard position"),
            Bound(StrategyDimension.Topology, "the board is a rectangular grid", "rectangular board grid"),
            Open(StrategyDimension.Storage, "the board occupies a 64-bit or 256-bit mask", "64-bit board mask", "256-bit board mask"),
            NotApplicable(StrategyDimension.Balance, "board occupancy has no shape to balance"),
            Bound(StrategyDimension.Access, "cells are read and written through bit shifts and masks", "bit shifts and masks"),
            Open(StrategyDimension.Algebra, "the victory rule is free placement or k-or-more line shifts", "free placement victory rule", "k-or-more line victory rule"),
            Bound(StrategyDimension.Workspace, "masks live in machine words", "bit masks in words"),
            Bound(StrategyDimension.Execution, "place and check victory through mask operations", "mask placement and line shifts")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("FreePlacement", "BitboardGame",
            Select(StrategyDimension.Identity, "bitboard position"),
            Select(StrategyDimension.Topology, "rectangular board grid"),
            Select(StrategyDimension.Storage, "64-bit board mask"),
            Select(StrategyDimension.Access, "bit shifts and masks"),
            Select(StrategyDimension.Algebra, "free placement victory rule"),
            Select(StrategyDimension.Workspace, "bit masks in words"),
            Select(StrategyDimension.Execution, "mask placement and line shifts")),
        Configure("InARow", "BitboardGame",
            Select(StrategyDimension.Identity, "bitboard position"),
            Select(StrategyDimension.Topology, "rectangular board grid"),
            Select(StrategyDimension.Storage, "256-bit board mask"),
            Select(StrategyDimension.Access, "bit shifts and masks"),
            Select(StrategyDimension.Algebra, "k-or-more line victory rule"),
            Select(StrategyDimension.Workspace, "bit masks in words"),
            Select(StrategyDimension.Execution, "mask placement and line shifts")),
    ];
}
