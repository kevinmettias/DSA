using DSAExperimentation.Operations.Modules.Free;
using DSAExperimentation.Transformations.LinearMaps.ChainComplexes;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.ChainComplexes;

// The minimal model of S^2 has rational homotopy ranks 1 in degree 2 and 1 in degree 3; S^3 has
// rank 1 only in degree 3; and the wedge S^2 ∨ S^3 has ranks 1 in degree 2, 2 in degree 3 and 1
// in degree 4, matching the free graded Lie brackets [x,x] and [x,y].
public sealed class MinimalModelTests
{
    [Fact]
    public void SphereS2_HasPi2AndPi3()
    {
        var model = SullivanMinimalModels.Sphere(2);

        Assert.Equal(1, model.RankAt(2));
        Assert.Equal(1, model.RankAt(3));
        Assert.Equal(0, model.RankAt(4));
    }

    [Fact]
    public void SphereS3_HasOnlyPi3()
    {
        var model = SullivanMinimalModels.Sphere(3);

        Assert.Equal(0, model.RankAt(2));
        Assert.Equal(1, model.RankAt(3));
        Assert.Equal(0, model.RankAt(4));
        Assert.Equal(0, model.RankAt(5));
    }

    [Fact]
    public void WedgeS2S3_HasFreeLieRanks()
    {
        var model = SullivanMinimalModels.Wedge(2, 3);

        Assert.Equal(1, model.RankAt(2));
        Assert.Equal(2, model.RankAt(3));
        Assert.Equal(1, model.RankAt(4));
    }

    [Fact]
    public void FreeGradedLie_SingleOddGenerator_HasTwoBrackets()
    {
        var dimensions = SullivanMinimalModels.FreeGradedLieDimensions([1], 4);

        Assert.Equal(1, dimensions[1]);
        Assert.Equal(1, dimensions[2]);
        Assert.False(dimensions.ContainsKey(3));
        Assert.False(dimensions.ContainsKey(4));
    }

    // The two ways to the ranks have nothing in common but the answer.
    [Theory]
    [InlineData(new[] { 2 }, 7)]
    [InlineData(new[] { 3 }, 9)]
    [InlineData(new[] { 4 }, 9)]
    [InlineData(new[] { 2, 2 }, 6)]
    [InlineData(new[] { 2, 3 }, 7)]
    [InlineData(new[] { 3, 3 }, 9)]
    [InlineData(new[] { 2, 3, 5 }, 6)]
    public void Of_SpheresAtOnePoint_HasTheRanksOfTheFreeLieAlgebra(int[] dimensions, int maxDegree)
    {
        var model = SullivanMinimalModels.Of(FiniteCochainAlgebra.Spheres(dimensions), maxDegree);
        var brackets = SullivanMinimalModels.FreeGradedLieDimensions([.. dimensions.Select(dimension => dimension - 1)], maxDegree - 1);

        Assert.All(Enumerable.Range(2, maxDegree - 1), degree => Assert.Equal(brackets.GetValueOrDefault(degree - 1), model.RankAt(degree)));
    }

    // The sphere S^(2n+1) lies over CP^n with a circle for each point, so CP^n has π₂ of rank 1 and otherwise the homotopy of
    // that sphere. A product of spaces has the homotopy of both.
    [Fact]
    public void Of_ProjectiveSpacesAndProducts_HasTheKnownRanks()
    {
        var plane = SullivanMinimalModels.Of(FiniteCochainAlgebra.TruncatedPolynomials(2, 3), 8);
        Assert.Equal([2, 5], plane.Generators.Select(generator => generator.Degree));
        Assert.Equal("\0\0\0", Assert.Single(plane.Generators[1].Differential.Terms).Key);

        Assert.Equal([4, 11], Degrees(FiniteCochainAlgebra.TruncatedPolynomials(4, 3), 12));
        Assert.Equal([2, 2, 3, 3], Degrees(FiniteCochainAlgebra.Spheres(2).Tensor(FiniteCochainAlgebra.Spheres(2)), 7));
        Assert.Equal([2, 3, 3], Degrees(FiniteCochainAlgebra.Spheres(2).Tensor(FiniteCochainAlgebra.Spheres(3)), 7));
        Assert.Equal([3, 5], Degrees(FiniteCochainAlgebra.Spheres(3).Tensor(FiniteCochainAlgebra.Spheres(5)), 9));
    }

    // For a simply connected closed 4-manifold with b middle classes the enveloping algebra of the loop space has the
    // dimensions of 1/(1 − bt + t²). For b = 3 they are 1, 3, 8, 21, 55, which makes the ranks 3, 5, 5 and 10. Which form the
    // manifold has makes no difference, as long as it is not degenerate.
    [Fact]
    public void Of_ClosedFourManifolds_DependsOnTheNumberOfClassesOnly()
    {
        static int[] Ranks(FiniteCochainAlgebra algebra)
        {
            var model = SullivanMinimalModels.Of(algebra, 5);
            return [.. Enumerable.Range(2, 4).Select(model.RankAt)];
        }

        Assert.Equal([3, 5, 5, 10], Ranks(FiniteCochainAlgebra.OfIntersectionForm(2, [[1, 0, 0], [0, 1, 0], [0, 0, 1]])));
        Assert.Equal([3, 5, 5, 10], Ranks(FiniteCochainAlgebra.OfIntersectionForm(2, [[0, 1, 0], [1, 0, 0], [0, 0, -1]])));
        Assert.Equal([2, 2, 0, 0], Ranks(FiniteCochainAlgebra.OfIntersectionForm(2, [[1, 0], [0, 1]])));
        Assert.Equal([1, 0, 0, 1], Ranks(FiniteCochainAlgebra.OfIntersectionForm(2, [[1]])));
    }

    // Three odd elements x, y, z with dz = xy are a minimal model already. Their cohomology alone does not know z, whose traces
    // are Massey products, so another space has the same cohomology and other homotopy groups.
    [Fact]
    public void Of_AnAlgebraWithMasseyProducts_IsNotTheModelOfItsCohomology()
    {
        int[] odd = [3, 3, 5];
        var algebra = new FiniteCochainAlgebra(
            [.. Enumerable.Range(0, 8).Select(set => Enumerable.Range(0, 3).Sum(bit => (set >> bit & 1) * odd[bit]))],
            (left, right) => (left & right) != 0
                ? []
                : [(left | right, Enumerable.Range(0, 3).Sum(bit => (right >> bit & 1) * System.Numerics.BitOperations.PopCount((uint)(left >> bit + 1))) % 2 == 0 ? 1 : -1)],
            element => element == 4 ? [(3, 1)] : []);

        // x, y, xz, yz and xyz, with x·yz = xyz and y·xz = −xyz.
        var cohomology = new FiniteCochainAlgebra([0, 3, 3, 8, 8, 11], (left, right) => (Math.Min(left, right), Math.Max(left, right)) switch
        {
            (1, 4) => [(5, 1)],
            (2, 3) => [(5, -1)],
            _ => [],
        });

        Assert.True(algebra.SatisfiesLaws());
        Assert.True(cohomology.SatisfiesLaws());
        Assert.All(Enumerable.Range(0, 13), degree => Assert.Equal(cohomology.CohomologyDimension(degree), algebra.CohomologyDimension(degree)));
        Assert.Equal([3, 3, 5], Degrees(algebra, 9));
        Assert.Equal([3, 3, 5, 7, 7], Degrees(cohomology, 7));
    }

    // What defines the model: the same cohomology, and only products in the differentials.
    [Fact]
    public void Of_AnyOfThese_HasTheCohomologyOfTheAlgebraAndIsMinimal()
    {
        FiniteCochainAlgebra[] algebras =
        [
            FiniteCochainAlgebra.Spheres(2, 3),
            FiniteCochainAlgebra.TruncatedPolynomials(2, 4),
            FiniteCochainAlgebra.OfIntersectionForm(2, [[1, 0], [0, -1]]),
            FiniteCochainAlgebra.OfIntersectionForm(3, [[0, 1], [-1, 0]]),
            FiniteCochainAlgebra.TruncatedPolynomials(2, 3).Tensor(FiniteCochainAlgebra.Spheres(3)),
        ];

        foreach (var algebra in algebras)
        {
            var model = SullivanMinimalModels.Of(algebra, 7);

            Assert.True(algebra.SatisfiesLaws());
            Assert.All(Enumerable.Range(0, 8), degree => Assert.Equal(algebra.CohomologyDimension(degree), model.CohomologyDimension(degree)));
            Assert.All(model.Generators, generator => Assert.All(generator.Differential.Terms.Keys, word => Assert.True(word.Length > 1)));
        }
    }

    [Fact]
    public void SatisfiesLaws_WrongTables_AreRefused()
    {
        Assert.False(FiniteCochainAlgebra.OfIntersectionForm(2, [[0, 1], [-1, 0]]).SatisfiesLaws());
        Assert.False(FiniteCochainAlgebra.OfIntersectionForm(3, [[1]]).SatisfiesLaws());
        Assert.False(new FiniteCochainAlgebra([0, 2, 5], (left, right) => left == 1 && right == 1 ? [(2, 1)] : []).SatisfiesLaws());
        Assert.False(new FiniteCochainAlgebra([0, 2, 4, 5], (left, right) => left == 1 && right == 1 ? [(2, 1)] : [], form => form == 2 ? [(3, 1)] : []).SatisfiesLaws());
        Assert.False(new FiniteCochainAlgebra([0, 2, 3, 4], (_, _) => [], form => form < 1 || form > 2 ? [] : [(form + 1, 1)]).SatisfiesLaws());
        Assert.Throws<ArgumentException>(() => SullivanMinimalModels.Of(FiniteCochainAlgebra.Spheres(1), 3));
        Assert.Throws<ArgumentException>(() => new SullivanAlgebra().Add(2, FreeModule<string, Rational, Rational>.Of(string.Empty)));
    }

    private static IEnumerable<int> Degrees(FiniteCochainAlgebra algebra, int maxDegree) =>
        SullivanMinimalModels.Of(algebra, maxDegree).Generators.Select(generator => generator.Degree);
}
