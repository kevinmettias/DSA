using DSAExperimentation.Relations.Graphs.Grids;
using DSAExperimentation.Relations.Spaces.Lattices;

namespace DSAExperimentation.Tests.Relations.Graphs.Grids;

public sealed partial class GridNeighborsTests
{
    private static readonly GridSize ThreeByThree = new(3, 3);

    [Fact]
    public void Of_InteriorCell_YieldsEveryNeighbourInTheTablesOrder() =>
        Assert.Equal(
            [new(0, 1), new(2, 1), new(1, 0), new(1, 2)],
            GridNeighbors.Of(new(1, 1), ThreeByThree, GridDirections.Orthogonal, default(EveryCell)));

    [Fact]
    public void Of_CornerCell_LeavesOutTheCellsOffTheGrid() =>
        Assert.Equal(
            [new(1, 0), new(0, 1)],
            GridNeighbors.Of(new(0, 0), ThreeByThree, GridDirections.Orthogonal, default(EveryCell)));

    [Fact]
    public void Of_CellTheFilterRefuses_IsLeftOut() =>
        Assert.Equal(
            [new(0, 1), new(2, 1), new(1, 2)],
            GridNeighbors.Of(new(1, 1), ThreeByThree, GridDirections.Orthogonal, new EveryCellBut(new(1, 0))));

    [Fact]
    public void Of_OctilinearTable_YieldsTheEightNeighboursRowMajor() =>
        Assert.Equal(
            [new(0, 0), new(0, 1), new(0, 2), new(1, 0), new(1, 2), new(2, 0), new(2, 1), new(2, 2)],
            GridNeighbors.Of(new(1, 1), ThreeByThree, GridDirections.Octilinear, default(EveryCell)));

    // A one-row board: only left and right exist, so a Rows/Cols swap in the bounds check shows up.
    [Fact]
    public void Of_NonSquareGrid_RespectsBothDimensions() =>
        Assert.Equal(
            [new(0, 0), new(0, 2)],
            GridNeighbors.Of(new(0, 1), new GridSize(1, 3), GridDirections.Orthogonal, default(EveryCell)));

    // The first enumeration reuses the scan itself; a second must start again from the first direction.
    [Fact]
    public void Of_EnumeratedTwice_YieldsTheSameNeighboursEachTime()
    {
        var neighbours = GridNeighbors.Of(new(0, 0), ThreeByThree, GridDirections.Orthogonal, default(EveryCell));

        Assert.Equal(neighbours.ToList(), neighbours.ToList());
    }

    // The guarantee that lets a filter index its grid unguarded: a corner probes four offsets,
    // and only the two that land on the board reach the filter.
    [Fact]
    public void Of_CanEnter_IsAskedOnlyAboutCellsOnTheGrid()
    {
        var asked = new List<GridCell>();

        _ = GridNeighbors.Of(new(0, 0), ThreeByThree, GridDirections.Orthogonal, new RecordingFilter(asked)).ToList();

        Assert.Equal([new(1, 0), new(0, 1)], asked);
    }

    private readonly struct EveryCell : IGridCellFilter
    {
        public bool CanEnter(int row, int col) => true;
    }

    private readonly struct EveryCellBut(GridCell refused) : IGridCellFilter
    {
        public bool CanEnter(int row, int col) => new GridCell(row, col) != refused;
    }

    // Holds a reference, so what it records survives the scan's copy of it.
    private readonly struct RecordingFilter(List<GridCell> asked) : IGridCellFilter
    {
        public bool CanEnter(int row, int col)
        {
            asked.Add(new(row, col));
            return true;
        }
    }
}
