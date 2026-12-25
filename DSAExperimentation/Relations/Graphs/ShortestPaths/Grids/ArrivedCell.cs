using DSAExperimentation.Relations.Graphs.Grids;
using DSAExperimentation.Relations.Spaces.Lattices;

namespace DSAExperimentation.Relations.Graphs.ShortestPaths.Grids;

/// <summary>A cell and the step by which it was entered, or null where the path starts.</summary>
/// <param name="Cell">The cell.</param>
/// <param name="By">The step.</param>
public readonly record struct ArrivedCell(GridCell Cell, GridStep? By);
