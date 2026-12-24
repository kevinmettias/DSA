using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;
using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

// The laws of a complete set of projections, on every permutation of four points: each is idempotent, two different ones
// compose to zero, together they add up to the vector, and each commutes with the group.
public sealed partial class CharacterProjectionTests
{
    private static readonly double[] Vector = [3, -1, 4, 1.5];

    private static readonly Permutation[] Group = [.. Orders(4).Select(images => Permutation.FromImages(images))];

    // The characters of S4: trivial, sign, the two-dimensional one, the standard one, and the standard one times the sign.
    private static readonly Func<Permutation, int>[] Characters =
    [
        _ => 1,
        PermutationCycles.Sign,
        TwoDimensional,
        permutation => FixedPoints(permutation) - 1,
        permutation => (FixedPoints(permutation) - 1) * PermutationCycles.Sign(permutation),
    ];

    [Fact]
    public void Project_TheIrreduciblesOfS4_SplitTheVectorIntoItsParts()
    {
        double[][] parts = [.. Characters.Select(character => CharacterProjection.Project(Group, character, Vector))];

        AssertClose(Vector, [.. Enumerable.Range(0, 4).Select(point => parts.Sum(part => part[point]))]);

        for (var first = 0; first < parts.Length; first++)
        {
            for (var second = 0; second < parts.Length; second++)
            {
                AssertClose(first == second ? parts[first] : new double[4], CharacterProjection.Project(Group, Characters[second], parts[first]));
            }
        }
    }

    // Four permuted points hold the trivial representation, the mean, and the standard one, what is left; no others.
    [Fact]
    public void Project_PermutedPoints_HoldTheMeanAndTheRest()
    {
        var mean = Vector.Average();

        AssertClose([mean, mean, mean, mean], CharacterProjection.Project(Group, Characters[0], Vector));
        AssertClose([.. Vector.Select(value => value - mean)], CharacterProjection.Project(Group, Characters[3], Vector));
        AssertClose(new double[4], CharacterProjection.Project(Group, Characters[1], Vector));
    }

    [Fact]
    public void Project_CommutesWithTheGroup() =>
        Assert.All(Characters, character => Assert.All(Group, element => AssertClose(
            element.Apply<double>(CharacterProjection.Project(Group, character, Vector)),
            CharacterProjection.Project(Group, character, element.Apply<double>(Vector)))));

    [Fact]
    public void Project_NoGroupOrAnotherDegree_Throws()
    {
        Assert.Throws<ArgumentException>(() => CharacterProjection.Project([], _ => 1, Vector));
        Assert.Throws<ArgumentException>(() => CharacterProjection.Project([Permutation.Identity(3)], _ => 1, Vector));
    }

    private static int FixedPoints(Permutation permutation) => PermutationCycles.Of(permutation).Count(cycle => cycle.Length == 1);

    // 2 on the identity and the double transpositions, -1 on the three-cycles, 0 on the odd permutations.
    private static int TwoDimensional(Permutation permutation) =>
        PermutationCycles.Sign(permutation) < 0 ? 0 : FixedPoints(permutation) == 1 ? -1 : 2;

    private static IEnumerable<int[]> Orders(int count) => count == 0
        ? [[]]
        : Orders(count - 1).SelectMany(order => Enumerable.Range(0, count).Select(place => (int[])[.. order[..place], count - 1, .. order[place..]]));

    private static void AssertClose(double[] expected, double[] actual) =>
        Assert.All(expected.Zip(actual), pair => Assert.Equal(pair.First, pair.Second, 9));
}
