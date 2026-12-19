using System.CodeDom.Compiler;
using System.Reflection;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Tests.Experiments;

// Phase 5's declarations against the law suites (P5.1): every declared family states one contract its configurations all
// implement, names each configuration once and names a law suite that exists, and the configurations its law suite runs
// - every concrete class in this assembly deriving from that suite, read for the closed type it is configured with - are
// exactly the configurations it declares Verified. A configuration added to a law file and not declared fails here, and
// so does a declaration whose configuration no law suite runs. DSAExperimentation.Benchmarks.Tests holds the same check
// against the benchmark arms.
public sealed partial class FamilyDeclarationsTests
{
    public static TheoryData<string> Families { get; } = [.. FamilyDeclarations.All.Select(family => family.Declaration.Name)];

    [Fact]
    public void All_DeclaresTheAuthorizedFamilies() =>
        Assert.Equal(
            ["AllocatorConfigurations", "ArrayTreeWalkConfigurations", "BinaryTreeFoldFormConfigurations", "BinaryTreeOrderContractsConfigurations", "BinaryTreeRepresentationConfigurations", "BitboardGameConfigurations", "BitboardGameContractsConfigurations", "BoundedDequeConfigurations", "BoundedQueueConfigurations", "BufferCapacityConfigurations", "CommonPrefixConfigurations",
             "CompleteTreeHeapConfigurations", "ConnectFourSearchConfigurations", "ConnectedComponentsOrderConfigurations", "ContiguousAllocatorConfigurations", "CursorSequenceConfigurations",
             "DagSuccessorContractsConfigurations", "DeadlineQueueConfigurations", "DecreaseKeyFrontierConfigurations", "DequeConfigurations", "DisjointSetsConfigurations", "ExpiringSetConfigurations",
             "FoldTierConfigurations", "GenerationalArenaConfigurations", "GomokuSearchConfigurations", "GridShortestPathConfigurations", "HammingMutationSearchConfigurations", "HammingValueDistanceConfigurations", "HeapSiftConfigurations",
             "IndexedPriorityQueueConfigurations", "IntervalOverlapConfigurations", "KeyedDisjointSetsConfigurations", "KruskalPartitionConfigurations", "LfuCacheConfigurations",
             "LowestCommonAncestorConfigurations", "LruCacheConfigurations", "MaxXorSetConfigurations",
             "MeldImplementationConfigurations", "MeldablePriorityQueueConfigurations", "MergeSortSequenceConfigurations",
             "MultiPatternMatcherConfigurations", "MutableSequenceConfigurations", "OrderStatisticSetConfigurations",
             "OrderedSetConfigurations", "ParetoFrontierConfigurations", "PointAddRangeQueryConfigurations", "PointAddRectangleQueryConfigurations", "PointRectangleCountsConfigurations", "PredecessorsConfigurations",
             "PrefixMapConfigurations", "PriorityQueueConfigurations",
             "PropertyMapConfigurations", "QueueConfigurations", "RangeAddRangeQueryConfigurations", "RateLimitPolicyConfigurations", "RectangleQueryConfigurations",
             "ReduceOrderConfigurations", "RetrogradeAnalysisConfigurations", "RightToLeftBinaryTreeConstructionConfigurations", "RightToLeftBinaryTreeContractsConfigurations", "RightToLeftBinaryTreeReadingsConfigurations", "ShortestPathHeuristicConfigurations", "SlidingWindowLimiterConfigurations", "SmallestFreeAllocatorConfigurations", "StackConfigurations",
             "StateSpaceWalkConfigurations", "SubstringIndexBenchmarkConfigurations", "SubstringIndexConfigurations", "TreeFoldEvaluationConfigurations", "TreeSuccessorContractsConfigurations", "TrieKeyConfigurations", "UnweightedRepresentationConfigurations",
             "VisitGuardConfigurations", "WeightedRepresentationConfigurations", "WeightedSuccessorsConfigurations",
             "WindowAggregateConfigurations", "XorMultisetConfigurations"],
            FamilyDeclarations.All.Select(family => family.Declaration.Name));

    [Theory]
    [MemberData(nameof(Families))]
    public void Configurations_EachImplementTheContractUnderAUniqueName(string family)
    {
        var declared = Family(family);

        Assert.All(declared.Configurations, configuration => Assert.True(
            declared.States(configuration.ClosedType),
            $"{configuration.Name} does not implement {declared.Facts.Contract.Name}"));
        Assert.Equal(declared.Configurations.Count, declared.Configurations.Select(configuration => configuration.Name).Distinct().Count());
    }

    [Theory]
    [MemberData(nameof(Families))]
    public void Configurations_DeclaredVerified_AreExactlyTheLawSuitesConfigurations(string family)
    {
        var declared = Family(family);
        var verified = declared.Configurations.Where(configuration =>
            configuration.Facts.Status is ConfigurationStatus.Verified or ConfigurationStatus.Measured);

        foreach (var group in verified.GroupBy(configuration => configuration.Facts.LawSuite ?? declared.Facts.LawSuite))
        {
            var suiteName = group.Key ?? throw new InvalidOperationException($"{declared.Declaration.Name} names no law suite.");
            var suite = LawSuite(suiteName);

            if (suite.IsGenericTypeDefinition)
            {
                Assert.Equal(
                    Sorted(group.Select(configuration => configuration.ClosedType)),
                    Sorted(ConfigurationsOf(suite)));
            }
            else
            {
                Assert.Equal(
                    Sorted(group.Select(configuration => configuration.Name)),
                    Sorted(ConfigurationTypesOf(suite).Select(type => type.Name)));
            }
        }
    }

    [Theory]
    [MemberData(nameof(Families))]
    public void LawConfigurations_EachDeclaredVerified_AreGeneratedFromTheDeclaration(string family)
    {
        var declared = Family(family);
        var suites = declared.Configurations
            .Where(configuration => configuration.Facts.Status is ConfigurationStatus.Verified or ConfigurationStatus.Measured)
            .Select(configuration => configuration.Facts.LawSuite ?? declared.Facts.LawSuite)
            .Distinct();

        foreach (var suiteName in suites)
        {
            var suite = LawSuite(suiteName);

            Assert.All(ConfigurationTypesOf(suite), type =>
            {
                var generated = type.GetCustomAttribute<GeneratedCodeAttribute>(inherit: false);

                Assert.True(
                    generated?.Tool == "LawConfigurationGenerator",
                    $"{type.FullName} is not generated from {declared.Declaration.Name} by LawConfigurationGenerator");
            });
        }
    }

    // P5.1 declares only what its families' suites run today: a law suite (Verified) or the benchmark (Admitted).
    [Theory]
    [MemberData(nameof(Families))]
    public void Status_EachConfiguration_IsRunByASuiteOfItsFamily(string family) =>
        Assert.All(Family(family).Configurations, configuration => Assert.True(
            configuration.Facts.Status is ConfigurationStatus.Verified or ConfigurationStatus.Measured
                || (configuration.Facts.Status == ConfigurationStatus.Admitted && configuration.Facts.Benchmarked),
            $"{configuration.Name} is declared {configuration.Facts.Status} and no suite of its family runs it"));

    [Theory]
    [MemberData(nameof(Families))]
    public void Reason_Given_ExactlyWhenNoLawSuiteOfTheFamilyRunsTheConfiguration(string family) =>
        Assert.All(Family(family).Configurations, configuration => Assert.True(
            (configuration.Facts.Status is not (ConfigurationStatus.Verified or ConfigurationStatus.Measured))
                == !string.IsNullOrWhiteSpace(configuration.Facts.Reason),
            $"{configuration.Name} is declared {configuration.Facts.Status} with reason '{configuration.Facts.Reason}'"));

    [Theory]
    [MemberData(nameof(Families))]
    public void Measured_NamesItsRunStandingAndMetrics_ExactlyWhenStatusIsMeasured(string family) =>
        Assert.All(Family(family).Configurations, configuration => Assert.True(
            (configuration.Facts.Status == ConfigurationStatus.Measured)
                == (!string.IsNullOrWhiteSpace(configuration.Facts.MeasuredRun)
                    && configuration.Facts.MeasuredStanding != MeasurementStanding.None
                    && configuration.Facts.MeasuredMetrics != MeasurementMetric.None),
            $"{configuration.Name} is declared {configuration.Facts.Status} with run '{configuration.Facts.MeasuredRun}', standing '{configuration.Facts.MeasuredStanding}' and metric '{configuration.Facts.MeasuredMetrics}'"));

    // The harness reads a declared family's reason in place of a hand-listed entry (P5.3), so the reason and the flags
    // it explains cannot disagree.
    [Theory]
    [MemberData(nameof(Families))]
    public void Incomparable_Stated_ExactlyWhenAConfigurationIsDeclaredNotComparable(string family)
    {
        var declared = Family(family);

        Assert.Equal(
            declared.Configurations.Any(configuration => !configuration.Facts.Comparable),
            !string.IsNullOrWhiteSpace(declared.Facts.Incomparable));
    }

    private static DeclaredFamily Family(string name) => FamilyDeclarations.All.Single(family => family.Declaration.Name == name);

    // The law suite the family names, generic or not, found in this assembly.
    private static Type LawSuite(string? name)
    {
        Assert.NotNull(name);
        var suite = typeof(FamilyDeclarationsTests).Assembly.GetTypes()
            .SingleOrDefault(type => type.IsAbstract && type.Name.Split('`')[0] == name);
        Assert.True(suite is not null, $"no law suite named {name}");
        return suite;
    }

    // The concrete configuration classes of a law suite, each a nested class deriving it.
    private static IEnumerable<Type> ConfigurationTypesOf(Type suite) =>
        typeof(FamilyDeclarationsTests).Assembly.GetTypes()
            .Where(type => !type.IsAbstract)
            .Where(type => type.BaseType is { } baseType
                && (suite.IsGenericTypeDefinition
                    ? baseType.IsGenericType && baseType.GetGenericTypeDefinition() == suite
                    : baseType == suite));

    // The closed type each concrete configuration of a generic law suite is configured with.
    private static IEnumerable<Type> ConfigurationsOf(Type suite) =>
        ConfigurationTypesOf(suite).Select(type => type.BaseType!.GetGenericArguments()[0]);

    private static List<string> Sorted(IEnumerable<Type> types) => [.. types.Select(type => type.ToString()).Order(StringComparer.Ordinal)];

    private static List<string> Sorted(IEnumerable<string> names) => [.. names.Order(StringComparer.Ordinal)];
}
