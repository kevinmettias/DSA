using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.GameSearch;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class BitboardGameDimensions() : FamilyDimensions(typeof(BitboardGameConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("BitboardGame",
            Rung.Closed,
            "Alpha-beta over a bitboard game selected by board form, storage width and victory rule.",
            Bound(StrategyDimension.Identity, "board positions are bitboard masks", "bitboard position"),
            Bound(StrategyDimension.Topology, "a rectangular board grid", "rectangular board grid"),
            Open(StrategyDimension.Storage, "board width selects the mask storage", "64-bit board mask", "256-bit board mask"),
            NotApplicable(StrategyDimension.Balance, "a board game has no tree shape to balance"),
            Bound(StrategyDimension.Access, "moves and lines are bit shifts and masks", "bit shifts and masks"),
            Open(StrategyDimension.Algebra, "the victory rule shapes the game", "free placement victory rule", "k-or-more line victory rule"),
            Bound(StrategyDimension.Workspace, "positions are held as bit masks in words", "bit masks in words"),
            Bound(StrategyDimension.Execution, "mask placement and line shifts", "mask placement and line shifts")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("SetMasks", "BitboardGame",
            Select(StrategyDimension.Identity, "bitboard position"),
            Select(StrategyDimension.Topology, "rectangular board grid"),
            Select(StrategyDimension.Storage, "64-bit board mask"),
            Select(StrategyDimension.Access, "bit shifts and masks"),
            Select(StrategyDimension.Algebra, "free placement victory rule"),
            Select(StrategyDimension.Workspace, "bit masks in words"),
            Select(StrategyDimension.Execution, "mask placement and line shifts")),
        Configure("Shifts", "BitboardGame",
            Select(StrategyDimension.Identity, "bitboard position"),
            Select(StrategyDimension.Topology, "rectangular board grid"),
            Select(StrategyDimension.Storage, "256-bit board mask"),
            Select(StrategyDimension.Access, "bit shifts and masks"),
            Select(StrategyDimension.Algebra, "k-or-more line victory rule"),
            Select(StrategyDimension.Workspace, "bit masks in words"),
            Select(StrategyDimension.Execution, "mask placement and line shifts")),
    ];
}
