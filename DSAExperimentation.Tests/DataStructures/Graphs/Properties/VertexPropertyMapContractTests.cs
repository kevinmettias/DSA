using System.Runtime.CompilerServices;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Properties;

// The property-map contracts' laws, held by every witness: a set answers membership as a list model
// does under random adds and removes, and a map answers as a dictionary model does - in particular a
// vertex never set has no value even when another vertex holds the value type's default. Copies share
// storage. The dense and hashed witnesses must be indistinguishable through the contract.
public sealed class VertexPropertyMapContractTests
{
    private const int VertexCount = 12;
    private const int Operations = 500;
    private const int Seed = 2026;
    private const int OperationKinds = 3;
    private const int ClearOneIn = 40;

    private static readonly ArrayVertices<int> Universe = new([.. Enumerable.Range(100, VertexCount)]);

    [Fact]
    public void VertexSet_EveryWitness_AnswersAsASetModel()
    {
        AssertSetModel(new HashVertexSet<int>());
        AssertSetModel(new HashVertexSet<int, StructuralIdentity<int>>());
        AssertSetModel(new DenseVertexSet<int, ArrayVertices<int>>(Universe));
        AssertSetModel(new StampedDenseVertexSet<int, ArrayVertices<int>>(Universe));
        AssertSetModel(new PackedDenseVertexSet<int, ArrayVertices<int>>(Universe));
        AssertSetModel(new SparseDenseVertexSet<int, ArrayVertices<int>>(Universe));
    }

    // The packed set over a universe spanning several 64-bit words, so the word index and the bit within
    // it are both exercised - including the last, partly used word.
    [Fact]
    public void PackedDenseVertexSet_AcrossWordBoundaries_AnswersAsASetModel()
    {
        const int WideCount = 200;
        var wide = new ArrayVertices<int>([.. Enumerable.Range(0, WideCount)]);
        var set = new PackedDenseVertexSet<int, ArrayVertices<int>>(wide);
        var model = new HashSet<int>();
        var random = new Random(Seed);

        for (var operation = 0; operation < Operations * 4; operation++)
        {
            var vertex = random.Next(WideCount);

            switch (random.Next(OperationKinds))
            {
                case 0:
                    Assert.Equal(model.Add(vertex), set.Add(vertex));
                    break;
                case 1:
                    Assert.Equal(model.Remove(vertex), set.Remove(vertex));
                    break;
                default:
                    Assert.Equal(model.Contains(vertex), set.Contains(vertex));
                    break;
            }
        }

        Assert.All(Enumerable.Range(0, WideCount), vertex => Assert.Equal(model.Contains(vertex), set.Contains(vertex)));
    }

    [Fact]
    public void VertexMap_EveryWitness_AnswersAsADictionaryModel()
    {
        AssertMapModel(new HashVertexMap<int, int>());
        AssertMapModel(new HashMapVertexMap<int, int>());
        AssertMapModel(new ProbingVertexMap<int, int, StructuralIdentity<int>>());
        AssertMapModel(new HashVertexMap<int, int, StructuralIdentity<int>>());
        AssertMapModel(new DenseVertexMap<int, int, ArrayVertices<int>>(Universe));
        AssertMapModel(new StampedDenseVertexMap<int, int, ArrayVertices<int>>(Universe));
    }

    [Fact]
    public void VertexMap_DefaultValueSet_IsTellableFromNeverSet()
    {
        AssertDefaultIsAValue(new HashVertexMap<int, int>());
        AssertDefaultIsAValue(new HashMapVertexMap<int, int>());
        AssertDefaultIsAValue(new ProbingVertexMap<int, int, StructuralIdentity<int>>());
        AssertDefaultIsAValue(new DenseVertexMap<int, int, ArrayVertices<int>>(Universe));
        AssertDefaultIsAValue(new StampedDenseVertexMap<int, int, ArrayVertices<int>>(Universe));
    }

    // The physical reset answers as the logical one does: under random sets, reads and resets of either
    // kind, the stamped map agrees with a dictionary model that is emptied by both.
    [Fact]
    public void StampedDenseVertexMap_ClearAndRelease_UnsetsAsClearDoes()
    {
        var random = new Random(Seed);
        var map = new StampedDenseVertexMap<int, string, ArrayVertices<int>>(Universe);
        var model = new Dictionary<int, string>();

        for (var operation = 0; operation < Operations; operation++)
        {
            var vertex = Vertex(random.Next(VertexCount));

            if (random.Next(ClearOneIn) == 0)
            {
                if (random.Next(2) == 0)
                {
                    map.Clear();
                }
                else
                {
                    map.ClearAndRelease();
                }

                model.Clear();
            }
            else if (random.Next(2) == 0)
            {
                map.Set(vertex, $"v{operation}");
                model[vertex] = $"v{operation}";
            }

            Assert.Equal(model.TryGetValue(vertex, out var expected), map.TryGetValue(vertex, out var actual));
            Assert.Equal(expected, actual);
        }
    }

    // Logical against physical: after Clear the stamped map still holds a value it can no longer read,
    // so the value stays alive; after ClearAndRelease nothing in the map keeps it.
    [Fact]
    public void StampedDenseVertexMap_ClearKeepsValuesAlive_ClearAndReleaseDropsThem()
    {
        var map = new StampedDenseVertexMap<int, object, ArrayVertices<int>>(Universe);
        var held = SetUnreachableValue(map);

        map.Clear();
        CollectEverything();
        Assert.False(map.TryGetValue(Vertex(5), out _));
        Assert.True(held.IsAlive);

        map.ClearAndRelease();
        CollectEverything();
        Assert.False(held.IsAlive);
    }

    [Fact]
    public void VertexSetAndMap_Copies_ShareStorage()
    {
        var set = new DenseVertexSet<int, ArrayVertices<int>>(Universe);
        var setCopy = set;
        set.Add(Vertex(3));

        var map = new DenseVertexMap<int, int, ArrayVertices<int>>(Universe);
        var mapCopy = map;
        map.Set(Vertex(4), 9);

        Assert.True(setCopy.Contains(Vertex(3)));
        Assert.True(mapCopy.TryGetValue(Vertex(4), out var value));
        Assert.Equal(9, value);
    }

    [Fact]
    public void HashVertexMap_OverAnExistingDictionary_WritesThrough()
    {
        var values = new Dictionary<int, int>();
        var map = new HashVertexMap<int, int>(values);

        map.Set(Vertex(1), 5);

        Assert.Equal(5, values[Vertex(1)]);
        Assert.Same(values, map.Values);
    }

    // The sink for an unwanted output keeps nothing and promises no read-back, so it is not retained
    // storage: the compiler refuses it where a map is required, and a search that records no path writes
    // through it.
    [Fact]
    public void DiscardingVertexSink_IsASinkAndNotAMap()
    {
        default(DiscardingVertexSink<int, int>).Set(Vertex(2), 7);

        Assert.True(typeof(IVertexSink<int, int>).IsAssignableFrom(typeof(DiscardingVertexSink<int, int>)));
        Assert.False(typeof(IVertexMap<int, int>).IsAssignableFrom(typeof(DiscardingVertexSink<int, int>)));
    }

    private static void AssertSetModel<TSet>(TSet set)
        where TSet : struct, IVertexSet<int>
    {
        var random = new Random(Seed);
        var model = new HashSet<int>();

        for (var operation = 0; operation < Operations; operation++)
        {
            var vertex = Vertex(random.Next(VertexCount));

            if (random.Next(ClearOneIn) == 0)
            {
                model.Clear();
                set.Clear();
                continue;
            }

            switch (random.Next(OperationKinds))
            {
                case 0:
                    Assert.Equal(model.Add(vertex), set.Add(vertex));
                    break;
                case 1:
                    Assert.Equal(model.Remove(vertex), set.Remove(vertex));
                    break;
                default:
                    Assert.Equal(model.Contains(vertex), set.Contains(vertex));
                    break;
            }
        }
    }

    private static void AssertMapModel<TMap>(TMap map)
        where TMap : struct, IVertexMap<int, int>
    {
        var random = new Random(Seed);
        var model = new Dictionary<int, int>();

        for (var operation = 0; operation < Operations; operation++)
        {
            var vertex = Vertex(random.Next(VertexCount));

            if (random.Next(ClearOneIn) == 0)
            {
                model.Clear();
                map.Clear();
            }
            else if (random.Next(2) == 0)
            {
                var value = random.Next(-3, 3);
                model[vertex] = value;
                map.Set(vertex, value);
            }
            else
            {
                Assert.Equal(model.TryGetValue(vertex, out var expected), map.TryGetValue(vertex, out var actual));
                Assert.Equal(expected, actual);
            }
        }
    }

    private static void AssertDefaultIsAValue<TMap>(TMap map)
        where TMap : struct, IVertexMap<int, int>
    {
        map.Set(Vertex(0), 0);

        Assert.True(map.TryGetValue(Vertex(0), out _));
        Assert.False(map.TryGetValue(Vertex(1), out _));
    }

    private static int Vertex(int index) => Universe.VertexAt(index);

    // Sets a fresh object as one vertex's value from a frame of its own, so no local of the test keeps it.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference SetUnreachableValue(StampedDenseVertexMap<int, object, ArrayVertices<int>> map)
    {
        var value = new object();
        map.Set(Vertex(5), value);

        return new WeakReference(value);
    }

    private static void CollectEverything()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
    }
}
