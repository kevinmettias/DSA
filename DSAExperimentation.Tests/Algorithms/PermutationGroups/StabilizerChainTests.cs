using System.Numerics;
using DSAExperimentation.Algorithms.PermutationGroups;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Tests.Algorithms.PermutationGroups;

// Groups whose orders are known: the symmetric groups n!, an alternating group n!/2, cyclic and
// dihedral groups, and the trivial group; membership telling an odd permutation from the alternating
// group; and random generator sets of small degree whose order matches closing them by brute force.
public sealed partial class StabilizerChainTests
{
    private const int RandomSets = 150;

    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 2)]
    [InlineData(3, 6)]
    [InlineData(4, 24)]
    [InlineData(5, 120)]
    [InlineData(7, 5040)]
    public void Order_SymmetricGroup_IsNFactorial(int degree, int expected)
    {
        var chain = new StabilizerChain(degree, [Transposition(degree), Cycle(degree)]);

        Assert.Equal(new BigInteger(expected), chain.Order);
    }

    [Fact]
    public void Order_AlternatingGroupOfDegreeFive_IsSixty()
    {
        var chain = new StabilizerChain(5, [Permutation.FromCycles(5, [0, 1, 2]), Cycle(5)]);

        Assert.Equal(new BigInteger(60), chain.Order);
        Assert.False(chain.Contains(Transposition(5)));
        Assert.True(chain.Contains(Permutation.FromCycles(5, [2, 3, 4])));
    }

    [Theory]
    [InlineData(6)]
    [InlineData(9)]
    public void Order_CyclicAndDihedral_AreNAndTwoN(int degree)
    {
        var reflection = Permutation.FromImages([.. Enumerable.Range(0, degree).Select(point => (degree - point) % degree)]);

        Assert.Equal(new BigInteger(degree), new StabilizerChain(degree, [Cycle(degree)]).Order);
        Assert.Equal(new BigInteger(2 * degree), new StabilizerChain(degree, [Cycle(degree), reflection]).Order);
    }

    [Fact]
    public void Order_NoGenerators_IsOne()
    {
        var chain = new StabilizerChain(4, []);

        Assert.Equal(BigInteger.One, chain.Order);
        Assert.True(chain.Contains(Permutation.Identity(4)));
        Assert.False(chain.Contains(Cycle(4)));
    }

    [Fact]
    public void OrbitSizes_SymmetricGroupOfDegreeFour_AreFourThreeTwoOne() =>
        Assert.Equal([4, 3, 2, 1], new StabilizerChain(4, [Transposition(4), Cycle(4)]).OrbitSizes);

    [Fact]
    public void Contains_APermutationOfAnotherDegree_IsFalse() =>
        Assert.False(new StabilizerChain(4, [Cycle(4)]).Contains(Permutation.Identity(5)));

    [Fact]
    public void Constructor_AGeneratorOfAnotherDegree_Throws() =>
        Assert.Throws<ArgumentException>(() => new StabilizerChain(4, [Cycle(5)]));

    [Fact]
    public void Order_RandomGenerators_MatchesClosingThemByBruteForce()
    {
        var random = new Random(1991);

        for (var trial = 0; trial < RandomSets; trial++)
        {
            var degree = random.Next(1, 7);
            var generators = Enumerable.Range(0, random.Next(0, 3)).Select(_ => RandomPermutation(random, degree)).ToArray();
            var closure = Closure(degree, generators);
            var chain = new StabilizerChain(degree, generators);

            Assert.Equal(new BigInteger(closure.Count), chain.Order);
            Assert.All(closure, element => Assert.True(chain.Contains(element)));
        }
    }

    private static Permutation Transposition(int degree) =>
        degree < 2 ? Permutation.Identity(degree) : Permutation.FromCycles(degree, [0, 1]);

    private static Permutation Cycle(int degree) =>
        Permutation.FromImages([.. Enumerable.Range(0, degree).Select(point => (point + 1) % degree)]);

    private static Permutation RandomPermutation(Random random, int degree)
    {
        var images = Enumerable.Range(0, degree).ToArray();
        random.Shuffle(images);
        return Permutation.FromImages(images);
    }

    // Every product of the generators, found breadth first from the identity.
    private static HashSet<Permutation> Closure(int degree, Permutation[] generators)
    {
        var found = new HashSet<Permutation> { Permutation.Identity(degree) };
        var pending = new Queue<Permutation>(found);

        while (pending.TryDequeue(out var element))
        {
            foreach (var generator in generators)
            {
                var product = generator.After(element);

                if (found.Add(product))
                {
                    pending.Enqueue(product);
                }
            }
        }

        return found;
    }
}
