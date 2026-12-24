namespace DSAExperimentation.Learning.Corpus;

// A closed surface made of triangles, with its homology with integer coefficients and its type, as the
// Manifold Page lists them. Vertices are numbered from 1. For an orientable surface Genus counts the
// handles, for another one the crosscaps. Name is the surface's usual name when it has one, such as T^2.
internal sealed record TriangulatedSurface(
    string Label,
    IReadOnlyList<IReadOnlyList<int>> Triangles,
    IReadOnlyList<HomologyGroup> Homology,
    bool IsOrientable,
    int Genus,
    string? Name);
