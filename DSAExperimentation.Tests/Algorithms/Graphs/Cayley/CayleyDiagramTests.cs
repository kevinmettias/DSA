using DSAExperimentation.Algorithms.Graphs.Cayley;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Cayley;

// The Cayley graph of S3 with two involutive transposition generators and the radius-2 ball of the
// free group F2: S3 is the six-cycle with growth 1,2,2,1 and word length 2 for a 3-cycle; F2 has
// growth 1,4,12, word length 2 for ab and word length 0 after aA reduces; the free-group ball is
// 0-hyperbolic and S3 passes the finite four-point check with delta 1.
public sealed class CayleyDiagramTests
{
    [Fact]
    public void S3CayleyGraph_HasExpectedGrowthAndWordLengths()
    {
        var group = new S3Group();
        var diagram = CayleyDiagram<Permutation>.Ball(group, 3);

        Assert.Equal(6, diagram.Elements.Count);
        Assert.Equal([1, 2, 2, 1], CayleyGeometry.GrowthSeries(diagram, group.Identity));
        Assert.Equal(2, diagram.WordLength(group.Identity, Permutation.FromCycles(3, [0, 1, 2])));
        Assert.Equal(1, diagram.WordLength(group.Identity, Permutation.FromCycles(3, [0, 1])));
        Assert.Equal(0, diagram.WordLength(group.Identity, group.Identity));
    }

    [Fact]
    public void FreeGroupBall_HasExpectedGrowthAndWordReduction()
    {
        var group = new FreeGroup();
        var diagram = CayleyDiagram<string>.Ball(group, 2);

        Assert.Equal([1, 4, 12], CayleyGeometry.GrowthSeries(diagram, group.Identity));
        Assert.Equal(2, diagram.WordLength(group.Identity, "ab"));
        Assert.Equal(0, diagram.WordLength(group.Identity, group.Multiply("a", "A")));
        Assert.True(CayleyGeometry.IsDeltaHyperbolic(diagram, 0));
    }

    [Fact]
    public void S3CayleyGraph_SatisfiesFiniteHyperbolicityCheck() =>
        Assert.True(CayleyGeometry.IsDeltaHyperbolic(CayleyDiagram<Permutation>.Ball(new S3Group(), 2), 1));

    private readonly struct Three : IPermutationDegree
    {
        public static int Degree => 3;
    }

    private sealed class S3Group : ICayleyGroup<Permutation>
    {
        private static readonly Permutation[] Transpositions =
        [
            Permutation.FromCycles(3, [0, 1]),
            Permutation.FromCycles(3, [1, 2]),
        ];

        public Permutation Identity => Permutation.Identity(3);

        public IReadOnlyList<Permutation> Generators => Transpositions;

        public Permutation Multiply(Permutation left, Permutation right) => left.After(right);

        public Permutation Inverse(Permutation element) => element.Inverse();
    }

    private sealed class FreeGroup : ICayleyGroup<string>
    {
        private static readonly string[] Letters = ["a", "A", "b", "B"];

        public string Identity => string.Empty;

        public IReadOnlyList<string> Generators => Letters;

        public string Multiply(string left, string right) => Reduce(left + right);

        public string Inverse(string element)
        {
            var inverse = new char[element.Length];

            for (var index = 0; index < element.Length; index++)
            {
                inverse[index] = char.IsUpper(element[index])
                    ? char.ToLowerInvariant(element[index])
                    : char.ToUpperInvariant(element[index]);
            }

            Array.Reverse(inverse);
            return new string(inverse);
        }

        private static string Reduce(string word)
        {
            var reduced = new System.Text.StringBuilder();

            foreach (var letter in word)
            {
                if (reduced.Length > 0 && char.ToLowerInvariant(reduced[^1]) == char.ToLowerInvariant(letter)
                    && reduced[^1] != letter)
                {
                    reduced.Length--;
                }
                else
                {
                    reduced.Append(letter);
                }
            }

            return reduced.ToString();
        }
    }
}
