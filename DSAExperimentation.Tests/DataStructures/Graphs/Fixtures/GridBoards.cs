using DSAExperimentation.DataStructures.Graphs.Grids;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

// Boards whose open cells make a shape connectivity can be asserted on: a single chain, two
// islands, and one cycle. Both the reference-node witness and the value-vertex witness read the
// same board, so their answers can be compared directly.
internal static class GridBoards
{
    public static Grid Chain(int length) => new(1, length);

    // (0,0) and (0,1) open, (0,2) a wall, (0,3) and (0,4) open: two components.
    public static Grid TwoIslands() => new(new bool[,] { { true, true, false, true, true } });

    public static Grid Cycle() => new(2, 2);

    public static List<GridNode> PassableNodes(Grid grid)
    {
        var nodes = new List<GridNode>();

        for (var row = 0; row < grid.Rows; row++)
        {
            for (var col = 0; col < grid.Cols; col++)
            {
                if (grid.IsPassable(row, col))
                {
                    nodes.Add(new GridNode(row, col, grid));
                }
            }
        }

        return nodes;
    }
}
