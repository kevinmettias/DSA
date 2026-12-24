namespace DSAExperimentation.Domain.Mathematics.Topology;

// The triangular tiling's cells as a grid: rows of triangles, each row alternating triangles that point
// up and down, so the cell in row r and column c points up when r + c is even, its neighbor on either
// side points down, and the cell across its base is in the next row, below an up triangle and above a
// down one. The up and down triangles are two orbits, no translation of the tiling taking one to the
// other, so the tiling is not a lattice and a cell's neighbors depend on which way it points: across
// its edges, its two sides and the cell across its base, three; at its vertices, four in its own row,
// the five along its base in the row on that side, and the three around its apex in the row on the
// other, twelve. A bounded grid ends at its edges; a torus wraps rows and columns, and needs an even
// number of each so a cell points the same way seen across the wrap. The cells are numbered row by row.
// The rows and columns are kept less one, so the default value of the type is the grid of one triangle.
/// <summary>A grid of the triangular tiling, bounded or wrapped into a torus, and each triangle's edge and vertex neighbors.</summary>
public readonly struct TriangularGrid
{
    // Steps (rows, columns) from an up triangle; a down triangle's are these with the rows negated.
    private static readonly (int Rows, int Columns)[] EdgeSteps = [(0, -1), (0, 1), (1, 0)];

    private static readonly (int Rows, int Columns)[] VertexSteps =
    [
        (-1, -1), (-1, 0), (-1, 1),
        (0, -2), (0, -1), (0, 1), (0, 2),
        (1, -2), (1, -1), (1, 0), (1, 1), (1, 2),
    ];

    private readonly int _rowsLessOne;
    private readonly int _columnsLessOne;

    /// <summary>Initializes a grid.</summary>
    /// <param name="rows">How many rows of triangles; at least one, and even on a torus.</param>
    /// <param name="columns">How many triangles in a row; at least one, and even on a torus.</param>
    /// <param name="wraps">Whether a step off one side comes back on the opposite side.</param>
    public TriangularGrid(int rows, int columns, bool wraps)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(rows, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(columns, 1);

        var keepsDirections = !wraps || (rows % 2 == 0 && columns % 2 == 0);

        if (!keepsDirections)
        {
            throw new ArgumentException("A triangular torus needs an even number of rows and of columns, so a cell points the same way across the wrap.");
        }

        _rowsLessOne = rows - 1;
        _columnsLessOne = columns - 1;
        Wraps = wraps;
    }

    /// <summary>Gets how many rows of triangles the grid has.</summary>
    public int Rows => _rowsLessOne + 1;

    /// <summary>Gets how many triangles each row holds.</summary>
    public int Columns => _columnsLessOne + 1;

    /// <summary>Gets whether the grid wraps into a torus.</summary>
    public bool Wraps { get; }

    /// <summary>Gets how many triangles the grid holds.</summary>
    public int CellCount => Rows * Columns;

    /// <summary>Says which way a triangle points.</summary>
    /// <param name="cell">The triangle, numbered row by row.</param>
    /// <returns>Whether it points up: its row and column add to an even number.</returns>
    public bool PointsUp(int cell) => ((cell / Columns) + (cell % Columns)) % 2 == 0;

    /// <summary>Adds a triangle's neighbors that the grid holds, in a fixed order.</summary>
    /// <param name="cell">The triangle.</param>
    /// <param name="adjacency">Whether a neighbor shares an edge or only a vertex.</param>
    /// <param name="cells">Receives the neighbors.</param>
    public void AddNeighbors(int cell, TriangleAdjacency adjacency, List<int> cells)
    {
        var row = cell / Columns;
        var column = cell % Columns;
        var rowSign = PointsUp(cell) ? 1 : -1;

        foreach (var (rows, columns) in adjacency == TriangleAdjacency.Edge ? EdgeSteps : VertexSteps)
        {
            if (TryCell(row + (rows * rowSign), column + columns, out var reached))
            {
                cells.Add(reached);
            }
        }
    }

    // The cell at a row and column: wrapped on a torus, or none past a bounded grid's edges.
    private bool TryCell(int row, int column, out int cell)
    {
        if (Wraps)
        {
            cell = (Wrap(row, Rows) * Columns) + Wrap(column, Columns);
            return true;
        }

        var inside = (uint)row < (uint)Rows && (uint)column < (uint)Columns;
        cell = inside ? (row * Columns) + column : -1;
        return inside;
    }

    private static int Wrap(int index, int length) => ((index % length) + length) % length;
}
