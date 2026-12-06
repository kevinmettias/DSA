using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.DataStructures.Graphs.Grids;

// GridTopology's instance-path counterpart, and the first witness whose vertex is a value: the
// topology value holds the board its adjacency depends on, so a cell needs no heap object at all.
// It is a graph-tier witness - a board is not acyclic - so it declares only ISuccessors.
/// <summary>
/// The graph topology witness for <see cref="GridCell"/>, whose children are its open orthogonal neighbours.
/// </summary>
public readonly struct GridSuccessors : ISuccessors<GridCell, CellChildren>
{
    private readonly Grid _grid;

    /// <summary>Witnesses the cells of a board.</summary>
    /// <param name="grid">The board each cell's neighbours are read from.</param>
    public GridSuccessors(Grid grid) => _grid = grid;

    /// <inheritdoc/>
    public CellChildren Successors(GridCell vertex) => new(_grid, vertex);
}
