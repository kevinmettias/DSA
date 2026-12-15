namespace DSAExperimentation.Benchmarks.Tests.Experiments;

// LawGeneratorProbe's sources and the names in them: a family of three counters, two declared Verified and one
// Admitted; a family whose law suite does not exist; the suite; and the classes marked for each family.
internal static class LawProbeConstants
{
    public const string Family = """
        using DSAExperimentation.Experiments.Declarations;

        namespace Probe.Families;

        public sealed class Counter(int first, int step)
        {
            public int First { get; } = first;

            public int Step { get; } = step;
        }

        [Family(typeof(Counter), LawSuite = "CounterLawTests")]
        public static class CounterConfigurations
        {
            [Configuration("Plain", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified)]
            public static Counter Plain(int first) => new(first, 1);

            [Configuration("Stepped", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
            public static Counter Stepped(int first, int step) => new(first, step);

            [Configuration("Benchmarked", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = "probe")]
            public static Counter Unlawful() => new(0, 1);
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

    public const string Holder = """
        using DSAExperimentation.Experiments.Declarations;

        namespace Probe.Tests;

        [LawConfigurations(typeof(Probe.Families.CounterConfigurations))]
        public static partial class CounterLaws
        {
            private static int Step() => 3;
        }
        """;

    public const string UnsuitedHolder = """
        using DSAExperimentation.Experiments.Declarations;

        namespace Probe.Tests;

        [LawConfigurations(typeof(Probe.Families.UnsuitedConfigurations))]
        public static partial class UnsuitedLaws;
        """;

    public const string HolderNamespace = "Probe.Tests";
    public const string HolderClass = "CounterLaws";
    public const string HolderName = $"{HolderNamespace}.{HolderClass}";
    public const string SuiteName = "CounterLawTests";
    public const string MissingSuiteName = "MissingLawTests";
    public const string FamilyName = "Probe.Families.CounterConfigurations";
    public const string CounterName = "Probe.Families.Counter";
    public const string PlainFactory = "Plain";
    public const string SteppedFactory = "Stepped";
}
