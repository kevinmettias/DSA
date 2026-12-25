using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.GameSearch;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class ConnectFourSearchDimensions() : FamilyDimensions(typeof(ConnectFourSearchConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("BoardSearch",
            Rung.Closed,
            "A depth-limited search over a gravity board with a chosen move order, workspace and search execution.",
            Bound(StrategyDimension.Identity, "positions are bitboard masks", "bitboard position"),
            Bound(StrategyDimension.Topology, "a Connect Four gravity board", "Connect Four gravity board"),
            Bound(StrategyDimension.Storage, "bitboard board and line masks", "bitboard board and line masks"),
            Open(StrategyDimension.ChildOrder, "the search chooses how moves are ordered", "left-to-right move order", "centre-first column order"),
            NotApplicable(StrategyDimension.Balance, "a search tree is never balanced"),
            Bound(StrategyDimension.Access, "legal moves are column drops", "legal column moves"),
            Bound(StrategyDimension.Algebra, "positions are valued by open lines", "open-lines evaluation"),
            Open(StrategyDimension.Workspace, "the search keeps bounds or a table", "search bounds", "transposition table"),
            Open(StrategyDimension.Execution, "the search algorithm prunes and deepens", "plain negamax", "alpha-beta pruning", "alpha-beta with deepening")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("PlainNegamax", "BoardSearch",
            Select(StrategyDimension.Identity, "bitboard position"),
            Select(StrategyDimension.Topology, "Connect Four gravity board"),
            Select(StrategyDimension.Storage, "bitboard board and line masks"),
            Select(StrategyDimension.ChildOrder, "left-to-right move order"),
            Select(StrategyDimension.Access, "legal column moves"),
            Select(StrategyDimension.Algebra, "open-lines evaluation"),
            Select(StrategyDimension.Workspace, "search bounds"),
            Select(StrategyDimension.Execution, "plain negamax")),
        Configure("AlphaBetaLeftToRight", "BoardSearch",
            Select(StrategyDimension.Identity, "bitboard position"),
            Select(StrategyDimension.Topology, "Connect Four gravity board"),
            Select(StrategyDimension.Storage, "bitboard board and line masks"),
            Select(StrategyDimension.ChildOrder, "left-to-right move order"),
            Select(StrategyDimension.Access, "legal column moves"),
            Select(StrategyDimension.Algebra, "open-lines evaluation"),
            Select(StrategyDimension.Workspace, "search bounds"),
            Select(StrategyDimension.Execution, "alpha-beta pruning")),
        Configure("AlphaBetaCentreFirst", "BoardSearch",
            Select(StrategyDimension.Identity, "bitboard position"),
            Select(StrategyDimension.Topology, "Connect Four gravity board"),
            Select(StrategyDimension.Storage, "bitboard board and line masks"),
            Select(StrategyDimension.ChildOrder, "centre-first column order"),
            Select(StrategyDimension.Access, "legal column moves"),
            Select(StrategyDimension.Algebra, "open-lines evaluation"),
            Select(StrategyDimension.Workspace, "search bounds"),
            Select(StrategyDimension.Execution, "alpha-beta pruning")),
        Configure("DeepeningWithTable", "BoardSearch",
            Select(StrategyDimension.Identity, "bitboard position"),
            Select(StrategyDimension.Topology, "Connect Four gravity board"),
            Select(StrategyDimension.Storage, "bitboard board and line masks"),
            Select(StrategyDimension.ChildOrder, "centre-first column order"),
            Select(StrategyDimension.Access, "legal column moves"),
            Select(StrategyDimension.Algebra, "open-lines evaluation"),
            Select(StrategyDimension.Workspace, "transposition table"),
            Select(StrategyDimension.Execution, "alpha-beta with deepening")),
    ];
}
