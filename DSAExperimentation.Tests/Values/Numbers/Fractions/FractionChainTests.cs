using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
using DSAExperimentation.Domain.Mathematics.Measure;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Adjacency;
using DSAExperimentation.Tests.Operations.Fixtures;
using DSAExperimentation.Values.Numbers;
using DSAExperimentation.Values.Numbers.Fractions;
using DSAExperimentation.Values.Numbers.Integers.Words;
using Integer = DSAExperimentation.Values.Numbers.Integers.Words.WordInteger<DSAExperimentation.Values.Numbers.Integers.Words.ArrayWords>;

namespace DSAExperimentation.Tests.Values.Numbers.Fractions;

using Exact = Fraction<Integer, Integer>;
using ExactSums = RingSemiring<Fraction<Integer, Integer>, Fraction<Integer, Integer>>;

// Numbers built from parts in the procedures the library already has: words make an integer, integers make a fraction,
// the fraction is a semiring, and the weighted step and the chains that repeat it take that semiring like any other.
public sealed partial class FractionChainTests
{
    private const int Steps = 40;

    // The compiler merges twenty nested struct strategies into one piece of code and leaves calls from the next one on.
    private const int DeepestMerged = 20;

    // None of these can be written exactly as a double, and no row adds up to exactly 1.
    private static readonly double[,] Weights = { { 0.1, 0.7, 0.2 }, { 0.3, 0.1, 0.6 }, { 1.1 / 3, 0.4, 0.7 / 3 } };

    [Fact]
    public void WeightedStep_OverFractionsFromWords_IsTheOneOverRational()
    {
        (int, int, Rational)[] edges = [(0, 1, new(1, 4)), (0, 1, new(1, 4)), (0, 2, new(1, 2)), (1, 2, Rational.One), (2, 2, new(-1, 3))];
        Rational[] start = [new(1, 2), new(1, 7), new(1, 4)];

        var expected = Step<RingSemiring<Rational, Rational>, Rational>(edges, start);
        var computed = Step<ExactSums, Exact>([.. edges.Select(edge => (edge.Item1, edge.Item2, Of(edge.Item3)))], [.. start.Select(Of)]);

        Assert.Equal(expected, computed.Select(ValueOf));
    }

    // The same chain twice, from the same doubles. Nothing is negative, so an entry passes through one product and at most
    // one addition for each state in every step, and that many roundings bound its relative error.
    [Fact]
    public void After_InFractionsAndInDoubles_AgreesWithinTheStatedError()
    {
        double[] start = [0.5, 0.3, 0.2];
        var states = start.Length;
        var rounded = MarkovChains.After(new Chain<FloatingPlusTimes<double>, double>(Weights, value => value), start, Steps);
        var exact = MarkovChains.After(new Chain<ExactSums, Exact>(Weights, Of), [.. start.Select(Of)], Steps);
        var allowed = ExactNumbers.Of(RoundingError.Accumulated(RoundingError.Unit<double>(), Steps * (states + 1)));
        var isRounded = false;

        for (var state = 0; state < states; state++)
        {
            var value = ValueOf(exact[state]);
            var difference = value - ExactNumbers.Of(rounded[state]);
            isRounded |= difference.Sign != 0;

            Assert.True((difference.Sign < 0 ? -difference : difference).CompareTo(allowed * value) <= 0, $"State {state} is off by more than stated.");
        }

        Assert.True(isRounded, "The doubles were exact, so nothing was compared.");
    }

    [Theory]
    [InlineData(typeof(Integer), 2)]
    [InlineData(typeof(Exact), 3)]
    [InlineData(typeof(ExactSums), 4)]
    public void Depth_OfTheComposition_IsRecordedAndMergedByTheCompiler(Type composition, int depth)
    {
        Assert.Equal(depth, Depth(composition));
        Assert.True(depth <= DeepestMerged);
    }

    private static int Depth(Type type) => 1 + type.GetGenericArguments().Select(Depth).DefaultIfEmpty(0).Max();

    private static TValue[] Step<TSemiring, TValue>((int From, int To, TValue Weight)[] edges, TValue[] start)
        where TSemiring : struct, ISemiring<TValue>
    {
        var leaving = edges.ToLookup(edge => edge.From, edge => (edge.Weight, edge.To));
        WeightedAdjacencyArray<TValue> adjacency = new([.. Enumerable.Range(0, start.Length).Select(from => leaving[from].ToList())]);

        return WeightedStep.Over<TSemiring, TValue, ListEdges<int, TValue>, WeightedAdjacencyArray<TValue>>(adjacency, start, start.Length);
    }

    private static Exact Of(Rational value) =>
        new(WordIntegers.Of<ArrayWords>(value.Numerator), WordIntegers.Of<ArrayWords>(value.Denominator));

    private static Exact Of(double value) => Of(ExactNumbers.Of(value));

    private static Rational ValueOf(Exact value) => new(WordIntegers.ValueOf(value.Numerator), WordIntegers.ValueOf(value.Denominator));

    private sealed class Chain<TSemiring, TValue>(double[,] weights, Func<double, TValue> convert) : IMarkovChain<TSemiring, TValue>
        where TSemiring : struct, IRoundedSemiring<TValue>
    {
        public int StateCount => weights.GetLength(0);

        public TValue Transition(int from, int to) => convert(weights[from, to]);
    }
}
