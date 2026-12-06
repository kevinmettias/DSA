using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.DataStructures.Graphs.Grids;

// The board's open cells as the dense universe GridSuccessors walks: row-major, one index per open
// cell, so a visited set is a bool array and a vertex needs no map entry. A blocked cell is not a
// vertex of the board's graph - GridChildren and GridSuccessors give it no edge and PassableNodes
// never yields it - so Count is the open subgraph's vertex count, not the rectangle's, and
// IndexOf a blocked or off-board cell answers -1. The two tables are the board's own, built on
// first use and cached beside its GridNodes, so neither call scans.
/// <summary>The open cells of a board as a dense vertex universe, in row-major order.</summary>
public readonly struct GridVertices : IDenseVertices<GridCell>
{
    private readonly Grid _grid;

    /// <inheritdoc/>
    public int Count => _grid.OpenCellCount;

    /// <summary>Witnesses the open cells of a board.</summary>
    /// <param name="grid">The board whose open cells are the universe.</param>
    public GridVertices(Grid grid) => _grid = grid;

    /// <inheritdoc/>
    public GridCell VertexAt(int index) => _grid.CellAtRank(index);

    /// <inheritdoc/>
    /// <remarks>A blocked or off-board cell is not in the universe; this answers -1 for it.</remarks>
    public int IndexOf(GridCell vertex) => _grid.RankOf(vertex.Row, vertex.Col);
}
