using DSAExperimentation.Domain.Mathematics.Algebra.Homology;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Presentations;

namespace DSAExperimentation.Domain.Mathematics.Topology;

// Every loop in a complex can be pushed onto its edges, and two loops there can be deformed into each other exactly when
// pulling them across triangles does it. A tree that reaches all vertices can be shrunk to a point first. So the fundamental
// group has a generator for each edge outside a spanning tree, and a relator for each triangle: along ab and bc is the same
// as along ac. Simplices of higher dimension do not matter.
/// <summary>The fundamental group of a finite simplicial complex.</summary>
public static class EdgePathGroup
{
    /// <summary>Presents the group of loops at a vertex, up to deformation.</summary>
    /// <param name="complex">The complex. Only what is connected to the vertex has any part in the group.</param>
    /// <param name="baseVertex">The vertex.</param>
    /// <returns>The group, with one generator for each edge that a spanning tree leaves out.</returns>
    public static GroupPresentation Of(ISimplicialComplex complex, int baseVertex)
    {
        ArgumentNullException.ThrowIfNull(complex);

        if (!complex.ContainsFace([baseVertex]))
        {
            throw new ArgumentException("The vertex does not belong to the complex.", nameof(baseVertex));
        }

        var edges = complex.Faces.Where(face => face.Length == 2).Select(face => (face[0], face[1])).ToArray();
        var neighbours = edges.Concat(edges.Select(edge => (edge.Item2, edge.Item1))).ToLookup(edge => edge.Item1, edge => edge.Item2);
        var reached = new HashSet<int> { baseVertex };
        var tree = new HashSet<(int, int)>();
        var waiting = new Queue<int>(reached);

        while (waiting.TryDequeue(out var vertex))
        {
            foreach (var next in neighbours[vertex].Where(reached.Add))
            {
                tree.Add((Math.Min(vertex, next), Math.Max(vertex, next)));
                waiting.Enqueue(next);
            }
        }

        var letters = edges.Where(edge => reached.Contains(edge.Item1) && !tree.Contains(edge))
            .Index().ToDictionary(entry => entry.Item, entry => entry.Index + 1);
        return new(letters.Count, [.. complex.Faces
            .Where(face => face.Length == 3 && reached.Contains(face[0]))
            .Select(face => (int[])[.. Letter(face[0], face[1], 1), .. Letter(face[1], face[2], 1), .. Letter(face[0], face[2], -1)])
            .Where(relator => relator.Length > 0)]);

        int[] Letter(int from, int to, int sign) => letters.TryGetValue((from, to), out var letter) ? [sign * letter] : [];
    }
}
