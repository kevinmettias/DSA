using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;
using DSAExperimentation.Transitions.Retention.Caches;

namespace DSAExperimentation.Tests.Transitions.Retention.Caches;

// The composed cache against a model that keeps every entry in a list and finds each victim by scanning:
// each eviction order under random weights, rewrites, reads and removals must agree on every answer, on
// the weight held and on what was refused. With unit weights and every entry let in it is PolicyCache.
public sealed partial class WeighedCacheTests
{
    private const int Seed = 1988;
    private const int Operations = 5000;
    private const int Keys = 12;
    private const int Capacity = 20;
    private const int Heaviest = 23;

    [Fact]
    public void TrySet_UnderRandomWeights_EvictsAsTheScannedModel()
    {
        AssertFollowsModel(new FifoEvictionPolicy<int>(), entry => (entry.Inserted, 0));
        AssertFollowsModel(new LruEvictionPolicy<int>(), entry => (entry.LastUse, 0));
        AssertFollowsModel(new RankedEvictionPolicy<int, long, AvlTree<long>, LastUse>(new AvlTree<long>()), entry => (entry.LastUse, 0));
        AssertFollowsModel(new LfuEvictionPolicy<int>(), entry => (entry.Uses, entry.LastUse));
        AssertFollowsModel(
            new RankedEvictionPolicy<int, (long Count, long Tick), AvlTree<(long Count, long Tick)>, UseCount>(new AvlTree<(long Count, long Tick)>()),
            entry => (entry.Uses, entry.LastUse));
    }

    [Fact]
    public void TrySet_UnitWeightsAndNoAdmission_IsThePolicyCache()
    {
        AssertIsPolicyCache(() => new LruEvictionPolicy<int>());
        AssertIsPolicyCache(() => new LfuEvictionPolicy<int>());
        AssertIsPolicyCache(() => new FifoEvictionPolicy<int>());
        AssertIsPolicyCache(() => new RandomEvictionPolicy<int>(new Random(Seed)));
    }

    [Fact]
    public void TrySet_AHeavyNewcomer_PushesOutAsManyAsItNeeds()
    {
        var cache = CacheOf(10, default(AdmitAll<string>));

        Assert.True(cache.TrySet("a", 3));
        Assert.True(cache.TrySet("b", 3));
        Assert.True(cache.TrySet("c", 3));
        Assert.True(cache.TrySet("d", 7));

        Assert.Equal((2, 10L), (cache.Count, cache.Weight));
        Assert.True(cache.TryGetValue("c", out _));
        Assert.False(cache.TryGetValue("b", out _));
    }

    [Fact]
    public void TrySet_AnEntryHeavierThanTheCache_IsRefusedAndLeavesNoOldValue()
    {
        var cache = CacheOf(10, default(AdmitAll<string>));
        cache.TrySet("a", 3);
        cache.TrySet("b", 3);

        Assert.False(cache.TrySet("c", 11));
        Assert.Equal((2, 6L), (cache.Count, cache.Weight));

        Assert.False(cache.TrySet("a", 11));
        Assert.False(cache.TryGetValue("a", out _));
        Assert.Equal((1, 3L), (cache.Count, cache.Weight));
    }

    [Fact]
    public void TrySet_ARewriteItsOwnPolicyGivesUp_SaysItIsNotHeld()
    {
        var cache = new WeighedCache<string, int, FifoEvictionPolicy<string>, AdmitAll<string>, ValueWeight>(10, new());
        cache.TrySet("first", 4);
        cache.TrySet("second", 5);

        Assert.False(cache.TrySet("first", 6));
        Assert.Equal((1, 5L), (cache.Count, cache.Weight));
        Assert.True(cache.TryGetValue("second", out _));
    }

    [Fact]
    public void AdmitUpTo_AnEntryOverTheThreshold_NeverEnters()
    {
        var cache = CacheOf(10, new AdmitUpTo<string>(4));

        Assert.True(cache.TrySet("light", 4));
        Assert.False(cache.TrySet("heavy", 5));
        Assert.True(cache.TryGetValue("light", out var value));
        Assert.Equal(4, value);
    }

    [Fact]
    public void AdmitOnSecondOffer_AScanOfKeysNeverSeenAgain_LeavesTheWorkingSet()
    {
        // Four keys asked for in turn, with four new ones between rounds: LRU holds nothing long enough.
        var plain = HitsOf(default(AdmitAll<int>));
        var guarded = HitsOf(new AdmitOnSecondOffer<int>(16));

        Assert.Equal(0, plain);
        Assert.Equal((Rounds - 2) * WorkingSet, guarded);
    }

    [Fact]
    public void Admits_AKeyForgottenSince_StartsAgain()
    {
        var admission = new AdmitOnSecondOffer<string>(2);

        Assert.False(admission.Admits("a", 1));
        Assert.False(admission.Admits("b", 1));
        Assert.False(admission.Admits("c", 1));
        Assert.False(admission.Admits("a", 1));
        Assert.True(admission.Admits("c", 1));
        Assert.False(admission.Admits("c", 1));
    }

    [Fact]
    public void WeighedCache_NoRoomOrANegativeWeight_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CacheOf(0, default(AdmitAll<string>)));
        Assert.Throws<ArgumentOutOfRangeException>(() => CacheOf(1, default(AdmitAll<string>)).TrySet("a", -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new AdmitOnSecondOffer<string>(0));
    }

    // MRU keeps only its last place right between insertions, so it makes no promise of a second victim.
    [Fact]
    public void IVictimSequence_EveryPolicyButMru_PromisesIt()
    {
        var policies = typeof(IEvictionPolicy<>).Assembly.GetTypes()
            .Where(type => type.IsValueType && ImplementsAny(type, typeof(IEvictionPolicy<>)));

        Assert.Equal([typeof(MruEvictionPolicy<>)], policies.Where(type => !ImplementsAny(type, typeof(IVictimSequence<>))));

        static bool ImplementsAny(Type type, Type contract) =>
            type.GetInterfaces().Any(implemented => implemented.IsGenericType && implemented.GetGenericTypeDefinition() == contract);
    }

    private const int Rounds = 10;
    private const int WorkingSet = 4;

    private static int HitsOf<TAdmission>(TAdmission admission)
        where TAdmission : struct, IAdmissionPolicy<int>
    {
        var cache = new WeighedCache<int, int, LruEvictionPolicy<int>, TAdmission, UnitWeight<int, int>>(WorkingSet, new(), admission);
        var hits = 0;

        for (var round = 0; round < Rounds; round++)
        {
            for (var key = 0; key < WorkingSet; key++)
            {
                Ask(key);
            }

            for (var scanned = 0; scanned < WorkingSet; scanned++)
            {
                Ask(1000 + (round * WorkingSet) + scanned);
            }
        }

        return hits;

        void Ask(int key)
        {
            if (cache.TryGetValue(key, out _))
            {
                hits++;
            }
            else
            {
                cache.TrySet(key, key);
            }
        }
    }

    private static WeighedCache<string, int, LruEvictionPolicy<string>, TAdmission, ValueWeight> CacheOf<TAdmission>(long capacity, TAdmission admission)
        where TAdmission : struct, IAdmissionPolicy<string> => new(capacity, new(), admission);

    private static void AssertIsPolicyCache<TPolicy>(Func<TPolicy> policy)
        where TPolicy : struct, IVictimSequence<int>
    {
        var expected = new PolicyCache<int, int, TPolicy>(4, policy());
        var actual = new WeighedCache<int, int, TPolicy, AdmitAll<int>, UnitWeight<int, int>>(4, policy());
        var random = new Random(Seed);

        for (var operation = 0; operation < Operations; operation++)
        {
            var key = random.Next(Keys);

            switch (random.Next(3))
            {
                case 0:
                    expected.Set(key, operation);
                    Assert.True(actual.TrySet(key, operation));
                    break;
                case 1:
                    Assert.Equal(expected.TryGetValue(key, out var value), actual.TryGetValue(key, out var held));
                    Assert.Equal(value, held);
                    break;
                default:
                    Assert.Equal(expected.Remove(key), actual.Remove(key));
                    break;
            }

            Assert.Equal((expected.Count, (long)expected.Count), (actual.Count, actual.Weight));
        }
    }

    private static void AssertFollowsModel<TPolicy>(TPolicy policy, Func<Entry, (long, long)> order)
        where TPolicy : struct, IVictimSequence<int>
    {
        var cache = new WeighedCache<int, int, TPolicy, AdmitAll<int>, KeyedValueWeight>(Capacity, policy);
        var model = new Dictionary<int, Entry>();
        var random = new Random(Seed);

        for (var tick = 1L; tick <= Operations; tick++)
        {
            var key = random.Next(Keys);

            switch (random.Next(4))
            {
                case 0 or 1:
                    var weight = random.Next(Heaviest);
                    Offer(model, order, key, weight, tick);
                    Assert.Equal(model.ContainsKey(key), cache.TrySet(key, weight));
                    break;
                case 2:
                    var isHeld = model.TryGetValue(key, out var entry);
                    Assert.Equal((isHeld, entry.Weight), (cache.TryGetValue(key, out var value), value));

                    if (isHeld)
                    {
                        model[key] = entry with { Uses = entry.Uses + 1, LastUse = tick };
                    }

                    break;
                default:
                    Assert.Equal(model.Remove(key), cache.Remove(key));
                    break;
            }

            Assert.Equal((model.Count, model.Values.Sum(entry => (long)entry.Weight)), (cache.Count, cache.Weight));
        }
    }

    private static void Offer(Dictionary<int, Entry> model, Func<Entry, (long, long)> order, int key, int weight, long tick)
    {
        var isHeld = model.TryGetValue(key, out var old);
        model.Remove(key);

        if (weight > Capacity)
        {
            return;
        }

        var entry = isHeld ? old with { Weight = weight, Uses = old.Uses + 1, LastUse = tick } : new Entry(weight, 1, tick, tick);

        // A new entry is never its own victim; a rewritten one stands in the order with the rest.
        if (isHeld)
        {
            model[key] = entry;
        }

        while (model.Values.Sum(held => held.Weight) + (isHeld ? 0 : weight) > Capacity)
        {
            model.Remove(model.MinBy(pair => order(pair.Value)).Key);
        }

        if (!isHeld)
        {
            model[key] = entry;
        }
    }

    private readonly record struct Entry(int Weight, long Uses, long LastUse, long Inserted);

    private readonly struct ValueWeight : IEntryWeight<string, int>
    {
        public long Of(string key, int value) => value;
    }

    private readonly struct KeyedValueWeight : IEntryWeight<int, int>
    {
        public long Of(int key, int value) => value;
    }
}
