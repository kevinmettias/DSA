using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Adjacency;
using DSAExperimentation.Transformations.LinearMaps;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Tests.Relations.Graphs;

// Two relations one after the other. What the composition must mean is a step over the first and then one over the
// second, and that is what it is compared with; the shortest walk and the numbers of ways are worked out by hand.
public sealed class WeightedCompositionTests
{
    private const long Unreachable = long.MaxValue;

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void AComposition_IsTheTwoStepsTakenInTurn(int seed)
    {
        var (first, second) = (RandomEdges(4, 5, seed), RandomEdges(5, 3, seed + 100));
        Rational[] vector = [1, new(1, 2), -3, new(2, 5)];
        var composed = Composed<RingSemiring<Rational, Rational>, Rational>(first, second, 3);

        Assert.Equal(
            StepOver(second, StepOver(first, vector, 5), 3),
            WeightedStep<AlongEdges>.OfEveryPair<RingSemiring<Rational, Rational>, Rational, JaggedWeights<Rational>>(new(composed, 3), vector));
    }

    // From 0 the two ways to 0 cost 1 + 10 and 4 + 2, and nothing leads to 1.
    [Fact]
    public void OverMinPlus_ItIsTheShortestWalkOfTwoEdges()
    {
        List<(long, int)>[] first = [[(1, 0), (4, 1)], []];
        List<(long, int)>[] second = [[(10, 0)], [(2, 0)]];

        Assert.Equal([[6, Unreachable], [Unreachable, Unreachable]], Composed<MinPlus<long>, long>(first, second, 2));
    }

    // A relation written as edges, as a table and as one of each composes to the same.
    [Fact]
    public void TheWayARelationIsHeld_DoesNotMatter()
    {
        var (first, second) = (RandomEdges(4, 5, 7), RandomEdges(5, 3, 8));
        var (firstTable, secondTable) = (new ArrayWeights<Rational>(Table(first, 5)), new ArrayWeights<Rational>(Table(second, 3)));
        var expected = Composed<RingSemiring<Rational, Rational>, Rational>(first, second, 3);

        for (var source = 0; source < first.Length; source++)
        {
            Assert.Equal(expected[source], From<ListEdges<int, Rational>, MatrixRow<ArrayWeights<Rational>, Rational>, DenseWeights<ArrayWeights<Rational>, Rational>>(
                new(first[source]), new(secondTable)));
            Assert.Equal(expected[source], From<MatrixRow<ArrayWeights<Rational>, Rational>, ListEdges<int, Rational>, WeightedAdjacencyArray<Rational>>(
                new(firstTable, source), new(second)));
            Assert.Equal(expected[source], From<MatrixRow<ArrayWeights<Rational>, Rational>, MatrixRow<ArrayWeights<Rational>, Rational>, DenseWeights<ArrayWeights<Rational>, Rational>>(
                new(firstTable, source), new(secondTable)));
        }
    }

    // Two edges from 0 to 1 and two from 1 to 0 make four ways, and the one through 2 makes a fifth.
    [Fact]
    public void ParallelEdges_AreEachAWayOfTheirOwn()
    {
        List<(long, int)>[] edges = [[(2, 1), (3, 1), (1, 2)], [(5, 0), (7, 0)], [(11, 0)]];
        var ways = WeightedComposition.Ways<PlusTimes<long>, long, ListEdges<int, long>, ListEdges<int, long>, WeightedAdjacencyArray<long>>(
            new(edges[0]), new(edges)).ToList();

        Assert.Equal([(10, 0), (14, 0), (15, 0), (21, 0), (11, 0)], ways);
        Assert.Equal(ways.Sum(way => way.Weight), Composed<PlusTimes<long>, long>(edges, edges, 3)[0][0]);
    }

    // Weights need not commute. A shear and then a swap is (1 1; 1 0), and the other way round (0 1; 1 1).
    [Fact]
    public void AlongAWay_TheFirstWeightStaysOnTheLeft()
    {
        List<(int[], int)>[] shear = [[([1, 1, 0, 1], 0)]];
        List<(int[], int)>[] swap = [[([0, 1, 1, 0], 0)]];
        var way = Assert.Single(WeightedComposition
            .Ways<RingSemiring<MatrixRing<int, CheckedInteger<int>, Two>, int[]>, int[], ListEdges<int, int[]>, ListEdges<int, int[]>, WeightedAdjacencyArray<int[]>>(
                new(shear[0]), new(swap)));

        Assert.Equal([1, 1, 1, 0], way.Weight);
        Assert.Equal([1, 1, 1, 0], Composed<RingSemiring<MatrixRing<int, CheckedInteger<int>, Two>, int[]>, int[]>(shear, swap, 1)[0][0]);
    }

    // The composition asks the second relation about a vertex once for each edge that reaches it, and never for an edge that
    // carries nothing. So a table that is mostly 0 costs what its few entries cost.
    [Fact]
    public void AnEdgeOfWeightZero_IsNotFollowed()
    {
        var first = new long[1, 1000];
        (first[0, 3], first[0, 998]) = (2, 5);
        var asked = new List<int>();
        var gathered = new long[1];
        WeightedComposition.From<PlusTimes<long>, long, MatrixRow<ArrayWeights<long>, long>, ListEdges<int, long>, Recording>(
            new(new(first), 0), new(asked), gathered);

        Assert.Equal([3, 998], asked);
        Assert.Equal([7L], gathered);
    }

    [Fact]
    public void AddFrom_ContinuesWhatIsThere()
    {
        List<(long, int)>[] edges = [[(2, 1)], [(5, 0)]];
        long[] gathered = [100, 200];
        WeightedComposition.AddFrom<PlusTimes<long>, long, ListEdges<int, long>, ListEdges<int, long>, WeightedAdjacencyArray<long>>(
            new(edges[0]), new(edges), gathered);

        Assert.Equal([110L, 200L], gathered);
    }

    [Fact]
    public void AnEdgePastTheLastTarget_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Composed<PlusTimes<long>, long>([[(1, 0)]], [[(1, 4)]], 4));

    // Side by side first and then composed is composed first and then side by side: (A ⊗ B)(C ⊗ D) = AC ⊗ BD.
    [Fact]
    public void RelationsSideBySide_ComposeEachOnItsOwn()
    {
        var (a, c) = (Table(RandomEdges(2, 3, 11), 3), Table(RandomEdges(3, 4, 12), 4));
        var (b, d) = (Table(RandomEdges(3, 2, 13), 2), Table(RandomEdges(2, 2, 14), 2));

        Assert.Equal(Tensor(Product(a, c), Product(b, d)), Product(Tensor(a, b), Tensor(c, d)));
    }

    // (1 2) beside (3; 5) has the entries 1·3, 2·3, 1·5, 2·5: the first matrix chooses the block.
    [Fact]
    public void RelationsSideBySide_NumberTheirPairsWithTheFirstOutermost()
    {
        Assert.Equal(new Rational[,] { { 3, 6 }, { 5, 10 } }, Tensor(new Rational[,] { { 1, 2 } }, new Rational[,] { { 3 }, { 5 } }));
        Assert.Equal(
            new Rational[,] { { 3, 5, 6, 10 }, { 7, 11, 14, 22 } },
            Tensor(new Rational[,] { { 1, 2 } }, new Rational[,] { { 3, 5 }, { 7, 11 } }));
    }

    [Fact]
    public void AWrittenOutMatrix_IsTheSameInEveryShape()
    {
        var table = Table(RandomEdges(3, 4, 21), 4);
        var weights = new ArrayWeights<Rational>(table);

        Assert.Equal(table, WrittenWeights.AsTable<Rational, ArrayWeights<Rational>>(weights));
        Assert.Equal(table.Cast<Rational>(), WrittenWeights.AsRowMajor<Rational, ArrayWeights<Rational>>(weights));
        Assert.Equal(table.Cast<Rational>().Chunk(4), WrittenWeights.AsRows<Rational, ArrayWeights<Rational>>(weights));
    }

    private static Rational[,] Tensor(Rational[,] left, Rational[,] right) =>
        WrittenWeights.AsTable<Rational, TensorWeights<RingSemiring<Rational, Rational>, Rational, ArrayWeights<Rational>, ArrayWeights<Rational>>>(
            new(new(left), new(right)));

    private static Rational[,] Product(Rational[,] left, Rational[,] right)
    {
        var product = new Rational[left.GetLength(0), right.GetLength(1)];

        for (var row = 0; row < product.GetLength(0); row++)
        {
            for (var column = 0; column < product.GetLength(1); column++)
            {
                product[row, column] = Enumerable.Range(0, right.GetLength(0))
                    .Aggregate(new Rational(0, 1), (sum, middle) => sum + (left[row, middle] * right[middle, column]));
            }
        }

        return product;
    }

    private static Rational[] From<TFirstEdges, TSecondEdges, TSecond>(TFirstEdges leaving, TSecond second)
        where TFirstEdges : struct, IEdges<int, Rational>
        where TSecondEdges : struct, IEdges<int, Rational>
        where TSecond : struct, IWeightedSuccessors<int, TSecondEdges, Rational>
    {
        var gathered = new Rational[3];
        WeightedComposition.From<RingSemiring<Rational, Rational>, Rational, TFirstEdges, TSecondEdges, TSecond>(leaving, second, gathered);

        return gathered;
    }

    private static TValue[][] Composed<TSemiring, TValue>(
        List<(TValue, int)>[] first, List<(TValue, int)>[] second, int targetCount)
        where TSemiring : struct, IRoundedSemiring<TValue> =>
        [.. first.Select(leaving =>
        {
            var gathered = new TValue[targetCount];
            WeightedComposition.From<TSemiring, TValue, ListEdges<int, TValue>, ListEdges<int, TValue>, WeightedAdjacencyArray<TValue>>(
                new(leaving), new(second), gathered);

            return gathered;
        })];

    private static Rational[] StepOver(List<(Rational, int)>[] edges, Rational[] vector, int targetCount) =>
        WeightedStep<AlongEdges>.Of<RingSemiring<Rational, Rational>, Rational, ListEdges<int, Rational>, WeightedAdjacencyArray<Rational>>(
            new(edges), vector, targetCount);

    private static List<(Rational, int)>[] RandomEdges(int sources, int targets, int seed)
    {
        var random = new Random(seed);

        return [.. Enumerable.Range(0, sources).Select(_ => Enumerable.Range(0, targets)
            .Where(_ => random.Next(3) > 0)
            .Select(target => (new Rational(random.Next(-4, 5), random.Next(1, 4)), target))
            .ToList())];
    }

    private static Rational[,] Table(List<(Rational Weight, int Target)>[] edges, int targets)
    {
        var table = new Rational[edges.Length, targets];

        for (var source = 0; source < edges.Length; source++)
        {
            for (var target = 0; target < targets; target++)
            {
                table[source, target] = edges[source].Where(edge => edge.Target == target)
                    .Aggregate(new Rational(0, 1), (sum, edge) => sum + edge.Weight);
            }
        }

        return table;
    }

    private readonly struct Two : IMatrixSize
    {
        public static int Size => 2;
    }

    // A relation that notes which vertices it is asked about, each with one edge of weight 1 to 0.
    private readonly struct Recording(List<int> asked) : IWeightedSuccessors<int, ListEdges<int, long>, long>
    {
        public ListEdges<int, long> Successors(int vertex)
        {
            asked.Add(vertex);

            return new([(1, 0)]);
        }
    }
}
