using DSAExperimentation.Relations.Graphs.Grids.Surfaces;
using DSAExperimentation.Relations.Spaces.Complexes;

namespace DSAExperimentation.Tests.Relations.Spaces.Complexes;

public sealed class GluedTrianglesTests
{
    private static readonly (int, int, int)[] Ball = [(1, 2, 3), (1, 2, 4), (1, 3, 4), (2, 3, 4)];

    // Seven corners joined two by two.
    private static readonly (int, int, int)[] Torus =
    [
        .. Enumerable.Range(0, 7).Select(i => (i, (i + 1) % 7, (i + 3) % 7)),
        .. Enumerable.Range(0, 7).Select(i => (i, (i + 2) % 7, (i + 3) % 7)),
    ];

    // Half of an icosahedron, whose opposite corners are one.
    private static readonly (int, int, int)[] ProjectivePlane =
        [(1, 2, 3), (1, 2, 6), (1, 3, 5), (1, 4, 5), (1, 4, 6), (2, 3, 4), (2, 4, 5), (2, 5, 6), (3, 4, 6), (3, 5, 6)];

    // Five triangles in a ring, each on the last two corners of the one before.
    private static readonly (int, int, int)[] MobiusStrip = [.. Enumerable.Range(0, 5).Select(i => (i, (i + 1) % 5, (i + 2) % 5))];

    public static TheoryData<string, (int, int, int)[], int, bool, int> Surfaces => new()
    {
        { "sphere", Ball, 2, true, 0 },
        { "torus", Torus, 0, true, 1 },
        { "projective plane", ProjectivePlane, 1, false, 1 },
        { "Klein bottle", Grid(isTwisted: true), 0, false, 2 },
        { "torus on a grid", Grid(isTwisted: false), 0, true, 1 },
        { "two tori joined", Joined(Torus, Torus), -2, true, 2 },
        { "torus and projective plane joined", Joined(Torus, ProjectivePlane), -1, false, 3 },
    };

    [Theory]
    [MemberData(nameof(Surfaces))]
    public void AClosedSurface_IsKnownFromItsCharacteristicAndItsSides(
        string name,
        (int, int, int)[] triangles,
        int characteristic,
        bool isOrientable,
        int genus)
    {
        var surface = new GluedTriangles(triangles);

        Assert.True(surface is { IsClosed: true, IsConnected: true }, name);
        Assert.Equal((characteristic, isOrientable, genus), (surface.EulerCharacteristic, surface.IsOrientable, surface.Genus));
        Assert.Equal((triangles.Length, triangles.Length * 3 / 2), (surface.Triangles, surface.Edges));
    }

    [Fact]
    public void WhatIsNoClosedSurface_HasNoGenus()
    {
        var disc = new GluedTriangles([(3, 1, 2)]);
        var strip = new GluedTriangles(MobiusStrip);
        var fan = new GluedTriangles([(1, 2, 3), (1, 2, 4), (1, 2, 5)]);
        var touching = new GluedTriangles([.. Ball, (1, 12, 13), (1, 12, 14), (1, 13, 14), (12, 13, 14)]);
        var apart = new GluedTriangles([.. Ball, (11, 12, 13), (11, 12, 14), (11, 13, 14), (12, 13, 14)]);

        Assert.Equal((false, true, true, 1), Traits(disc));
        Assert.Equal((false, true, false, 0), Traits(strip));
        Assert.Equal((false, true, false, 1), Traits(fan));
        Assert.Equal((false, true, true, 3), Traits(touching));
        Assert.Equal((true, false, true, 4), Traits(apart));
        Assert.Equal((true, false, false, 3), Traits(new([.. ProjectivePlane, (11, 12, 13), (11, 12, 14), (11, 13, 14), (12, 13, 14)])));
        Assert.Equal((true, false, false, 3), Traits(new([(11, 12, 13), (11, 12, 14), (11, 13, 14), (12, 13, 14), .. ProjectivePlane])));
        Assert.All(new[] { disc, strip, fan, touching, apart }, space => Assert.Throws<InvalidOperationException>(() => space.Genus));

        static (bool, bool, bool, int) Traits(GluedTriangles space) =>
            (space.IsClosed, space.IsConnected, space.IsOrientable, space.EulerCharacteristic);
    }

    [Fact]
    public void TheOrderOfTrianglesAndCorners_DoesNotMatter()
    {
        var random = new Random(7);

        for (var round = 0; round < 50; round++)
        {
            var names = Enumerable.Range(0, 7).ToArray();
            var mixed = ((int A, int B, int C)[])[.. (round % 2 == 0 ? Torus : ProjectivePlane).Select(triangle => (triangle.Item1 % 7, triangle.Item2 % 7, triangle.Item3 % 7))];
            random.Shuffle(names);
            random.Shuffle(mixed);

            var surface = new GluedTriangles([.. mixed.Select(triangle => Turned((names[triangle.A], names[triangle.B], names[triangle.C])))]);

            Assert.Equal((true, true, round % 2 == 0, 1), (surface.IsClosed, surface.IsConnected, surface.IsOrientable, surface.Genus));
        }

        (int, int, int) Turned((int A, int B, int C) triangle)
        {
            int[] corners = [triangle.A, triangle.B, triangle.C];
            random.Shuffle(corners);
            return (corners[0], corners[1], corners[2]);
        }
    }

    [Fact]
    public void TrianglesThatAreNone_AreRefused()
    {
        Assert.Throws<ArgumentException>(() => new GluedTriangles([]));
        Assert.Throws<ArgumentException>(() => new GluedTriangles([(1, 2, 1)]));
        Assert.Throws<ArgumentException>(() => new GluedTriangles([(1, 2, 3), (3, 1, 2)]));
    }

    // A board of five by five squares, each cut in two, whose opposite sides are one; the twist turns one pair of sides over.
    private static (int, int, int)[] Grid(bool isTwisted)
    {
        const int Side = 5;
        return
        [
            .. Enumerable.Range(0, Side * Side).SelectMany(square =>
            {
                var (row, column) = (square / Side, square % Side);
                var corners = (Corner(row, column), Corner(row, column + 1), Corner(row + 1, column), Corner(row + 1, column + 1));
                return new[] { (corners.Item1, corners.Item2, corners.Item3), (corners.Item2, corners.Item3, corners.Item4) };
            }),
        ];

        int Corner(int row, int column)
        {
            var isAcross = column == Side;
            var landed = isAcross && isTwisted ? Side - row : row;
            return (landed % Side * Side) + (column % Side);
        }
    }

    // Takes the first triangle out of both and glues the holes together.
    private static (int, int, int)[] Joined((int A, int B, int C)[] first, (int A, int B, int C)[] second)
    {
        const int Apart = 100;
        var names = new Dictionary<int, int>
        {
            [second[0].A] = first[0].A,
            [second[0].B] = first[0].B,
            [second[0].C] = first[0].C,
        };

        return [.. first[1..], .. second[1..].Select(triangle => (Name(triangle.A), Name(triangle.B), Name(triangle.C)))];

        int Name(int corner) => names.TryGetValue(corner, out var name) ? name : corner + Apart;
    }
}
