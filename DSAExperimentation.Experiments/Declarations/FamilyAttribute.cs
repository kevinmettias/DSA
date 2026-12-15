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
}
