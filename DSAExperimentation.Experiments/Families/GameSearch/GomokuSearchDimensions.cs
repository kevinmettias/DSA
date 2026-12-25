using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.GameSearch;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class GomokuSearchDimensions() : FamilyDimensions(typeof(GomokuSearchConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("GomokuSearch",
            Rung.Closed,
            "A forced-win search over a Gomoku board through a chosen move order, evaluation and execution.",
            Bound(StrategyDimension.Identity, "positions are 256-bit board masks", "bitboard position"),
            Bound(StrategyDimension.Topology, "a Gomoku board grid", "Gomoku board grid"),
            Bound(StrategyDimension.Storage, "256-bit board and line masks", "256-bit board mask"),
            Open(StrategyDimension.ChildOrder, "search tries threats first or scans patterns directly", "threats-first cell order", "no child order"),
            NotApplicable(StrategyDimension.Balance, "a search has no tree shape to balance"),
            Bound(StrategyDimension.Access, "legal moves are cell placements", "legal cell moves"),
            Open(StrategyDimension.Algebra, "the winning rule shapes the evaluation", "shifted open-lines evaluation", "continuous-four pattern rule"),
            Bound(StrategyDimension.Execution, "the forced-win decision procedure", "alpha-beta search or continuous-four scan")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("IsWonByAlphaBeta", "GomokuSearch",
            Select(StrategyDimension.Identity, "bitboard position"),
            Select(StrategyDimension.Topology, "Gomoku board grid"),
            Select(StrategyDimension.Storage, "256-bit board mask"),
            Select(StrategyDimension.ChildOrder, "threats-first cell order"),
            Select(StrategyDimension.Access, "legal cell moves"),
            Select(StrategyDimension.Algebra, "shifted open-lines evaluation"),
            Select(StrategyDimension.Execution, "alpha-beta search or continuous-four scan")),
        Configure("IsWonByContinuousFours", "GomokuSearch",
            Select(StrategyDimension.Identity, "bitboard position"),
            Select(StrategyDimension.Topology, "Gomoku board grid"),
            Select(StrategyDimension.Storage, "256-bit board mask"),
            Select(StrategyDimension.ChildOrder, "no child order"),
            Select(StrategyDimension.Access, "legal cell moves"),
            Select(StrategyDimension.Algebra, "continuous-four pattern rule"),
            Select(StrategyDimension.Execution, "alpha-beta search or continuous-four scan")),
    ];
}
