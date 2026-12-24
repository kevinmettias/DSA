using DSAExperimentation.Domain.Mathematics.Algebra.Lie;
using DSAExperimentation.Domain.Mathematics.Algebra.Modules;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Presentations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Monoids.Groups.Presentations;

public sealed class GroupPresentationTests
{
    // (ab)² = a³ = b⁵ presents the binary icosahedral group, of order 120. It is its own commutator subgroup, so its
    // abelian quotient is trivial; the sphere modulo it is Poincaré's homology sphere.
    private static readonly GroupPresentation BinaryIcosahedral = new(2, [1, 2, 1, 2, -1, -1, -1], [1, 1, 1, -2, -2, -2, -2, -2]);

    public static TheoryData<int, int[][], int, AbelianInvariants> KnownGroups => new()
    {
        { 0, [], 1, new(0, []) },
        { 1, [[1, 1, 1, 1, 1, 1]], 6, new(0, [6]) },
        { 2, [[1, 1], [2, 2, 2], [1, 2, 1, 2]], 6, new(0, [2]) },
        { 2, [[1, 1], [2, 2, 2], [1, 2, 1, 2, 1, 2]], 12, new(0, [3]) },
        { 2, [[1, 1], [2, 2, 2], [1, 2, 1, 2, 1, 2, 1, 2]], 24, new(0, [2]) },
        { 2, [[1, 1], [2, 2, 2], [1, 2, 1, 2, 1, 2, 1, 2, 1, 2]], 60, new(0, []) },
        { 2, [[1, 1, -2, -2], [1, 2, 1, -2]], 8, new(0, [2, 2]) },
        { 2, [[1, 1, 1, 1], [2, 2, 2, 2, 2, 2], [1, 2, -1, -2]], 24, new(0, [2, 12]) },
        { 2, [[-1, 2, 1, -2, -2], [-2, 1, 2, -1, -1]], 1, new(0, []) },
    };

    // Cyclic, dihedral, the rotations of the regular solids, the quaternions, a product, and a presentation of the trivial
    // group that does not look like one.
    [Theory]
    [MemberData(nameof(KnownGroups))]
    public void Order_OfAKnownGroup_IsItsOrder(int generators, int[][] relators, int order, AbelianInvariants abelian)
    {
        var group = new GroupPresentation(generators, relators);

        Assert.Equal(order, group.Order(2000));
        Assert.Equal(abelian, group.Abelianization());
    }

    [Fact]
    public void BinaryIcosahedralGroup_HasOrder120AndNoAbelianQuotient()
    {
        Assert.Equal(120, BinaryIcosahedral.Order(5000));
        Assert.Equal(new AbelianInvariants(0, []), BinaryIcosahedral.Abelianization());
        Assert.Equal(12, BinaryIcosahedral.Cosets([[2]], 5000)?.Count);
    }

    // The table has to be an action of the group on the cosets: it satisfies the relators, reaches every coset, and the
    // words of the subgroup keep the first one in place.
    [Fact]
    public void Cosets_AreAnActionOfTheGroup()
    {
        var symmetric = new GroupPresentation(3, [1, 1], [2, 2], [3, 3], [1, 2, 1, 2, 1, 2], [2, 3, 2, 3, 2, 3], [1, 3, 1, 3]);

        foreach (var (group, subgroup, index) in new (GroupPresentation, int[][], int)[]
            { (symmetric, [], 24), (symmetric, [[1], [2]], 4), (symmetric, [[1, 2, 3]], 6), (BinaryIcosahedral, [[1]], 20) })
        {
            var cosets = group.Cosets(subgroup, 5000);
            Assert.NotNull(cosets);
            Assert.Equal(index, cosets.Count);
            Assert.All(group.Relators, relator => Assert.All(Enumerable.Range(0, index), coset => Assert.Equal(coset, Along(cosets, coset, relator))));
            Assert.All(subgroup, word => Assert.Equal(0, Along(cosets, 0, word)));

            var reached = new HashSet<int> { 0 };
            for (var step = 0; step < index; step++)
            {
                reached.UnionWith([.. reached.SelectMany(coset => cosets.Generators.Select(generator => generator.Apply(coset)))]);
            }

            Assert.Equal(index, reached.Count);
        }
    }

    // Reflections in the walls of a chamber present the Weyl group: two of them generate a dihedral group whose order the
    // Cartan matrix gives. The orders come from products of degrees in one place and from numbering cosets in the other.
    [Theory]
    [InlineData("A3", 24)]
    [InlineData("B3", 48)]
    [InlineData("D4", 192)]
    [InlineData("F4", 1152)]
    [InlineData("G2", 12)]
    public void CoxeterPresentation_HasTheOrderOfTheWeylGroup(string type, int order)
    {
        var cartan = type switch
        {
            "A3" => CartanMatrix.A(3),
            "B3" => CartanMatrix.B(3),
            "D4" => CartanMatrix.D(4),
            "F4" => CartanMatrix.F4(),
            _ => CartanMatrix.G2(),
        };
        var rank = cartan.Rank;
        List<int[]> relators = [.. Enumerable.Range(1, rank).Select(letter => (int[])[letter, letter])];
        for (var i = 0; i < rank; i++)
        {
            for (var j = 0; j < i; j++)
            {
                var turns = (cartan[i, j] * cartan[j, i]) switch { 0 => 2, 1 => 3, 2 => 4, _ => 6 };
                relators.Add([.. Enumerable.Repeat<int[]>([i + 1, j + 1], turns).SelectMany(pair => pair)]);
            }
        }

        Assert.Equal(order, new GroupPresentation(rank, relators).Order(20000));
        Assert.Equal(order, new RootSystem(cartan).WeylGroupOrder());
    }

    [Fact]
    public void Order_OfAnInfiniteGroup_IsNotFoundWithinAnyLimit()
    {
        var free = new GroupPresentation(2);
        var infiniteDihedral = new GroupPresentation(2, [1, 1], [2, 2]);

        Assert.Null(free.Order(1000));
        Assert.Null(infiniteDihedral.Order(1000));
        Assert.Equal(2, infiniteDihedral.Cosets([[1, 2]], 1000)?.Count);
        Assert.Equal(new AbelianInvariants(2, []), free.Abelianization());
        Assert.Null(BinaryIcosahedral.Order(50));
    }

    [Fact]
    public void Constructor_LetterWithoutAGenerator_Throws()
    {
        Assert.Throws<ArgumentException>(() => new GroupPresentation(2, [1, 3]));
        Assert.Throws<ArgumentException>(() => new GroupPresentation(2, [0]));
    }

    private static int Along(CosetTable cosets, int coset, int[] word) => word.Aggregate(coset, (place, letter) =>
        (letter > 0 ? cosets.Generators[letter - 1] : cosets.Generators[-letter - 1].Inverse()).Apply(place));
}
