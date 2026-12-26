using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Adjacency;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Tests.Relations.Graphs;

// The one weighted step (Program Y, proof B), read two ways: over the edges a vertex has, and over a
// table of every pair. The two agree wherever a table can say what the edges say, and the counting
// sources show what each reading costs - one question per edge against one per pair of vertices. The
// expected vectors are worked out by hand or from the closed form of a chain, not from the step.
public sealed class WeightedStepTests
{
    private const int PathStates = 64;
    private const int ClosedFormSteps = 5;
    private static readonly Rational[] Weights = [Zero, new(1, 2), Rational.One];

    private static Rational Zero => Rational.Identity;

    // The example the plan records: from (1/2, 1/4, 1/4), with 0 to 1 twice at 1/4, 0 to 2 at 1/2, 1 to 2
    // at 1 and 2 to 2 at 1, one step gives (0, 1/4, 3/4). Nothing reaches 0, so its value goes; 1 gets
    // 1/2 through each of the two parallel edges, which is 1/8 twice; and 2 gets 1/4 from 0, 1/4 from 1
    // and 1/4 from itself.
    [Fact]
    public void TheRecordedExample_GivesTheRecordedVector()
    {
        Rational[] expected = [Zero, new(1, 4), new(3, 4)];

        Assert.Equal(expected, Sparse([(0, 1, new(1, 4)), (0, 1, new(1, 4)), (0, 2, new(1, 2)), (1, 2, Rational.One), (2, 2, Rational.One)],
            [new(1, 2), new(1, 4), new(1, 4)]));
    }

    // Two edges between the same vertices are two ways and both count. A table holds one entry per pair,
    // so the most it can say is their sum - which is the same answer where Add is addition, and is why
    // the sparse reading is not the dense one with its zeroes left out.
    [Fact]
    public void TwoParallelEdges_CountTwice_AndATableCanOnlyHoldTheirSum()
    {
        Rational[] start = [Rational.One, Zero];
        var parallel = Sparse([(0, 1, new(1, 4)), (0, 1, new(1, 2))], start);
        var summed = new Rational[2, 2];
        summed[0, 1] = new(3, 4);

        Assert.Equal([Zero, new(3, 4)], parallel);
        Assert.Equal(parallel, Dense(summed, start));
    }

    // Every weighted graph on three vertices whose weights are 0, 1/2 or 1, read both ways. A table says
    // nothing a list of one edge per pair does not, so the two readings must agree on all 19,683 of them.
    [Fact]
    public void DenseAndSparse_AgreeOnEveryGraphOfThreeVertices()
    {
        Rational[] start = [new(1, 2), new(1, 4), new(1, 4)];
        var graphs = 0;

        for (var code = 0; code < 19_683; code++)
        {
            var table = new Rational[3, 3];
            var edges = new List<(int From, int To, Rational Weight)>();
            var digits = code;

            for (var from = 0; from < 3; from++)
            {
                for (var to = 0; to < 3; to++)
                {
                    var weight = Weights[digits % Weights.Length];
                    digits /= Weights.Length;
                    table[from, to] = weight;

                    if (weight != Zero)
                    {
                        edges.Add((from, to, weight));
                    }
                }
            }

            var transposed = new Rational[3, 3];

            for (var from = 0; from < 3; from++)
            {
                for (var to = 0; to < 3; to++)
                {
                    transposed[to, from] = table[from, to];
                }
            }

            Assert.Equal(Dense(table, start), Sparse(edges, start));
            Assert.Equal(Dense(transposed, start), DenseBack(table, start));
            graphs++;
        }

        Assert.Equal(19_683, graphs);
    }

    // A path of states, stepped from its first: the sparse reading asks about one edge per state that has
    // one, and the dense reading asks about every pair, however empty the table is.
    [Fact]
    public void OnAPathOfStates_TheSparseReadingAsksAboutOneEdgePerState_AndTheDenseOneAboutEveryPair()
    {
        var adjacency = new List<(long Weight, int Target)>[PathStates];

        for (var state = 0; state < PathStates; state++)
        {
            adjacency[state] = state + 1 < PathStates ? [(1L, state + 1)] : [];
        }

        var start = new long[PathStates];
        start[0] = 1L;
        var sparseReads = new int[1];
        var denseReads = new int[1];
        var sparse = WeightedStep<AlongEdges>.Of<PlusTimes<long>, long, CountingEdges, CountingPath>(
            new(adjacency, sparseReads), start, PathStates);
        var dense = WeightedStep<AlongEdges>.OfEveryPair<PlusTimes<long>, long, CountingTable>(new(PathStates, denseReads), start);

        Assert.Equal(1L, sparse[1]);
        Assert.Equal(sparse, dense);
        Assert.Equal(PathStates - 1, sparseReads[0]);
        Assert.Equal(PathStates * PathStates, denseReads[0]);
    }

    // Exactness, against the closed form rather than against another run of the step. The chain
    // [[1/2, 1/2], [1/4, 3/4]] has stationary distribution (1/3, 2/3) and second eigenvalue 1/4, so from
    // (1, 0) the first state holds 1/3 + (2/3)(1/4)^n. After five steps that is exactly 171/512.
    [Fact]
    public void OverFractions_FiveStepsGiveTheClosedFormExactly()
    {
        var table = new Rational[2, 2];
        (table[0, 0], table[0, 1]) = (new(1, 2), new(1, 2));
        (table[1, 0], table[1, 1]) = (new(1, 4), new(3, 4));
        Rational[] current = [Rational.One, Zero];
        var approximate = new[] { 1.0, 0.0 };
        var approximateTable = new[,] { { 0.5, 0.5 }, { 0.25, 0.75 } };

        for (var step = 0; step < ClosedFormSteps; step++)
        {
            current = Dense(table, current);
            approximate = WeightedStep<AlongEdges>.OfEveryPair<FloatingPlusTimes<double>, double, ArrayWeights<double>>(
                new(approximateTable), approximate);
        }

        Assert.Equal(new Rational(171, 512), current[0]);
        Assert.Equal(new Rational(341, 512), current[1]);
        Assert.Equal(171.0 / 512.0, approximate[0], 12);
    }

    // Two anchors with an expected answer of their own: the identity leaves a vector alone, and a
    // permutation matrix moves each value to where the permutation sends it.
    [Fact]
    public void TheIdentityLeavesAVector_AndAPermutationMovesEachValueToItsImage()
    {
        Rational[] start = [new(1, 3), new(2, 5), Rational.One];
        var identity = new Rational[3, 3];
        var rotation = new Rational[3, 3];

        for (var vertex = 0; vertex < 3; vertex++)
        {
            identity[vertex, vertex] = Rational.One;
            rotation[vertex, (vertex + 1) % 3] = Rational.One;
        }

        Assert.Equal(start, Dense(identity, start));
        Assert.Equal([Rational.One, new(1, 3), new(2, 5)], Dense(rotation, start));
    }

    // A relation between two sets of different sizes. Pushed, a vector of its three sources becomes one of
    // its two targets; read back, a vector of its two targets becomes one of its three sources. Which way
    // round it can be read is decided by the shapes alone, so pushing a vector of targets is refused.
    [Fact]
    public void ARectangularRelation_PushesFromItsSources_AndReadsBackFromItsTargets()
    {
        var table = new Rational[3, 2];
        (table[0, 0], table[0, 1]) = (new(1, 2), Rational.One);
        table[1, 1] = new(1, 3);
        table[2, 0] = new(2, 5);
        Rational[] sources = [Rational.One, new(1, 2), new(1, 4)];
        Rational[] targets = [new(1, 3), Rational.One];

        Assert.Equal([new(3, 5), new(7, 6)], Dense(table, sources));
        Assert.Equal([new(7, 6), new(1, 3), new(2, 15)], DenseBack(table, targets));
        Assert.Throws<ArgumentException>(() => Dense(table, targets));
        Assert.Throws<ArgumentException>(() => DenseBack(table, sources));
    }

    // A graph with no weights is the weighted graph whose every edge weighs One, and the step read
    // backwards over it counts ways. In the diamond 0 to 1 and 2, both to 3, one step back from 3 says
    // that 1 and 2 reach it one way each, and a second step that 0 reaches it two ways.
    [Fact]
    public void OverEdgesOfWeightOne_TheBackwardStepCountsTheWaysOnward()
    {
        int[][] next = [[1, 2], [3], [3], []];
        var once = WaysOnward(next, [0L, 0L, 0L, 1L]);

        Assert.Equal([0L, 1L, 1L, 0L], once);
        Assert.Equal([2L, 0L, 0L, 0L], WaysOnward(next, once));
    }

    // The workspace forms answer into the caller's own span, which is what lets a method applying one
    // relation many times allocate nothing per step. Over clears the span first, since what arrives at a
    // target is a sum of its own, so whatever the caller left there is gone; Back writes each source's
    // total once. Neither may answer into the vector it is reading, because it reads every source after
    // the first answer is written.
    [Fact]
    public void TheWorkspaceForms_AnswerIntoTheCallersSpan_AndRefuseToOverwriteWhatTheyRead()
    {
        var table = new Rational[2, 2];
        (table[0, 0], table[0, 1]) = (new(1, 2), Rational.One);
        table[1, 1] = new(1, 3);
        Rational[] start = [Rational.One, new(1, 2)];
        Rational[] gathered = [new(9, 7), new(9, 7)];
        Rational[] reached = [new(9, 7), new(9, 7)];
        var dense = new DenseWeights<ArrayWeights<Rational>, Rational>(new(table));

        WeightedStep<AlongEdges>.Into<RingSemiring<Rational, Rational>, Rational, MatrixRow<ArrayWeights<Rational>, Rational>, DenseWeights<ArrayWeights<Rational>, Rational>>(
            dense, start, gathered);
        WeightedStep<AgainstEdges>.Into<RingSemiring<Rational, Rational>, Rational, MatrixRow<ArrayWeights<Rational>, Rational>, DenseWeights<ArrayWeights<Rational>, Rational>>(
            dense, start, reached);

        Assert.Equal(Dense(table, start), gathered);
        Assert.Equal(DenseBack(table, start), reached);
        Assert.Throws<ArgumentException>(() => WeightedStep<AlongEdges>.Into<RingSemiring<Rational, Rational>, Rational, MatrixRow<ArrayWeights<Rational>, Rational>, DenseWeights<ArrayWeights<Rational>, Rational>>(
            dense, start, start));
        Assert.Throws<ArgumentException>(() => WeightedStep<AgainstEdges>.Into<RingSemiring<Rational, Rational>, Rational, MatrixRow<ArrayWeights<Rational>, Rational>, DenseWeights<ArrayWeights<Rational>, Rational>>(
            dense, start, start));
    }

    [Fact]
    public void AnEdgeToNoVertexOfTheVector_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Sparse([(0, 2, Rational.One)], [Rational.One, Zero]));

    [Fact]
    public void ATableOfADifferentSizeFromTheVector_IsRefused() =>
        Assert.Throws<ArgumentException>(() => Dense(new Rational[3, 3], [Rational.One, Zero]));

    // The same relation written in the three shapes C# has for a table: a two-dimensional array, an array
    // of rows, and one list row after row. They are one relation, so both directions agree on all three,
    // and the answers are the ones worked out by hand for the rectangular relation above. A table read
    // with its two indices swapped would answer differently here, which is what a rectangular, unequal
    // table is for: in a symmetric one a transposed reading hides.
    [Fact]
    public void ATableWrittenInThreeShapes_IsOneRelation()
    {
        var table = new Rational[3, 2];
        (table[0, 0], table[0, 1]) = (new(1, 2), Rational.One);
        table[1, 1] = new(1, 3);
        table[2, 0] = new(2, 5);
        Rational[][] rows = [[new(1, 2), Rational.One], [Zero, new(1, 3)], [new(2, 5), Zero]];
        Rational[] flat = [new(1, 2), Rational.One, Zero, new(1, 3), new(2, 5), Zero];
        Rational[] sources = [Rational.One, new(1, 2), new(1, 4)];
        Rational[] targets = [new(1, 3), Rational.One];
        var jagged = new JaggedWeights<Rational>(rows, 2);
        var strided = new StridedWeights<Rational>(flat, 3, 2);

        Assert.Equal([new(3, 5), new(7, 6)], Dense(table, sources));
        Assert.Equal(Dense(table, sources), Push(jagged, sources));
        Assert.Equal(Dense(table, sources), Push(strided, sources));
        Assert.Equal([new(7, 6), new(1, 3), new(2, 15)], DenseBack(table, targets));
        Assert.Equal(DenseBack(table, targets), Pull(jagged, targets));
        Assert.Equal(DenseBack(table, targets), Pull(strided, targets));
    }

    // What the two shapes cannot say for themselves is checked when they are made, rather than by whatever
    // index runs past its row. An array of rows cannot say how wide it is when it has none, so the width
    // is given: a relation with no sources and five targets reads a vector of five into no answer at all.
    [Fact]
    public void ATableThatIsNotRectangular_IsRefused()
    {
        Rational[][] ragged = [[Rational.One, Rational.One], [Rational.One]];

        Assert.Throws<ArgumentException>(() => new JaggedWeights<Rational>(ragged, 2));
        Assert.Throws<ArgumentException>(() => new JaggedWeights<Rational>([[Rational.One]], 2));
        Assert.Throws<ArgumentException>(() => new StridedWeights<Rational>([Rational.One, Rational.One, Rational.One], 2, 2));
        Assert.Throws<ArgumentNullException>(() => new JaggedWeights<Rational>(null!, 0));
        Assert.Empty(Pull(new JaggedWeights<Rational>([], 5), [Zero, Zero, Zero, Zero, Zero]));
    }

    // Adding into what the answer holds continues each source's total in the same order, so two relations
    // read into one answer give what one relation holding both their edges gives. Read back from
    // (1, 1/2, 1/4): the first relation's 0 to 1 at 1/2 and 1 to 2 at 1/3 are worth 1/4 and 1/12, and the
    // second's 0 to 1 at 1/4 and 2 to 0 at 1 add 1/8 at 0 and 1 at 2. Pushed, the two give 1/4 at 0 from
    // the second, 1/2 and 1/4 at 1 from the parallel edges, and 1/6 at 2 from the first.
    [Fact]
    public void ASecondRelationAddedIn_ContinuesTheFirstOnesTotals()
    {
        var first = Relation([(0, 1, new Rational(1, 2)), (1, 2, new Rational(1, 3))], 3);
        var second = Relation([(0, 1, new Rational(1, 4)), (2, 0, Rational.One)], 3);
        var both = Relation(
            [(0, 1, new Rational(1, 2)), (1, 2, new Rational(1, 3)), (0, 1, new Rational(1, 4)), (2, 0, Rational.One)], 3);
        Rational[] vector = [Rational.One, new(1, 2), new(1, 4)];
        var (reached, gathered) = (new Rational[3], new Rational[3]);

        ReadBack(first, vector, reached);
        AddReadBack(second, vector, reached);
        Push(first, vector, gathered);
        AddPush(second, vector, gathered);

        Assert.Equal([new(3, 8), new(1, 12), Rational.One], reached);
        Assert.Equal([new(1, 4), new(3, 4), new(1, 6)], gathered);
        Assert.Equal(reached, Reading(both, vector, ReadBack));
        Assert.Equal(gathered, Reading(both, vector, Push));
    }

    // A table says how many sources and targets it has, so a span of any other length is the caller's
    // mistake rather than a part of the table to read or leave, as it is for a linear map.
    [Fact]
    public void ATableReadIntoASpanOfTheWrongLength_IsRefused()
    {
        var strided = new StridedWeights<Rational>([new(1, 2), Rational.One, Zero, new(1, 3), new(2, 5), Zero], 3, 2);
        Rational[] targets = [new(1, 3), Rational.One];

        Assert.Throws<ArgumentException>(() => Pull(strided, targets, new Rational[2]));
        Assert.Throws<ArgumentException>(() => Pull(strided, targets, new Rational[4]));
        Assert.Throws<ArgumentException>(() => Pull(strided, [new(1, 3)], new Rational[3]));
    }

    private static Rational[] Sparse(IEnumerable<(int From, int To, Rational Weight)> edges, Rational[] vector) =>
        WeightedStep<AlongEdges>.Of<RingSemiring<Rational, Rational>, Rational, ListEdges<int, Rational>, WeightedAdjacencyArray<Rational>>(
            Relation(edges, vector.Length), vector, vector.Length);

    private static WeightedAdjacencyArray<Rational> Relation(IEnumerable<(int From, int To, Rational Weight)> edges, int vertexCount)
    {
        var adjacency = new List<(Rational Weight, int Target)>[vertexCount];

        for (var vertex = 0; vertex < vertexCount; vertex++)
        {
            adjacency[vertex] = [];
        }

        foreach (var (from, to, weight) in edges)
        {
            adjacency[from].Add((weight, to));
        }

        return new(adjacency);
    }

    private static Rational[] Push<TMatrix>(TMatrix matrix, Rational[] vector)
        where TMatrix : struct, IWeightMatrix<Rational> =>
        WeightedStep<AlongEdges>.OfEveryPair<RingSemiring<Rational, Rational>, Rational, TMatrix>(matrix, vector);

    private static Rational[] Pull<TMatrix>(TMatrix matrix, Rational[] vector)
        where TMatrix : struct, IWeightMatrix<Rational> =>
        WeightedStep<AgainstEdges>.OfEveryPair<RingSemiring<Rational, Rational>, Rational, TMatrix>(matrix, vector);

    private static void Pull<TMatrix>(TMatrix matrix, Rational[] vector, Rational[] into)
        where TMatrix : struct, IWeightMatrix<Rational> =>
        WeightedStep<AgainstEdges>.IntoEveryPair<RingSemiring<Rational, Rational>, Rational, TMatrix>(matrix, vector, into);

    private static void ReadBack(WeightedAdjacencyArray<Rational> relation, Rational[] vector, Rational[] into) =>
        WeightedStep<AgainstEdges>.Into<RingSemiring<Rational, Rational>, Rational, ListEdges<int, Rational>, WeightedAdjacencyArray<Rational>>(
            relation, vector, into);

    private static void AddReadBack(WeightedAdjacencyArray<Rational> relation, Rational[] vector, Rational[] into) =>
        WeightedStep<AgainstEdges>.AddInto<RingSemiring<Rational, Rational>, Rational, ListEdges<int, Rational>, WeightedAdjacencyArray<Rational>>(
            relation, vector, into);

    private static void Push(WeightedAdjacencyArray<Rational> relation, Rational[] vector, Rational[] into) =>
        WeightedStep<AlongEdges>.Into<RingSemiring<Rational, Rational>, Rational, ListEdges<int, Rational>, WeightedAdjacencyArray<Rational>>(
            relation, vector, into);

    private static void AddPush(WeightedAdjacencyArray<Rational> relation, Rational[] vector, Rational[] into) =>
        WeightedStep<AlongEdges>.AddInto<RingSemiring<Rational, Rational>, Rational, ListEdges<int, Rational>, WeightedAdjacencyArray<Rational>>(
            relation, vector, into);

    private static Rational[] Reading(
        WeightedAdjacencyArray<Rational> relation,
        Rational[] vector,
        Action<WeightedAdjacencyArray<Rational>, Rational[], Rational[]> step)
    {
        var answer = new Rational[vector.Length];
        step(relation, vector, answer);

        return answer;
    }

    private static Rational[] Dense(Rational[,] table, Rational[] vector) =>
        WeightedStep<AlongEdges>.OfEveryPair<RingSemiring<Rational, Rational>, Rational, ArrayWeights<Rational>>(new(table), vector);

    private static Rational[] DenseBack(Rational[,] table, Rational[] vector) =>
        WeightedStep<AgainstEdges>.OfEveryPair<RingSemiring<Rational, Rational>, Rational, ArrayWeights<Rational>>(new(table), vector);

    private static long[] WaysOnward(int[][] next, long[] counts) =>
        WeightedStep<AgainstEdges>.Of<
            PlusTimes<long>,
            long,
            UnitEdges<PlusTimes<long>, long, OffsetChildren>,
            UnitWeights<PlusTimes<long>, long, OffsetChildren, AdjacencyArraySuccessors>>(
            new(new(next)), counts, next.Length);

    // A vertex's edges that count how often one is read, so a test can say what a reading costs. The
    // count lives in an array because the view is a struct and is copied whenever it is passed.
    private readonly struct CountingEdges(List<(long Weight, int Target)> edges, int[] reads) : IEdges<int, long>
    {
        public int Count => edges.Count;

        public (long Data, int Target) Get(int index)
        {
            reads[0]++;

            return (edges[index].Weight, edges[index].Target);
        }
    }

    private readonly struct CountingPath(List<(long Weight, int Target)>[] adjacency, int[] reads)
        : IWeightedSuccessors<int, CountingEdges, long>
    {
        public CountingEdges Successors(int vertex) => new(adjacency[vertex], reads);
    }

    // The same path as a table: an entry for every pair, counting each one asked for.
    private readonly struct CountingTable(int states, int[] reads) : IWeightMatrix<long>
    {
        public int SourceCount => states;

        public int TargetCount => states;

        public long Weight(int from, int to)
        {
            reads[0]++;

            return to == from + 1 ? 1L : 0L;
        }
    }
}
