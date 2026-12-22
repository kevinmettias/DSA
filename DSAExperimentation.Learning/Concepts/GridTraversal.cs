using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// Grid traversal: one of the direct computations recorded beside the core concept families.
internal sealed record GridTraversal : Concept
{
    public override string Title => "Grid traversal";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.StructuredDataManipulation];

    public static Variation ConcentricRingRotation { get; } = new()
    {
        Concept = typeof(GridTraversal),
        Title = "Concentric-ring rotation",
        Change = "each concentric ring of cells is extracted, rotated by its ring-specific step count, and written back in place",
    };

    public static Variation DiagonalZigzagTraversal { get; } = new()
    {
        Concept = typeof(GridTraversal),
        Title = "Diagonal zigzag traversal",
        Change = "diagonals are visited in alternating up-right and down-left directions, toggling direction after each diagonal",
    };

    public static Variation DimensionSwapTraversal { get; } = new()
    {
        Concept = typeof(GridTraversal),
        Title = "Dimension-swap traversal",
        Change = "source cells at row and column coordinates are written to the swapped coordinate in a new matrix",
    };

    public static Variation ExposedSurfaceAccumulation { get; } = new()
    {
        Concept = typeof(GridTraversal),
        Title = "Exposed-surface accumulation",
        Change = "each cell contributes exposed top and bottom faces plus side faces determined by the height difference with its neighbours",
    };

    public static Variation FlattenTransformRebuild { get; } = new()
    {
        Concept = typeof(GridTraversal),
        Title = "Flatten-transform-rebuild",
        Change = "the square matrix is flattened, reversed along its row order, and rebuilt so each row's reversal realizes a quarter-turn",
    };

    public static Variation GridAdjacentNumberFrequency { get; } = new()
    {
        Concept = typeof(GridTraversal),
        Title = "Grid adjacent number frequency",
        Change = "each cell starts walks through its four directions accumulating numbers, and prime values are tallied by frequency",
    };

    public static Variation GridValleyRunTracking { get; } = new()
    {
        Concept = typeof(GridTraversal),
        Title = "Grid valley-run tracking",
        Change = "diagonal runs are tracked by direction as cells descend then ascend, accumulating a V-shaped segment length",
    };

    public static Variation GrowingStrideSpiralWalk { get; } = new()
    {
        Concept = typeof(GridTraversal),
        Title = "Growing-stride spiral walk",
        Change = "a walk moves in alternating horizontal and vertical strides of increasing length, emitting visited cells within the grid bounds",
    };

    public static Variation KnightMoveGridValidation { get; } = new()
    {
        Concept = typeof(GridTraversal),
        Title = "Knight-move grid validation",
        Change = "the sequence of grid positions is checked to start at zero and each successive position to be a legal knight move from the previous one",
    };

    public static Variation NeighborhoodStateUpdate { get; } = new()
    {
        Concept = typeof(GridTraversal),
        Title = "Neighbourhood state update",
        Change = "each cell's live neighbour count decides its next state, recorded in a snapshot or marker so in-place updates do not corrupt later reads",
    };

    public static Variation OrthogonalProjectionSum { get; } = new()
    {
        Concept = typeof(GridTraversal),
        Title = "Orthogonal projection sum",
        Change = "grid heights are summed as top projections while row maxima and column maxima give the two side projections",
    };

    public static Variation RookDirectionCaptureScan { get; } = new()
    {
        Concept = typeof(GridTraversal),
        Title = "Rook direction capture scan",
        Change = "four rays from the rook's square are walked until the first piece, counting a capture when that piece is a black pawn",
    };

    public static Variation RowColumnCountScan { get; } = new()
    {
        Concept = typeof(GridTraversal),
        Title = "Row-column count scan",
        Change = "row and column totals are precomputed so each populated cell is counted only when its row or column contains another populated cell",
    };

    public static Variation RowColumnMarkerScan { get; } = new()
    {
        Concept = typeof(GridTraversal),
        Title = "Row-column marker scan",
        Change = "zero positions are collected first, then their entire rows and columns are cleared while preserving the marking information outside the marked cells",
    };

    public static Variation RowColumnRightTriangleTally { get; } = new()
    {
        Concept = typeof(GridTraversal),
        Title = "Row-column right-triangle tally",
        Change = "row and column one-counts are tallied so each cell contributes (rowOnes - 1) × (colOnes - 1) right triangles with that cell at the corner",
    };

    public static Variation RowExtremumSum { get; } = new()
    {
        Concept = typeof(GridTraversal),
        Title = "Row extremum sum",
        Change = "each row is sorted or scanned so its maximum is selected, and selected row maxima are accumulated",
    };

    public static Variation RowMajorReshape { get; } = new()
    {
        Concept = typeof(GridTraversal),
        Title = "Row-major reshape",
        Change = "cells are read in row-major order and written into a target shape by dividing the linear index into quotient and remainder",
    };

    public static Variation RowMajorRotation { get; } = new()
    {
        Concept = typeof(GridTraversal),
        Title = "Row-major rotation",
        Change = "the flattened grid is rotated by modular index arithmetic and mapped back into rows and columns",
    };

    public static Variation RowMirrorInversion { get; } = new()
    {
        Concept = typeof(GridTraversal),
        Title = "Row-mirror inversion",
        Change = "each row is reversed while every bit is inverted, swapping its two ends as pointers close inward",
    };

    public static Variation RowZigzagSkipTraversal { get; } = new()
    {
        Concept = typeof(GridTraversal),
        Title = "Row-zigzag skip traversal",
        Change = "rows are visited in alternating directions while skipping every other cell within each row",
    };

    public static Variation SpiralBoundaryWalk { get; } = new()
    {
        Concept = typeof(GridTraversal),
        Title = "Spiral boundary walk",
        Change = "top, bottom, left, and right boundaries shrink inward as cells are read or written along each side in turn",
    };
}
