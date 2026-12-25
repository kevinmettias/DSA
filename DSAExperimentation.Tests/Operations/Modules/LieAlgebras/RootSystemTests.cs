using System.Numerics;
using DSAExperimentation.Operations.Modules.LieAlgebras;
using DSAExperimentation.Transformations.LinearMaps;
using DSAExperimentation.Transformations.LinearMaps.Elimination;
using DSAExperimentation.Transformations.LinearMaps.Groups;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Tests.Operations.Modules.LieAlgebras;

// The values are those of the tables at the end of Bourbaki, Groups and Lie Algebras, chapters 4 to 6.
public sealed class RootSystemTests
{
    public static TheoryData<string, int, string, long> Tables => new()
    {
        { "A1", 3, "1", 2 },
        { "A4", 24, "1 2 3 4", 120 },
        { "B3", 21, "1 3 5", 48 },
        { "C4", 36, "1 3 5 7", 384 },
        { "D4", 28, "1 3 3 5", 192 },
        { "D5", 45, "1 3 4 5 7", 1_920 },
        { "E6", 78, "1 4 5 7 8 11", 51_840 },
        { "E7", 133, "1 5 7 9 11 13 17", 2_903_040 },
        { "E8", 248, "1 7 11 13 17 19 23 29", 696_729_600 },
        { "F4", 52, "1 5 7 11", 1_152 },
        { "G2", 14, "1 5", 12 },
    };

    [Theory]
    [MemberData(nameof(Tables))]
    public void Roots_ReproduceThePublishedTables(string type, int dimension, string exponents, long weylOrder)
    {
        var roots = new RootSystem(Matrix(type));

        Assert.Equal(dimension, roots.AlgebraDimension);
        Assert.Equal(exponents, string.Join(' ', roots.Exponents()));
        Assert.Equal(weylOrder, roots.WeylGroupOrder());
        // The Lie algebra is a representation of itself, with the highest root as its highest weight.
        Assert.Equal(dimension, roots.RepresentationDimension(roots.Weight(roots.HighestRoot)));
    }

    [Fact]
    public void HighestRoots_AreThePublishedOnes()
    {
        Assert.Equal([2, 3, 4, 6, 5, 4, 3, 2], new RootSystem(CartanMatrix.E(8)).HighestRoot);
        Assert.Equal([2, 3, 4, 2], new RootSystem(CartanMatrix.F4()).HighestRoot);
        Assert.Equal([3, 2], new RootSystem(CartanMatrix.G2()).HighestRoot);
        Assert.Equal([1, 2, 2], new RootSystem(CartanMatrix.B(3)).HighestRoot);
        Assert.Equal([2, 2, 1], new RootSystem(CartanMatrix.C(3)).HighestRoot);
    }

    [Theory]
    [InlineData("A3", "0 1 0", 6)]
    [InlineData("B3", "1 0 0", 7)]
    [InlineData("B3", "0 0 1", 8)]
    [InlineData("C3", "1 0 0", 6)]
    [InlineData("D4", "1 0 0 0", 8)]
    [InlineData("D4", "0 0 1 0", 8)]
    [InlineData("D4", "0 0 0 1", 8)]
    [InlineData("G2", "1 0", 7)]
    [InlineData("G2", "2 0", 27)]
    [InlineData("F4", "0 0 0 1", 26)]
    [InlineData("E6", "1 0 0 0 0 0", 27)]
    [InlineData("E7", "0 0 0 0 0 0 1", 56)]
    [InlineData("A2", "3 0", 10)]
    public void Representations_HaveTheirPublishedDimensions(string type, string highest, int dimension)
    {
        var roots = new RootSystem(Matrix(type));
        int[] weight = [.. highest.Split(' ').Select(int.Parse)];

        Assert.Equal(dimension, roots.RepresentationDimension(weight));
        Assert.Equal(dimension, roots.WeightMultiplicities(weight).Sum(entry => entry.Multiplicity));
    }

    // In the algebra acting on itself every root has a space of dimension 1, and the weight 0 one of the rank's dimension.
    [Theory]
    [InlineData("A3")]
    [InlineData("B2")]
    [InlineData("C3")]
    [InlineData("D4")]
    [InlineData("F4")]
    [InlineData("G2")]
    public void AdjointWeights_AreTheRootsAndTheRankAtZero(string type)
    {
        var roots = new RootSystem(Matrix(type));
        var weights = roots.WeightMultiplicities(roots.Weight(roots.HighestRoot));

        Assert.Equal(roots.Rank, weights.Single(entry => entry.Weight.All(value => value == 0)).Multiplicity);
        Assert.Equal(2 * roots.PositiveRoots.Count, weights.Count(entry => entry.Multiplicity == 1 && entry.Weight.Any(value => value != 0)));
    }

    // The Weyl group moves the weight with all numbers 1 to as many places as it has elements, and permutes the weights
    // of a representation.
    [Theory]
    [InlineData("A3", 24)]
    [InlineData("B3", 48)]
    [InlineData("D4", 192)]
    [InlineData("F4", 1_152)]
    [InlineData("G2", 12)]
    public void WeylGroup_HasOneImageOfTheRegularWeightForEachElement(string type, int order)
    {
        var roots = new RootSystem(Matrix(type));

        Assert.Equal(order, roots.Orbit([.. Enumerable.Repeat(1, roots.Rank)]).Count);
        Assert.Equal(new BigInteger(order), roots.WeylGroupOrder());
    }

    [Fact]
    public void Multiplicities_AreTheSameAlongAnOrbit()
    {
        var roots = new RootSystem(CartanMatrix.B(2));
        var weights = roots.WeightMultiplicities([2, 2]).ToDictionary(entry => string.Join(',', entry.Weight), entry => entry.Multiplicity);

        Assert.Equal(roots.RepresentationDimension([2, 2]), weights.Values.Sum());
        Assert.All(weights, entry => Assert.All(
            roots.Orbit([.. entry.Key.Split(',').Select(int.Parse)]), image => Assert.Equal(entry.Value, weights[string.Join(',', image)])));
        Assert.True(weights.Values.Max() > 1);
    }

    // The determinants of the Cartan matrices are the orders of the centers of the simply connected groups.
    [Theory]
    [InlineData("A4", 5)]
    [InlineData("B3", 2)]
    [InlineData("C3", 2)]
    [InlineData("D5", 4)]
    [InlineData("E6", 3)]
    [InlineData("E7", 2)]
    [InlineData("E8", 1)]
    [InlineData("F4", 1)]
    [InlineData("G2", 1)]
    public void CartanDeterminants_AreThePublishedOnes(string type, int determinant)
    {
        var cartan = Matrix(type);
        Rational[] entries =
            [.. from row in Enumerable.Range(0, cartan.Rank) from column in Enumerable.Range(0, cartan.Rank) select (Rational)cartan[row, column]];

        Assert.Equal((Rational)determinant, RingDeterminant<Rational, Rational>.Of(entries, cartan.Rank));
    }

    // The matrix algebras have the dimensions of A(2), B(2), C(2) and D(3), whose roots are found without any matrix.
    [Fact]
    public void ClassicalAlgebras_HaveTheDimensionsOfTheirRootSystems()
    {
        Assert.Equal(SpecialLinearGroup<Rational, Rational, Three>.Basis.Length, new RootSystem(CartanMatrix.A(2)).AlgebraDimension);
        Assert.Equal(SpecialOrthogonalGroup<Rational, Rational, Five>.Basis.Length, new RootSystem(CartanMatrix.B(2)).AlgebraDimension);
        Assert.Equal(SymplecticGroup<Rational, Rational, Three>.Basis.Length, new RootSystem(CartanMatrix.C(3)).AlgebraDimension);
        Assert.Equal(SpecialOrthogonalGroup<Rational, Rational, Six>.Basis.Length, new RootSystem(CartanMatrix.D(3)).AlgebraDimension);
    }

    [Fact]
    public void DynkinDiagrams_AreTheirPublishedGraphs()
    {
        var path = new DynkinDiagram(CartanMatrix.A(3));
        var branched = new DynkinDiagram(CartanMatrix.D(4));

        Assert.Equal([1], Neighbours(path, 0));
        Assert.Equal([0, 2], Neighbours(path, 1));
        Assert.Equal([0, 2, 3], Neighbours(branched, 1));
        Assert.Equal([2, 4, 1], Neighbours(new DynkinDiagram(CartanMatrix.E(8)), 3).OrderBy(node => node == 1).ToArray());
        Assert.Equal(2, new DynkinDiagram(CartanMatrix.F4()).Bonds(1, 2));
        Assert.Equal(3, new DynkinDiagram(CartanMatrix.G2()).Bonds(0, 1));
        Assert.Equal((2, 1), (CartanMatrix.B(3).SquaredLength(0), CartanMatrix.B(3).SquaredLength(2)));
        Assert.Equal((1, 2), (CartanMatrix.C(3).SquaredLength(0), CartanMatrix.C(3).SquaredLength(2)));
    }

    // A ring of three roots at 120 degrees, a triple bond next to another bond, and a bond of four lines leave the finite
    // systems. Two roots at right angles are a system of two parts.
    [Fact]
    public void CartanMatrix_RefusesWhatNoFiniteSystemHas()
    {
        Assert.Throws<ArgumentException>(() => new CartanMatrix([[2, -1, -1], [-1, 2, -1], [-1, -1, 2]]));
        Assert.Throws<ArgumentException>(() => new CartanMatrix([[2, -3, 0], [-1, 2, -1], [0, -1, 2]]));
        Assert.Throws<ArgumentException>(() => new CartanMatrix([[2, -2], [-2, 2]]));
        Assert.Throws<ArgumentException>(() => new CartanMatrix([[2, -1], [0, 2]]));
        Assert.Throws<ArgumentException>(() => new CartanMatrix([[1]]));

        var parts = new RootSystem(new CartanMatrix([[2, 0], [0, 2]]));
        Assert.Equal(6, parts.AlgebraDimension);
        Assert.Equal(4, parts.WeylGroupOrder());
        Assert.Throws<InvalidOperationException>(() => parts.HighestRoot);
    }

    private static CartanMatrix Matrix(string type)
    {
        var rank = type[1] - '0';
        return type[0] switch
        {
            'A' => CartanMatrix.A(rank),
            'B' => CartanMatrix.B(rank),
            'C' => CartanMatrix.C(rank),
            'D' => CartanMatrix.D(rank),
            'E' => CartanMatrix.E(rank),
            'F' => CartanMatrix.F4(),
            _ => CartanMatrix.G2(),
        };
    }

    private static int[] Neighbours(DynkinDiagram diagram, int node)
    {
        var children = diagram.Successors(node);
        return [.. Enumerable.Range(0, children.Count).Select(children.Get)];
    }

    private readonly struct Three : IMatrixSize
    {
        public static int Size => 3;
    }

    private readonly struct Five : IMatrixSize
    {
        public static int Size => 5;
    }

    private readonly struct Six : IMatrixSize
    {
        public static int Size => 6;
    }
}
