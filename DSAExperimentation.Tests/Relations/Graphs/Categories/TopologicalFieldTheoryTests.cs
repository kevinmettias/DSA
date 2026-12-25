using DSAExperimentation.Relations.Graphs.Categories;
using DSAExperimentation.Tests.Transformations.LinearMaps.ChainComplexes.Fixtures;

namespace DSAExperimentation.Tests.Relations.Graphs.Categories;

public sealed class TopologicalFieldTheoryTests
{
    // Pulling a zigzag straight, and closing a cup with a cap.
    [Fact]
    public void Gluing_FollowsArcsThroughTheSeam()
    {
        var line = CobordismMorphism.Identity(1);

        Assert.Equal(line, line.Beside(CobordismMorphism.Cup).Then(CobordismMorphism.Cap.Beside(line)));
        Assert.Equal(line, CobordismMorphism.Cup.Beside(line).Then(line.Beside(CobordismMorphism.Cap)));
        Assert.Equal(CobordismMorphism.Circle, CobordismMorphism.Cup.Then(CobordismMorphism.Cap));
        Assert.Equal(CobordismMorphism.Cap, CobordismMorphism.Swap.Then(CobordismMorphism.Cap));
        Assert.Equal(CobordismMorphism.Identity(2), CobordismMorphism.Swap.Then(CobordismMorphism.Swap));
        Assert.Equal(new CobordismMorphism(0, 0, [], 2), Nested(4).Then(Reversed(Nested(4))));
        Assert.Throws<ArgumentException>(() => CobordismMorphism.Cap.Then(CobordismMorphism.Cap));
        Assert.Throws<ArgumentException>(() => new CobordismMorphism(1, 0, [0]));
    }

    // The pairing after its inverse is the dimension of the space, so a circle is 2 and two circles 4.
    [Fact]
    public void Theory_OfClosedCurves_IsAPowerOfTheDimension()
    {
        Assert.Equal(2L, Value(CobordismMorphism.Circle));
        Assert.Equal(4L, Value(CobordismMorphism.Circle.Beside(CobordismMorphism.Circle)));
        Assert.Equal([1L, 0L, 0L, 1L], CobordismVectorTqft<ModuloSeven>.MapMorphism(CobordismMorphism.Cap).Entries);
        Assert.Equal(
            [1L, 0L, 0L, 0L, 0L, 0L, 1L, 0L, 0L, 1L, 0L, 0L, 0L, 0L, 0L, 1L],
            CobordismVectorTqft<ModuloSeven>.MapMorphism(CobordismMorphism.Swap).Entries);

        static long Value(CobordismMorphism closed) => Assert.Single(CobordismVectorTqft<ModuloSeven>.MapMorphism(closed).Entries);
    }

    // Any arcs at all: gluing is associative with the cylinders as identities, and the theory turns it into the
    // product of matrices and disjoint union into their tensor product.
    [Fact]
    public void Theory_OfRandomCobordisms_IsAMonoidalFunctor()
    {
        var random = new Random(20261224);

        for (var round = 0; round < 200; round++)
        {
            var sizes = Enumerable.Range(0, 4).Select(_ => (2 * random.Next(0, 3)) + (round % 2)).ToArray();
            var first = Random(random, sizes[0], sizes[1]);
            var second = Random(random, sizes[1], sizes[2]);
            var third = Random(random, sizes[2], sizes[3]);
            var small = Random(random, round % 2, 2 + (round % 2));

            Assert.Equal(first.Then(second).Then(third), first.Then(second.Then(third)));
            Assert.Equal(first, CobordismMorphism.Identity(sizes[0]).Then(first));
            Assert.Equal(first, first.Then(CobordismMorphism.Identity(sizes[1])));
            Assert.Equal(
                Matrix(first.Then(second)),
                FiniteFieldVectorCategory<ModuloSeven>.Compose(Matrix(second), Matrix(first)));
            Assert.Equal(
                Matrix(first.Beside(small)),
                FiniteFieldVectorCategory<ModuloSeven>.TensorMorphism(Matrix(first), Matrix(small)));
        }

        static FiniteFieldMatrix Matrix(CobordismMorphism morphism) => CobordismVectorTqft<ModuloSeven>.MapMorphism(morphism);
    }

    private static CobordismMorphism Random(Random random, int source, int target)
    {
        var points = Enumerable.Range(0, source + target).ToArray();
        random.Shuffle(points);
        var partners = new int[points.Length];

        for (var index = 0; index < points.Length; index += 2)
        {
            partners[points[index]] = points[index + 1];
            partners[points[index + 1]] = points[index];
        }

        return new CobordismMorphism(source, target, partners, random.Next(3));
    }

    // Arcs one inside another: the first point with the last, the second with the one before it.
    private static CobordismMorphism Nested(int points) =>
        new(0, points, [.. Enumerable.Range(0, points).Select(point => points - 1 - point)]);

    private static CobordismMorphism Reversed(CobordismMorphism fromNothing) =>
        new(fromNothing.TargetBoundary, 0, fromNothing.Partners);
}
