namespace DSAExperimentation.Experiments.Declarations;

// Marks the arm a benchmark class's generated arms are written from (phase 5, P5.3): a generic method of one type
// parameter taking the configuration as its one parameter, its body one expression - the family's consumer called with
// the configuration and the workload, as a hand-written arm calls it. Its other attributes, such as the arm's
// [BenchmarkScope], are copied onto every generated arm.
/// <summary>Marks the method a benchmark class's generated arms are written from.</summary>
[AttributeUsage(AttributeTargets.Method, Inherited = false)]
public sealed class ArmTemplateAttribute : Attribute;
