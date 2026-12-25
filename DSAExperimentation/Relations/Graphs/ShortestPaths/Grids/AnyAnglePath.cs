using DSAExperimentation.Relations.Graphs.Grids;

namespace DSAExperimentation.Relations.Graphs.ShortestPaths.Grids;

/// <summary>A path of straight lines between the middles of cells, in any direction.</summary>
/// <param name="Length">The length of the lines together, where neighbouring cells are 1 apart.</param>
/// <param name="Corners">The cells where the lines meet, both ends included.</param>
public sealed record AnyAnglePath(double Length, IReadOnlyList<GridCell> Corners);
