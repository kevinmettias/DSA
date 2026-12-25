namespace DSAExperimentation.Relations.Graphs.Acyclic.Editing;

/// <summary>A change of a vertex's children that has been made.</summary>
/// <param name="Vertex">The vertex. It is a new one when the graph had no vertex of that number.</param>
/// <param name="Start">The slot at which the row changed.</param>
/// <param name="Removed">The children that stood there.</param>
/// <param name="Added">The children that stand there now.</param>
public sealed record RowChange(int Vertex, int Start, IReadOnlyList<int> Removed, IReadOnlyList<int> Added);
