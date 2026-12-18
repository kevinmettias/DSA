namespace DSAExperimentation.Benchmarks.Tests.Experiments;

// ExperimentsGeneratorProbe's sources and the names in them (phase 5, P5.2 and P5.3): a family of four counters - two
// declared Verified and benchmarked, one the baseline, one Admitted to the benchmark alone, and one Verified and not
// benchmarked - a family whose law suite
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

            [Configuration("Stepped", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
            public static Counter Stepped(int first, int step) => new(first, step);

            [Configuration("Benchmarked", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = "probe")]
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
        """;

    public const string Suite = """
        namespace Probe.Tests;

        public abstract class CounterLawTests<TCounter>
        {
            protected abstract TCounter Create(int first);

            public TCounter Made(int first) => Create(first);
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
