using DSAExperimentation.Values.Numbers.Integers.Binomials;

namespace DSAExperimentation.Domain.Mathematics.Topology;

// W24: curve and surface mathematics beside the geometry engines. Bézier evaluation uses the
// de Casteljau interpolation recurrence and the Bernstein basis from the polynomial lattice; B-splines
// use De Boor on a clamped knot vector; Catmull–Clark and Loop subdivision apply their stencils to
// polygon and triangle meshes; barycentric coordinates express a point as a convex combination of a
// triangle's vertices; and signed distance fields drive a marching-cubes extraction over a cubic
// scalar grid. These compose ConvexHull, the binomial row and the grid convention rather than
// replacing them; rendering and mesh pipelines stay host concerns.
/// <summary>A point in three-dimensional space.</summary>
/// <param name="X">The first coordinate.</param>
/// <param name="Y">The second coordinate.</param>
/// <param name="Z">The third coordinate.</param>
public readonly record struct Point3(double X, double Y, double Z)
{
    /// <summary>Adds two points component-wise.</summary>
    /// <param name="left">One point.</param>
    /// <param name="right">The other point.</param>
    /// <returns>The component-wise sum.</returns>
    public static Point3 operator +(Point3 left, Point3 right) =>
        new(left.X + right.X, left.Y + right.Y, left.Z + right.Z);

    /// <summary>Subtracts two points component-wise.</summary>
    /// <param name="left">The point subtracted from.</param>
    /// <param name="right">The point subtracted.</param>
    /// <returns>The component-wise difference.</returns>
    public static Point3 operator -(Point3 left, Point3 right) =>
        new(left.X - right.X, left.Y - right.Y, left.Z - right.Z);

    /// <summary>Scales a point about the origin.</summary>
    /// <param name="scale">The scalar factor.</param>
    /// <param name="point">The point.</param>
    /// <returns>The scaled point.</returns>
    public static Point3 operator *(double scale, Point3 point) =>
        new(scale * point.X, scale * point.Y, scale * point.Z);

    /// <summary>Scales a point about the origin.</summary>
    /// <param name="point">The point.</param>
    /// <param name="scale">The scalar factor.</param>
    /// <returns>The scaled point.</returns>
    public static Point3 operator *(Point3 point, double scale) =>
        new(point.X * scale, point.Y * scale, point.Z * scale);

    /// <summary>Divides a point by a nonzero scalar.</summary>
    /// <param name="point">The point.</param>
    /// <param name="divisor">The scalar.</param>
    /// <returns>The divided point.</returns>
    public static Point3 operator /(Point3 point, double divisor) =>
        new(point.X / divisor, point.Y / divisor, point.Z / divisor);
}

/// <summary>Bézier curves over the Bernstein basis, evaluated by de Casteljau's recurrence.</summary>
public static class BezierCurve
{
    /// <summary>Evaluates a Bézier curve at a parameter in [0,1] by de Casteljau interpolation.</summary>
    /// <param name="controlPoints">The control polygon, at least one point.</param>
    /// <param name="t">The curve parameter in [0,1].</param>
    /// <returns>The curve point.</returns>
    public static PlanarPoint Evaluate(IReadOnlyList<PlanarPoint> controlPoints, double t)
    {
        ArgumentNullException.ThrowIfNull(controlPoints);

        if (controlPoints.Count == 0)
        {
            throw new ArgumentException("A Bézier curve needs at least one control point.", nameof(controlPoints));
        }

        if (double.IsNaN(t) || t < 0.0 || t > 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(t), "The Bézier parameter lies in [0,1].");
        }

        var points = controlPoints.ToArray();

        for (var level = 1; level < points.Length; level++)
        {
            for (var index = 0; index < points.Length - level; index++)
            {
                points[index] = Lerp(points[index], points[index + 1], t);
            }
        }

        return points[0];
    }

    /// <summary>Computes the Bernstein basis polynomials of a degree at a parameter.</summary>
    /// <param name="degree">The polynomial degree, at least zero.</param>
    /// <param name="t">The parameter in [0,1].</param>
    /// <returns>The degree+1 Bernstein basis values.</returns>
    public static IReadOnlyList<double> BernsteinBasis(int degree, double t)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(degree);

        if (double.IsNaN(t) || t < 0.0 || t > 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(t));
        }

        var binomials = BinomialRow.Exact(degree);
        var basis = new double[degree + 1];

        for (var index = 0; index <= degree; index++)
        {
            basis[index] = (double)binomials[index]
                * Math.Pow(t, index)
                * Math.Pow(1.0 - t, degree - index);
        }

        return basis;
    }

    /// <summary>Evaluates the same curve through its Bernstein-basis form.</summary>
    /// <param name="controlPoints">The control polygon.</param>
    /// <param name="t">The parameter in [0,1].</param>
    /// <returns>The Bernstein-weighted control point.</returns>
    public static PlanarPoint EvaluateByBernstein(IReadOnlyList<PlanarPoint> controlPoints, double t)
    {
        ArgumentNullException.ThrowIfNull(controlPoints);
        var weights = BernsteinBasis(controlPoints.Count - 1, t);
        var x = 0.0;
        var y = 0.0;

        for (var index = 0; index < controlPoints.Count; index++)
        {
            x += weights[index] * controlPoints[index].X;
            y += weights[index] * controlPoints[index].Y;
        }

        return new PlanarPoint(x, y);
    }

    private static PlanarPoint Lerp(PlanarPoint left, PlanarPoint right, double t) =>
        new(
            ((1.0 - t) * left.X) + (t * right.X),
            ((1.0 - t) * left.Y) + (t * right.Y));
}

/// <summary>Clamped B-spline curves evaluated by De Boor's recurrence.</summary>
public static class BSplineCurve
{
    /// <summary>Evaluates a clamped uniform B-spline curve at a parameter in [0,1].</summary>
    /// <param name="controlPoints">The control points, at least one.</param>
    /// <param name="degree">The spline degree, from zero to one less than the control-point count.</param>
    /// <param name="t">The curve parameter in [0,1].</param>
    /// <returns>The curve point.</returns>
    public static PlanarPoint Evaluate(IReadOnlyList<PlanarPoint> controlPoints, int degree, double t)
    {
        ArgumentNullException.ThrowIfNull(controlPoints);

        if (controlPoints.Count == 0)
        {
            throw new ArgumentException("A B-spline needs at least one control point.", nameof(controlPoints));
        }

        if (degree < 0 || degree >= controlPoints.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(degree));
        }

        if (double.IsNaN(t) || t < 0.0 || t > 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(t));
        }

        var count = controlPoints.Count;
        var knots = new double[count + degree + 1];

        for (var index = 0; index <= degree; index++)
        {
            knots[index] = 0.0;
        }

        for (var index = degree + 1; index < count; index++)
        {
            knots[index] = (double)(index - degree) / (count - degree);
        }

        for (var index = count; index < knots.Length; index++)
        {
            knots[index] = 1.0;
        }

        var span = degree;

        if (t >= 1.0)
        {
            span = count - 1;
        }
        else
        {
            while (span < count - 1 && t >= knots[span + 1])
            {
                span++;
            }
        }

        var points = new PlanarPoint[degree + 1];

        for (var index = 0; index <= degree; index++)
        {
            points[index] = controlPoints[span - degree + index];
        }

        for (var level = 1; level <= degree; level++)
        {
            for (var index = degree; index >= level; index--)
            {
                var leftKnot = knots[span - degree + index];
                var rightKnot = knots[span + 1 + index - level];
                var denominator = rightKnot - leftKnot;
                var alpha = denominator == 0.0 ? 0.0 : (t - leftKnot) / denominator;
                points[index] = new PlanarPoint(
                    ((1.0 - alpha) * points[index - 1].X) + (alpha * points[index].X),
                    ((1.0 - alpha) * points[index - 1].Y) + (alpha * points[index].Y));
            }
        }

        return points[degree];
    }
}

/// <summary>A quad mesh: shared vertices and quadruples of indices.</summary>
/// <param name="Vertices">The mesh vertices.</param>
/// <param name="Faces">The quadrilateral faces.</param>
public sealed record QuadMesh(IReadOnlyList<Point3> Vertices, IReadOnlyList<(int A, int B, int C, int D)> Faces);

/// <summary>Catmull–Clark subdivision of a quad mesh.</summary>
public static class CatmullClark
{
    /// <summary>Refines a quad mesh by one Catmull–Clark stencil step.</summary>
    /// <param name="mesh">The coarse mesh.</param>
    /// <returns>The refined mesh with four faces per original face.</returns>
    public static QuadMesh Subdivide(QuadMesh mesh)
    {
        ArgumentNullException.ThrowIfNull(mesh);
        ArgumentNullException.ThrowIfNull(mesh.Vertices);
        ArgumentNullException.ThrowIfNull(mesh.Faces);
        var vertexCount = mesh.Vertices.Count;
        var faceCount = mesh.Faces.Count;
        var facePoints = new Point3[faceCount];
        var edgeFaces = new Dictionary<EdgeKey, List<int>>();
        var vertexFaces = new List<int>[vertexCount];
        var vertexEdges = new HashSet<EdgeKey>[vertexCount];

        for (var vertex = 0; vertex < vertexCount; vertex++)
        {
            vertexFaces[vertex] = [];
            vertexEdges[vertex] = [];
        }

        for (var face = 0; face < faceCount; face++)
        {
            var corners = new[] { mesh.Faces[face].A, mesh.Faces[face].B, mesh.Faces[face].C, mesh.Faces[face].D };

            foreach (var corner in corners)
            {
                ArgumentOutOfRangeException.ThrowIfNegative(corner);
                ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(corner, vertexCount);
            }

            facePoints[face] = (mesh.Vertices[corners[0]] + mesh.Vertices[corners[1]] + mesh.Vertices[corners[2]] + mesh.Vertices[corners[3]]) / 4.0;

            for (var index = 0; index < 4; index++)
            {
                var first = corners[index];
                var second = corners[(index + 1) % 4];
                var key = EdgeKey.Of(first, second);
                vertexFaces[first].Add(face);
                vertexEdges[first].Add(key);
                vertexEdges[second].Add(key);

                if (!edgeFaces.TryGetValue(key, out var adjacent))
                {
                    adjacent = [];
                    edgeFaces[key] = adjacent;
                }

                adjacent.Add(face);
            }
        }

        var newVertices = new List<Point3>(vertexCount + faceCount + edgeFaces.Count);
        var updated = new Point3[vertexCount];

        for (var vertex = 0; vertex < vertexCount; vertex++)
        {
            var edges = vertexEdges[vertex];
            var boundaryNeighbors = new List<Point3>();

            foreach (var edge in edges)
            {
                if (edgeFaces[edge].Count != 1)
                {
                    continue;
                }

                boundaryNeighbors.Add(mesh.Vertices[edge.Low == vertex ? edge.High : edge.Low]);
            }

            if (boundaryNeighbors.Count > 0)
            {
                var sum = 6.0 * mesh.Vertices[vertex];

                foreach (var neighbor in boundaryNeighbors)
                {
                    sum += neighbor;
                }

                updated[vertex] = sum / (6.0 + boundaryNeighbors.Count);
            }
            else if (edges.Count > 0)
            {
                var faceAverage = new Point3(0.0, 0.0, 0.0);

                foreach (var face in vertexFaces[vertex].Distinct())
                {
                    faceAverage += facePoints[face];
                }

                faceAverage /= vertexFaces[vertex].Distinct().Count();
                var edgeAverage = new Point3(0.0, 0.0, 0.0);

                foreach (var edge in edges)
                {
                    edgeAverage += (mesh.Vertices[edge.Low] + mesh.Vertices[edge.High]) / 2.0;
                }

                edgeAverage /= edges.Count;
                var valence = edges.Count;
                updated[vertex] = (faceAverage + (2.0 * edgeAverage) + ((valence - 3.0) * mesh.Vertices[vertex])) / valence;
            }
            else
            {
                updated[vertex] = mesh.Vertices[vertex];
            }

            newVertices.Add(updated[vertex]);
        }

        var faceStart = newVertices.Count;

        foreach (var facePoint in facePoints)
        {
            newVertices.Add(facePoint);
        }

        var edgeIndex = new Dictionary<EdgeKey, int>();

        foreach (var edge in edgeFaces.Keys)
        {
            var midpoint = (mesh.Vertices[edge.Low] + mesh.Vertices[edge.High]) / 2.0;
            var adjacent = edgeFaces[edge];
            var position = adjacent.Count >= 2
                ? (mesh.Vertices[edge.Low] + mesh.Vertices[edge.High] + facePoints[adjacent[0]] + facePoints[adjacent[1]]) / 4.0
                : midpoint;
            edgeIndex[edge] = newVertices.Count;
            newVertices.Add(position);
        }

        var newFaces = new List<(int A, int B, int C, int D)>(faceCount * 4);

        for (var face = 0; face < faceCount; face++)
        {
            var corners = new[] { mesh.Faces[face].A, mesh.Faces[face].B, mesh.Faces[face].C, mesh.Faces[face].D };
            var facePointIndex = faceStart + face;

            for (var corner = 0; corner < 4; corner++)
            {
                var current = corners[corner];
                var next = corners[(corner + 1) % 4];
                var previous = corners[(corner + 3) % 4];
                newFaces.Add((
                    current,
                    edgeIndex[EdgeKey.Of(current, next)],
                    facePointIndex,
                    edgeIndex[EdgeKey.Of(previous, current)]));
            }
        }

        return new QuadMesh(newVertices, newFaces);
    }

    private readonly record struct EdgeKey(int Low, int High)
    {
        public static EdgeKey Of(int first, int second) =>
            first < second ? new(first, second) : new(second, first);
    }
}

/// <summary>A triangle mesh: shared vertices and triples of indices.</summary>
/// <param name="Vertices">The mesh vertices.</param>
/// <param name="Faces">The triangular faces.</param>
public sealed record TriangleMesh(IReadOnlyList<Point3> Vertices, IReadOnlyList<(int A, int B, int C)> Faces);

/// <summary>Loop subdivision of a triangle mesh.</summary>
public static class LoopSubdivision
{
    /// <summary>Refines a triangle mesh by one Loop stencil step.</summary>
    /// <param name="mesh">The coarse mesh.</param>
    /// <returns>The refined mesh with four faces per original face.</returns>
    public static TriangleMesh Subdivide(TriangleMesh mesh)
    {
        ArgumentNullException.ThrowIfNull(mesh);
        ArgumentNullException.ThrowIfNull(mesh.Vertices);
        ArgumentNullException.ThrowIfNull(mesh.Faces);
        var vertexCount = mesh.Vertices.Count;
        var edgeFaces = new Dictionary<EdgeKey, List<(int Face, int Opposite)>>();
        var vertexEdges = new HashSet<EdgeKey>[vertexCount];

        for (var vertex = 0; vertex < vertexCount; vertex++)
        {
            vertexEdges[vertex] = [];
        }

        for (var face = 0; face < mesh.Faces.Count; face++)
        {
            var corners = new[] { mesh.Faces[face].A, mesh.Faces[face].B, mesh.Faces[face].C };

            foreach (var corner in corners)
            {
                ArgumentOutOfRangeException.ThrowIfNegative(corner);
                ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(corner, vertexCount);
            }

            AddEdge(EdgeKey.Of(corners[0], corners[1]), face, corners[2], edgeFaces, vertexEdges);
            AddEdge(EdgeKey.Of(corners[1], corners[2]), face, corners[0], edgeFaces, vertexEdges);
            AddEdge(EdgeKey.Of(corners[2], corners[0]), face, corners[1], edgeFaces, vertexEdges);
        }

        var newVertices = new List<Point3>(vertexCount + edgeFaces.Count);

        for (var vertex = 0; vertex < vertexCount; vertex++)
        {
            var boundaryNeighbors = new List<Point3>();

            foreach (var edge in vertexEdges[vertex])
            {
                if (edgeFaces[edge].Count == 1)
                {
                    boundaryNeighbors.Add(mesh.Vertices[edge.Low == vertex ? edge.High : edge.Low]);
                }
            }

            if (boundaryNeighbors.Count > 0)
            {
                var sum = 0.75 * mesh.Vertices[vertex];

                foreach (var neighbor in boundaryNeighbors)
                {
                    sum += (1.0 / 8.0) * neighbor;
                }

                newVertices.Add(sum);
                continue;
            }

            var neighbors = new HashSet<int>();

            foreach (var edge in vertexEdges[vertex])
            {
                neighbors.Add(edge.Low == vertex ? edge.High : edge.Low);
            }

            if (neighbors.Count < 3)
            {
                newVertices.Add(mesh.Vertices[vertex]);
                continue;
            }

            var valence = neighbors.Count;
            var beta = ((1.0 / valence) * (0.625 - Math.Pow(0.375 + (0.25 * Math.Cos(2.0 * Math.PI / valence)), 2.0)));
            var sumNeighbors = new Point3(0.0, 0.0, 0.0);

            foreach (var neighbor in neighbors)
            {
                sumNeighbors += mesh.Vertices[neighbor];
            }

            newVertices.Add(((1.0 - (valence * beta)) * mesh.Vertices[vertex]) + (beta * sumNeighbors));
        }

        var edgeIndex = new Dictionary<EdgeKey, int>();

        foreach (var pair in edgeFaces)
        {
            var edge = pair.Key;
            var midpoint = (mesh.Vertices[edge.Low] + mesh.Vertices[edge.High]) / 2.0;
            var adjacent = pair.Value;
            var position = adjacent.Count >= 2
                ? (0.375 * (mesh.Vertices[edge.Low] + mesh.Vertices[edge.High]))
                    + (0.125 * (mesh.Vertices[adjacent[0].Opposite] + mesh.Vertices[adjacent[1].Opposite]))
                : midpoint;
            edgeIndex[edge] = newVertices.Count;
            newVertices.Add(position);
        }

        var newFaces = new List<(int A, int B, int C)>(mesh.Faces.Count * 4);

        foreach (var face in mesh.Faces)
        {
            var edgeAB = edgeIndex[EdgeKey.Of(face.A, face.B)];
            var edgeBC = edgeIndex[EdgeKey.Of(face.B, face.C)];
            var edgeCA = edgeIndex[EdgeKey.Of(face.C, face.A)];
            newFaces.Add((face.A, edgeAB, edgeCA));
            newFaces.Add((edgeAB, face.B, edgeBC));
            newFaces.Add((edgeCA, edgeBC, face.C));
            newFaces.Add((edgeAB, edgeBC, edgeCA));
        }

        return new TriangleMesh(newVertices, newFaces);
    }

    private static void AddEdge(
        EdgeKey edge,
        int face,
        int opposite,
        Dictionary<EdgeKey, List<(int Face, int Opposite)>> edgeFaces,
        HashSet<EdgeKey>[] vertexEdges)
    {
        vertexEdges[edge.Low].Add(edge);
        vertexEdges[edge.High].Add(edge);

        if (!edgeFaces.TryGetValue(edge, out var adjacent))
        {
            adjacent = [];
            edgeFaces[edge] = adjacent;
        }

        adjacent.Add((face, opposite));
    }

    private readonly record struct EdgeKey(int Low, int High)
    {
        public static EdgeKey Of(int first, int second) =>
            first < second ? new(first, second) : new(second, first);
    }
}

/// <summary>Barycentric coordinates of a point in a triangle.</summary>
public static class BarycentricCoordinates
{
    /// <summary>Expresses a point as barycentric coordinates with respect to a triangle.</summary>
    /// <param name="first">The first triangle vertex.</param>
    /// <param name="second">The second triangle vertex.</param>
    /// <param name="third">The third triangle vertex.</param>
    /// <param name="point">The point to express.</param>
    /// <returns>The coordinates (a,b,c) summing to one.</returns>
    public static (double A, double B, double C) Coordinates(
        PlanarPoint first,
        PlanarPoint second,
        PlanarPoint third,
        PlanarPoint point)
    {
        var area = Cross(Subtract(second, first), Subtract(third, first));

        if (Math.Abs(area) < 1e-12)
        {
            throw new ArgumentException("Barycentric coordinates need a nondegenerate triangle.");
        }

        var a = Cross(Subtract(second, point), Subtract(third, point)) / area;
        var b = Cross(Subtract(third, point), Subtract(first, point)) / area;
        var c = 1.0 - a - b;
        return (a, b, c);
    }

    /// <summary>Reconstructs the point from barycentric coordinates.</summary>
    /// <param name="first">The first triangle vertex.</param>
    /// <param name="second">The second triangle vertex.</param>
    /// <param name="third">The third triangle vertex.</param>
    /// <param name="weights">The barycentric weights.</param>
    /// <returns>The convex combination.</returns>
    public static PlanarPoint Reconstruct(
        PlanarPoint first,
        PlanarPoint second,
        PlanarPoint third,
        (double A, double B, double C) weights) =>
        new(
            (weights.A * first.X) + (weights.B * second.X) + (weights.C * third.X),
            (weights.A * first.Y) + (weights.B * second.Y) + (weights.C * third.Y));

    private static PlanarPoint Subtract(PlanarPoint left, PlanarPoint right) =>
        new(left.X - right.X, left.Y - right.Y);

    private static double Cross(PlanarPoint left, PlanarPoint right) =>
        (left.X * right.Y) - (left.Y * right.X);
}

/// <summary>Signed distance functions for implicit surfaces.</summary>
public static class ImplicitSurface
{
    /// <summary>The signed distance to a sphere: negative inside, zero on the surface, positive outside.</summary>
    /// <param name="point">The query point.</param>
    /// <param name="center">The sphere center.</param>
    /// <param name="radius">The positive radius.</param>
    /// <returns>The signed distance.</returns>
    public static double Sphere(Point3 point, Point3 center, double radius)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(radius);
        var delta = point - center;
        return Math.Sqrt((delta.X * delta.X) + (delta.Y * delta.Y) + (delta.Z * delta.Z)) - radius;
    }

    /// <summary>Builds a scalar field whose zero set is a sphere.</summary>
    /// <param name="center">The sphere center.</param>
    /// <param name="radius">The positive radius.</param>
    /// <returns>A field (x,y,z) ↦ signed distance.</returns>
    public static Func<double, double, double, double> SphereField(Point3 center, double radius)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(radius);
        return (x, y, z) => Sphere(new Point3(x, y, z), center, radius);
    }
}

/// <summary>An extracted triangle surface from marching cubes.</summary>
/// <param name="Vertices">The extracted vertices.</param>
/// <param name="Triangles">The triangle vertex-index triples.</param>
public sealed record TriangleSurface(IReadOnlyList<Point3> Vertices, IReadOnlyList<(int A, int B, int C)> Triangles);

/// <summary>Marching-cubes extraction of a scalar field's zero set over a cubic grid.</summary>
public static class MarchingCubes
{
    // Cubical case tables: edge endpoints, face edge cycles and face corner cycles. The face tables
    // are the combinatorial case table the surface extraction walks; mutating an entry breaks the
    // extracted topology for a known scalar field.
    /// <summary>The twelve cube edges as pairs of corner indices.</summary>
    public static readonly (int A, int B)[] CubeEdges =
    [
        (0, 1), (1, 2), (2, 3), (3, 0),
        (4, 5), (5, 6), (6, 7), (7, 4),
        (0, 4), (1, 5), (2, 6), (3, 7),
    ];

    /// <summary>The six cube faces as cyclic edge-index tables.</summary>
    public static readonly int[][] CubeFaceEdges =
    [
        [0, 1, 2, 3],
        [4, 5, 6, 7],
        [0, 9, 4, 8],
        [1, 10, 5, 9],
        [2, 11, 6, 10],
        [3, 8, 7, 11],
    ];

    /// <summary>The six cube faces as cyclic corner-index tables.</summary>
    public static readonly int[][] CubeFaceCorners =
    [
        [0, 1, 2, 3],
        [4, 5, 6, 7],
        [0, 1, 5, 4],
        [1, 2, 6, 5],
        [2, 3, 7, 6],
        [3, 0, 4, 7],
    ];

    private static readonly (int X, int Y, int Z)[] CornerOffsets =
    [
        (0, 0, 0), (1, 0, 0), (1, 1, 0), (0, 1, 0),
        (0, 0, 1), (1, 0, 1), (1, 1, 1), (0, 1, 1),
    ];

    /// <summary>Extracts the isosurface triangles of a scalar field over a regular grid.</summary>
    /// <param name="field">The scalar field evaluated at grid coordinates.</param>
    /// <param name="sizeX">The grid point count along x, at least two.</param>
    /// <param name="sizeY">The grid point count along y, at least two.</param>
    /// <param name="sizeZ">The grid point count along z, at least two.</param>
    /// <param name="isoLevel">The isovalue to extract.</param>
    /// <param name="spacing">The positive grid spacing.</param>
    /// <returns>The extracted vertices and triangles.</returns>
    public static TriangleSurface Extract(
        Func<double, double, double, double> field,
        int sizeX,
        int sizeY,
        int sizeZ,
        double isoLevel = 0.0,
        double spacing = 1.0)
    {
        ArgumentNullException.ThrowIfNull(field);

        if (sizeX < 2 || sizeY < 2 || sizeZ < 2)
        {
            throw new ArgumentOutOfRangeException(nameof(sizeX), "Marching cubes needs at least 2x2x2 grid points.");
        }

        if (spacing <= 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(spacing));
        }

        var values = new double[sizeX, sizeY, sizeZ];

        for (var x = 0; x < sizeX; x++)
        {
            for (var y = 0; y < sizeY; y++)
            {
                for (var z = 0; z < sizeZ; z++)
                {
                    values[x, y, z] = field(x * spacing, y * spacing, z * spacing);
                }
            }
        }

        var vertices = new List<Point3>();
        var vertexIndices = new Dictionary<GridEdgeKey, int>();
        var triangles = new List<(int A, int B, int C)>();

        for (var x = 0; x < sizeX - 1; x++)
        {
            for (var y = 0; y < sizeY - 1; y++)
            {
                for (var z = 0; z < sizeZ - 1; z++)
                {
                    ExtractCell(x, y, z, values, isoLevel, spacing, vertices, vertexIndices, triangles);
                }
            }
        }

        return new TriangleSurface(vertices, triangles);
    }

    private static void ExtractCell(
        int cellX,
        int cellY,
        int cellZ,
        double[,,] values,
        double isoLevel,
        double spacing,
        List<Point3> vertices,
        Dictionary<GridEdgeKey, int> vertexIndices,
        List<(int A, int B, int C)> triangles)
    {
        var cornerValues = new double[8];
        var inside = new bool[8];
        var cornerCoords = new (int X, int Y, int Z)[8];

        for (var corner = 0; corner < 8; corner++)
        {
            var offset = CornerOffsets[corner];
            var gx = cellX + offset.X;
            var gy = cellY + offset.Y;
            var gz = cellZ + offset.Z;
            cornerCoords[corner] = (gx, gy, gz);
            cornerValues[corner] = values[gx, gy, gz];
            inside[corner] = cornerValues[corner] >= isoLevel;
        }

        var edgeVertex = new int[12];
        Array.Fill(edgeVertex, -1);

        for (var edge = 0; edge < CubeEdges.Length; edge++)
        {
            var first = CubeEdges[edge].A;
            var second = CubeEdges[edge].B;

            if (inside[first] == inside[second])
            {
                continue;
            }

            var key = GridEdgeKey.Of(cornerCoords[first], cornerCoords[second]);

            if (!vertexIndices.TryGetValue(key, out var vertexIndex))
            {
                var denominator = cornerValues[second] - cornerValues[first];
                var t = denominator == 0.0 ? 0.5 : (isoLevel - cornerValues[first]) / denominator;
                var a = cornerCoords[first];
                var b = cornerCoords[second];
                vertexIndex = vertices.Count;
                vertices.Add(new Point3(
                    (a.X + (t * (b.X - a.X))) * spacing,
                    (a.Y + (t * (b.Y - a.Y))) * spacing,
                    (a.Z + (t * (b.Z - a.Z))) * spacing));
                vertexIndices[key] = vertexIndex;
            }

            edgeVertex[edge] = vertexIndex;
        }

        var adjacency = new Dictionary<int, List<int>>();

        for (var face = 0; face < CubeFaceEdges.Length; face++)
        {
            var faceEdges = CubeFaceEdges[face];
            var crossingSlots = new List<int>(4);

            for (var slot = 0; slot < 4; slot++)
            {
                if (edgeVertex[faceEdges[slot]] >= 0)
                {
                    crossingSlots.Add(slot);
                }
            }

            if (crossingSlots.Count == 2)
            {
                Connect(adjacency, edgeVertex[faceEdges[crossingSlots[0]]], edgeVertex[faceEdges[crossingSlots[1]]]);
            }
            else if (crossingSlots.Count == 4)
            {
                var corners = CubeFaceCorners[face];
                var centerInside = (cornerValues[corners[0]] + cornerValues[corners[1]] + cornerValues[corners[2]] + cornerValues[corners[3]]) / 4.0 >= isoLevel;
                var secondSameAsCenter = inside[corners[1]] == centerInside;

                if (secondSameAsCenter)
                {
                    Connect(adjacency, edgeVertex[faceEdges[crossingSlots[3]]], edgeVertex[faceEdges[crossingSlots[0]]]);
                    Connect(adjacency, edgeVertex[faceEdges[crossingSlots[1]]], edgeVertex[faceEdges[crossingSlots[2]]]);
                }
                else
                {
                    Connect(adjacency, edgeVertex[faceEdges[crossingSlots[0]]], edgeVertex[faceEdges[crossingSlots[1]]]);
                    Connect(adjacency, edgeVertex[faceEdges[crossingSlots[2]]], edgeVertex[faceEdges[crossingSlots[3]]]);
                }
            }
        }

        var visited = new HashSet<int>();

        foreach (var start in adjacency.Keys)
        {
            if (visited.Contains(start))
            {
                continue;
            }

            var cycle = new List<int>();
            var previous = -1;
            var current = start;

            while (true)
            {
                cycle.Add(current);
                visited.Add(current);
                var neighbors = adjacency[current];
                var next = neighbors[0] == previous && neighbors.Count > 1 ? neighbors[1] : neighbors[0] == previous ? -1 : neighbors[0];

                if (next < 0 || next == start || visited.Contains(next))
                {
                    break;
                }

                previous = current;
                current = next;
            }

            for (var index = 1; index < cycle.Count - 1; index++)
            {
                triangles.Add((cycle[0], cycle[index], cycle[index + 1]));
            }
        }
    }

    private static void Connect(Dictionary<int, List<int>> adjacency, int first, int second)
    {
        if (!adjacency.TryGetValue(first, out var firstNeighbors))
        {
            firstNeighbors = [];
            adjacency[first] = firstNeighbors;
        }

        firstNeighbors.Add(second);

        if (!adjacency.TryGetValue(second, out var secondNeighbors))
        {
            secondNeighbors = [];
            adjacency[second] = secondNeighbors;
        }

        secondNeighbors.Add(first);
    }

    private readonly record struct GridEdgeKey(int X1, int Y1, int Z1, int X2, int Y2, int Z2)
    {
        public static GridEdgeKey Of((int X, int Y, int Z) first, (int X, int Y, int Z) second)
        {
            var firstBefore = first.X < second.X
                || (first.X == second.X && (first.Y < second.Y || (first.Y == second.Y && first.Z <= second.Z)));

            if (firstBefore)
            {
                return new(first.X, first.Y, first.Z, second.X, second.Y, second.Z);
            }

            return new(second.X, second.Y, second.Z, first.X, first.Y, first.Z);
        }
    }
}
