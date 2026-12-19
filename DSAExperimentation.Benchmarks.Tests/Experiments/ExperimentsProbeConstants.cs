namespace DSAExperimentation.Benchmarks.Tests.Experiments;

// ExperimentsGeneratorProbe's sources and the names in them (phase 5, P5.2 and P5.3): a family of four counters - one
// declared Verified and benchmarked, one Measured over the law suite, one Measured over the benchmark alone with a
// Reason, and one Verified and not benchmarked - a family whose law suite
// does not exist, the law suite, and the classes marked for each generator, one benchmark class with its arm template and
// one without.
internal static class ExperimentsProbeConstants
{
    public const string Family = """
        using DSAExperimentation.Experiments.Declarations;

        namespace Probe.Families;

        public interface ICounter
        {
            int First { get; }
        }

        public sealed class Counter(int first, int step) : ICounter
        {
            public int First { get; } = first;

            public int Step { get; } = step;
        }

        [Family(typeof(Counter), LawSuite = "CounterLawTests", Benchmark = "CounterBenchmarks")]
        public static class CounterConfigurations
        {
            [Configuration("Plain", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true, Baseline = true)]
            public static Counter Plain(int first) => new(first, 1);

            [Configuration("Stepped", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
                MeasuredRun = "run 1", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime)]
            public static Counter Stepped(int first, int step) => new(first, step);

            [Configuration("Benchmarked", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true, Reason = "probe",
                MeasuredRun = "run 1", MeasuredStanding = MeasurementStanding.Exploratory, MeasuredMetrics = MeasurementMetric.ExecutionTime)]
            public static Counter Unlawful() => new(0, 1);

            [Configuration("Doubled", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
            public static Counter Doubled(int first) => new(first, 2);
        }

        [Family(typeof(Counter), LawSuite = "MissingLawTests")]
        public static class UnsuitedConfigurations
        {
            [Configuration("Plain", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified)]
            public static Counter Plain(int first) => new(first, 1);
        }

        [Family(typeof(Counter), LawSuite = "OrderedCounterLawTests")]
        public static class OrderedConfigurations
        {
            [Configuration("Plain", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, LawSuiteArguments = new[] { typeof(int) })]
            public static Counter Plain(int first) => new(first, 1);
        }
        """;

    public const string Suite = """
        namespace Probe.Tests;

        public abstract class CounterLawTests<TCounter>
        {
            protected abstract TCounter Create(int first);

            public TCounter Made(int first) => Create(first);
        }

        public abstract class OrderedCounterLawTests<TConfiguration, TOrder>
        {
            protected abstract TConfiguration Create();
        }
        """;

    public const string LawHolder = """
        using DSAExperimentation.Experiments.Declarations;

        namespace Probe.Tests;

        [LawConfigurations(typeof(Probe.Families.CounterConfigurations))]
        public static partial class CounterLaws
        {
            private static int Step() => 3;
        }
        """;

    public const string UnsuitedLawHolder = """
        using DSAExperimentation.Experiments.Declarations;

        namespace Probe.Tests;

        [LawConfigurations(typeof(Probe.Families.UnsuitedConfigurations))]
        public static partial class UnsuitedLaws;
        """;

    public const string OrderedLawHolder = """
        using DSAExperimentation.Experiments.Declarations;

        namespace Probe.Tests;

        [LawConfigurations(typeof(global::Probe.Families.OrderedConfigurations))]
        public static partial class OrderedLaws
        {
            private const int First = 3;
        }
        """;

    public const string ArmHolder = """
        using DSAExperimentation.Experiments.Declarations;
        using Probe.Families;

        namespace Probe.Benchmarks;

        [ArmConfigurations(typeof(CounterConfigurations))]
        public partial class CounterBenchmarks
        {
            private const int First = 5;

            private readonly int[] _script = [1, 2, 3];

            public int Step { get; set; } = 3;

            [ArmTemplate]
            [System.ComponentModel.Description("probe")]
            private int Arm<TCounter>(TCounter configuration)
                where TCounter : ICounter =>
                configuration.First + _script.Length;
        }
        """;

    public const string TemplatelessArmHolder = """
        using DSAExperimentation.Experiments.Declarations;

        namespace Probe.Benchmarks;

        [ArmConfigurations(typeof(Probe.Families.CounterConfigurations))]
        public partial class TemplatelessBenchmarks;
        """;

    // P5.5's fixture: a family whose law suite has a fact and whose benchmark class has a template, with neither
    // holder naming the configuration a declaration adds.
    public static string FixtureFamily(string configuration) => $$"""
        using DSAExperimentation.Experiments.Declarations;

        namespace Probe.Fixtures;

        public interface IMeasured
        {
            int Value { get; }
        }

        public sealed class PlainMeasured(int value) : IMeasured
        {
            public int Value { get; } = value;
        }

        public sealed class AddedMeasured(int value) : IMeasured
        {
            public int Value { get; } = value;
        }

        [Family(typeof(IMeasured), LawSuite = "FixtureLawTests", Benchmark = "FixtureBenchmarks")]
        public static class FixtureConfigurations
        {
            [Configuration("Plain", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true, Baseline = true)]
            public static PlainMeasured Plain(int first) => new(first);

        {{configuration}}
        }
        """;

    public const string FixtureConfiguration = """
        [Configuration("Added", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
        public static AddedMeasured Added(int first) => new(first + 1);
        """;

    public const string FixtureSuite = """
        using Probe.Fixtures;

        namespace Probe.Facilities;

        public abstract class FixtureLawTests<TConfiguration>
            where TConfiguration : class, IMeasured
        {
            protected abstract TConfiguration Create(int first);

            [Xunit.Fact]
            public void Create_GivesAConfiguration()
            {
                var configuration = Create(7);
                Xunit.Assert.True(configuration is not null);
            }
        }
        """;

    public const string FixtureLawHolder = """
        using DSAExperimentation.Experiments.Declarations;

        namespace Probe.Facilities;

        [LawConfigurations(typeof(global::Probe.Fixtures.FixtureConfigurations))]
        public static partial class FixtureLaws;
        """;

    public const string FixtureArmHolder = """
        using DSAExperimentation.Experiments.Declarations;
        using Probe.Fixtures;

        namespace Probe.Benchmarks;

        [ArmConfigurations(typeof(global::Probe.Fixtures.FixtureConfigurations))]
        public partial class FixtureBenchmarks
        {
            private const int First = 5;

            [ArmTemplate]
            private int Arm<TConfiguration>(TConfiguration configuration)
                where TConfiguration : class, IMeasured =>
                configuration.Value;
        }
        """;

    public const string FixtureLawHolderName = "Probe.Facilities.FixtureLaws";
    public const string FixtureArmHolderName = "Probe.Benchmarks.FixtureBenchmarks";
    public const string FixtureConfigurationName = "Added";

    public const string LawHolderNamespace = "Probe.Tests";
    public const string LawHolderClass = "CounterLaws";
    public const string LawHolderName = $"{LawHolderNamespace}.{LawHolderClass}";
    public const string ArmHolderNamespace = "Probe.Benchmarks";
    public const string ArmHolderClass = "CounterBenchmarks";
    public const string ArmHolderName = $"{ArmHolderNamespace}.{ArmHolderClass}";
    public const string SuiteName = "CounterLawTests";
    public const string MissingSuiteName = "MissingLawTests";
    public const string FamilyName = "Probe.Families.CounterConfigurations";
    public const string CounterName = "Probe.Families.Counter";
    public const string PlainFactory = "Plain";
    public const string SteppedFactory = "Stepped";
    public const string BenchmarkedName = "Benchmarked";
    public const string UnlawfulFactory = "Unlawful";
    public const string DoubledFactory = "Doubled";
}
