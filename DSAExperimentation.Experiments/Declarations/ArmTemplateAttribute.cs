namespace DSAExperimentation.Experiments.Declarations;

// Marks the arm a benchmark class's generated arms are written from (phase 5, P5.3): a generic method of one type
// parameter taking the configuration as its one parameter, its body one expression - the family's consumer called with
// the configuration and the workload, as a hand-written arm calls it. Its other attributes, such as the arm's
// [BenchmarkScope], are copied onto every generated arm. When Prepared is true, the generated part builds each
// configuration once in PrepareDeclaredConfigurations and each arm reads the stored field instead of calling the
// factory, for use-only benchmarks that prepare ahead of the timed query.
/// <summary>Marks the method a benchmark class's generated arms are written from.</summary>
[AttributeUsage(AttributeTargets.Method, Inherited = false)]
public sealed class ArmTemplateAttribute : Attribute
{
    /// <summary>Gets or sets whether each configuration is built once in a generated preparation method and read
    /// from a field by its arm; false when the arm calls the factory itself.</summary>
    public bool Prepared { get; init; }
}
