namespace DSAExperimentation.Experiments.Declarations;

// Marks a class as one family's declaration (phase 5, P5.1): the contract its configurations state, and by name the law
// suite and the benchmark class that run them today. The names are strings because this assembly may see neither the
// tests nor the benchmarks; the declaration tests resolve each name and fail when one names nothing.
/// <summary>Marks a class as the declaration of one family's configurations.</summary>
/// <param name="contract">The contract every configuration of the family states.</param>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class FamilyAttribute(Type contract) : Attribute
{
    /// <summary>Gets the contract every configuration of the family states.</summary>
    public Type Contract { get; } = contract;

    /// <summary>Gets or sets the generic law suite's name, such as <c>SmallestFreeAllocatorLawTests</c>; null when none.</summary>
    public string? LawSuite { get; init; }

    /// <summary>Gets or sets the benchmark class's name, such as <c>SmallestFreeAllocatorBenchmarks</c>; null when none.</summary>
    public string? Benchmark { get; init; }

    /// <summary>Gets or sets a second benchmark class sharing these configurations under another workload, such as a
    /// balanced and a skewed tree shape or a use-only twin preparing them ahead; null when none.</summary>
    public string? SecondBenchmark { get; init; }

    /// <summary>Gets or sets the holder method that wraps each constructed configuration in a prepared benchmark's
    /// generated preparation, such as <c>Filled</c>, or null when the factory's value is stored as is.</summary>
    public string? Preparation { get; init; }

    /// <summary>Gets or sets why some configurations' answers differ from the baseline's by design; given exactly when one
    /// is declared not comparable (P5.3, in place of the family's entry in the harness's list of such classes).</summary>
    public string? Incomparable { get; init; }
}
