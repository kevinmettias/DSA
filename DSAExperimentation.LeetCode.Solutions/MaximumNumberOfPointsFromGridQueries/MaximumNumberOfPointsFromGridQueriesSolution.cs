using DSAExperimentation.Domain.Mathematics.Topology;
using DSAExperimentation.DataStructures.Graphs.Grids;
using DSAExperimentation.Algorithms.Graphs.ShortestPaths;

using CellFrontier = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps.Heap<
    (DSAExperimentation.DataStructures.Graphs.Grids.GridNode Node, int Priority),
    DSAExperimentation.DataStructures.Graphs.ShortestPaths.ByPriorityOrder<
        DSAExperimentation.DataStructures.Graphs.Grids.GridNode, int>>;

namespace DSAExperimentation.LeetCode.Solutions.MaximumNumberOfPointsFromGridQueries;

// LeetCode 2503. Maximum Number of Points From Grid Queries: for a given query, the
// optimal play only ever steps onto a cell whose value is strictly below the query
// (stepping onto anything else ends the whole process with no benefit), so the
// answer is exactly the size of the 4-directionally-connected region of below-query
// cells reachable from (0,0).
//
// Both strategies answer the same question with the same signature - one int per
// query, in the queries' original order - so the test harness asserts them against
// the same examples and the benchmark harness times them against each other without
// either restating the algorithm.
[LeetCodeQuestion("maximum-number-of-points-from-grid-queries", LeetCodeAnswerOrder.AsWritten)]
internal static class MaximumNumberOfPointsFromGridQueriesSolution
{
    // Baseline: take the problem at its word and re-simulate every query
    // independently - a fresh 4-directional flood fill from (0,0) bounded by that
    // query's threshold, O(QueryCount * Rows * Cols) in total. A hand-rolled BCL
    // Stack and a bool[,] of visited cells, deliberately without this repo's
    // primitives (§17.5); it is the arm the shared-frontier strategy below has to
    // justify itself against.
    public static int[] MaxPointsByFloodFillPerQuery(int[][] grid, int[] queries)
    {
        var answers = new int[queries.Length];

        for (var i = 0; i < queries.Length; i++)
        {
            answers[i] = FloodFillCount(grid, queries[i]);
        }

        return answers;
    }

    private static int FloodFillCount(int[][] grid, int query)
    {
        var walk = new FloodWalk(
            grid, new bool[grid.Length, grid[0].Length], new Stack<(int Row, int Col)>(), query);

        // Nothing is reachable at all when the start cell is not itself below the
        // query, so the walk simply starts with an empty stack and scores 0.
        if (grid[0][0] < query)
        {
            walk.Visited[0, 0] = true;
            walk.Stack.Push((0, 0));
        }

        return DrainStack(walk);
    }

    private static int DrainStack(FloodWalk walk)
    {
        var points = 0;

        while (walk.Stack.Count > 0)
        {
            var cell = walk.Stack.Pop();
            points++;
            PushBelowQueryNeighbors(cell, walk);
        }

        return points;
    }

    private static void PushBelowQueryNeighbors((int Row, int Col) cell, FloodWalk walk)
    {
        var rows = walk.Cells.Length;
        var cols = walk.Cells[0].Length;

        foreach (var (dRow, dCol) in GridDirections.Orthogonal)
        {
            var (nextRow, nextCol) = (cell.Row + dRow, cell.Col + dCol);

            var insideGrid = nextRow >= 0 && nextRow < rows && nextCol >= 0 && nextCol < cols;

            if (!insideGrid)
            {
                continue;
            }

            if (!walk.Visited[nextRow, nextCol] && walk.Cells[nextRow][nextCol] < walk.Query)
            {
                walk.Visited[nextRow, nextCol] = true;
                walk.Stack.Push((nextRow, nextCol));
            }
        }
    }

    // The baseline's walk state. The board is called Cells, not Grid, because that name
    // would read as this repo's Grid type, which a baseline never touches (ARCHITECTURE 17.5).
    private readonly record struct FloodWalk(
        int[][] Cells,
        bool[,] Visited,
        Stack<(int Row, int Col)> Stack,
        int Query);

    // Composed: one shared flood fill for all queries. Sorting the queries ascending
    // and draining a min-heap frontier ordered by cell value - Heap<Element,TOrder>
    // closed over ByPriorityOrder<GridNode,int>, the same frontier shape
    // ShortestPath.Dijkstra uses - visits cells in exactly the order they would first
    // become reachable at an increasing threshold, so each query's answer is just how
    // many cells the heap has popped once its smallest remaining value stops being
    // below that query. O(Rows*Cols*log(Rows*Cols) + QueryCount*log QueryCount) in
    // total, however many queries there are.
    //
    // Neighbor iteration reuses Graph.Grids' GridNode/GridChildren/GridTopology as
    // pure 4-directional bounds arithmetic over an all-passable Grid - the value
    // threshold, not a grid obstacle, is what gates movement here, so nothing needs
    // an obstacle-aware Grid (the same move FindTheSafestPathInAGridSolution makes) -
    // with a HashSet<GridNode> tracking visited cells the way
    // ShortestPath.SearchState.Settled does.
    public static int[] MaxPointsByMinHeapFrontier(int[][] grid, int[] queries)
    {
        var rows = grid.Length;
        var cols = grid[0].Length;

        var openGrid = new Grid(rows, cols);
        var start = new GridNode(0, 0, openGrid);
        var walk = new HeapWalk(new CellFrontier(), new HashSet<GridNode> { start }, grid);
        walk.Frontier.Push((start, grid[0][0]));

        var order = queries
            .Select((value, index) => (Value: value, Index: index))
            .OrderBy(query => query.Value);

        var answers = new int[queries.Length];
        var points = 0;

        foreach (var query in order)
        {
            points = AdvanceFrontier(walk, query.Value, points);
            answers[query.Index] = points;
        }

        return answers;
    }

    private static int AdvanceFrontier(HeapWalk walk, int query, int points)
    {
        while (walk.Frontier.TryPeek(out var top) && top.Priority < query)
        {
            walk.Frontier.TryPop(out var current);
            points++;

            var children = GridTopology<NodePerCell>.GetChildren(current.Node);

            for (var i = 0; i < children.Count; i++)
            {
                var neighbor = children.Get(i);

                if (walk.Visited.Add(neighbor))
                {
                    walk.Frontier.Push((neighbor, walk.Grid[neighbor.Row][neighbor.Col]));
                }
            }
        }

        return points;
    }

    private readonly record struct HeapWalk(CellFrontier Frontier, HashSet<GridNode> Visited, int[][] Grid);

    // The value-vertex arm (L12 P2.7-W1e): the same per-query thresholded flood fill
    // the baseline runs, over a Grid whose open cells are those below the query,
    // with GridSuccessors/GridVertices and GridCell counting the reachable cells
    // through the value-vertex BreadthFirstDistances overloads. A start cell the
    // query does not admit is answered 0 before the dense guard can be entered at
    // rank -1.
    public static int[] MaxPointsByValueGridFloodFill(int[][] grid, int[] queries)
    {
        var size = GridSize.Of(grid);
        var answers = new int[queries.Length];

        for (var index = 0; index < queries.Length; index++)
        {
            answers[index] = PointsBelowQueryByValueGrid(grid, size, queries[index]);
        }

        return answers;
    }

    // One query's reachable-region size: the cells below its threshold, joined by the
    // orthogonal steps, counted by a breadth-first walk from the start cell.
    private static int PointsBelowQueryByValueGrid(int[][] cells, GridSize size, int query)
    {
        var board = Grid.Where(size, new BelowQuery(cells, query));

        if (!board.IsPassable(0, 0))
        {
            return 0;
        }

        return BreadthFirstDistances.From<GridSuccessors, GridVertices, GridCell, CellChildren>(
            new GridSuccessors(board), new GridVertices(board), new GridCell(0, 0)).Count;
    }

    // A board cell is open when its value is strictly below the query, as the
    // baseline's flood fill requires.
    private readonly struct BelowQuery(int[][] cells, int query) : IGridCellFilter
    {
        public bool CanEnter(int row, int col) => cells[row][col] < query;
    }
}
