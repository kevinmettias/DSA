namespace DSAExperimentation.Experiments.Declarations;

// Declares one configuration (phase 5, P5.1; the owner's format of 2026-12-10): the attribute sits on a static factory
// method whose return type is the configuration's closed type and whose body is its construction, so the compiler checks
// both and the attribute carries only what code cannot say - the name, the rung (the implementation-specialization
// axis; mathematical, algorithmic and benchmark specialization stay with the contract, the specialization record and
// the benchmark metadata respectively, ARCHITECTURE 21.10), the role, the status, and the
// configuration's part in its family's benchmark: whether it is run there, whether it is the baseline, and whether its
// answers are comparable with the baseline's - and, for a configuration no law suite of its family runs, why not; and
// for a law suite of more than one type parameter, the arguments after the configuration's own closed type.
/// <summary>Declares a configuration on the static factory method that constructs it.</summary>
/// <param name="name">The configuration's name, as its law configuration and benchmark arm name it.</param>
/// <param name="rung">The rung of the specialization frontier it stands on.</param>
/// <param name="role">The part it plays in its family's comparisons.</param>
/// <param name="status">What its family's suites and benchmarks show of it.</param>
[AttributeUsage(AttributeTargets.Method, Inherited = false)]
public sealed class ConfigurationAttribute(string name, Rung rung, ConfigurationRole role, ConfigurationStatus status) : Attribute
{
    /// <summary>Gets the configuration's name.</summary>
    public string Name { get; } = name;

    /// <summary>Gets the rung it stands on.</summary>
    public Rung Rung { get; } = rung;

    /// <summary>Gets the part it plays.</summary>
    public ConfigurationRole Role { get; } = role;

    /// <summary>Gets its status.</summary>
    public ConfigurationStatus Status { get; } = status;

    /// <summary>Gets or sets whether the family's benchmark class runs it.</summary>
    public bool Benchmarked { get; init; }

    /// <summary>Gets or sets the benchmark arm's name when it differs from the configuration's name; null uses the
    /// configuration's name.</summary>
    public string? ArmName { get; init; }

    /// <summary>Gets or sets the [ArmTemplate] method's name when the family's benchmark class declares more than
    /// one template; null selects the class's default template.</summary>
    public string? Template { get; init; }

    /// <summary>Gets or sets whether it is the family's benchmark baseline.</summary>
    public bool Baseline { get; init; }

    /// <summary>Gets or sets whether its answers are comparable with the baseline's; false where they differ by design.</summary>
    public bool Comparable { get; init; } = true;

    /// <summary>Gets or sets the law suite's name when this configuration runs a refined suite of its family's contract
    /// rather than the family's default; null when it runs the family's law suite.</summary>
    public string? LawSuite { get; init; }

    /// <summary>Gets or sets why no law suite of its family runs it; given exactly when its status is short of Verified or Measured.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets or sets the generic arguments the family's law suite takes after the factory's return type, for a
    /// suite of more than one type parameter - such as the order a priority queue ranks by.</summary>
    public Type[]? LawSuiteArguments { get; init; }

    /// <summary>Gets or sets the run that measured it, such as <c>run 30</c>; given exactly when its status is Measured.</summary>
    public string? MeasuredRun { get; init; }

    /// <summary>Gets or sets whether that measurement is exploratory or established; given non-None exactly when its
    /// status is Measured. An enum rather than a nullable enum because an attribute argument cannot be nullable.</summary>
    public MeasurementStanding MeasuredStanding { get; init; }

    /// <summary>Gets or sets which quantities the measurement reports; non-empty exactly when its status is Measured, because
    /// execution time, allocation, retained bytes and peak working set are distinct measurements.</summary>
    public MeasurementMetric MeasuredMetrics { get; init; }
}
