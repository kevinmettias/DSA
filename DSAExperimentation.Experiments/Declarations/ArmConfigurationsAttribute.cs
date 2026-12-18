namespace DSAExperimentation.Experiments.Declarations;

// Marks the benchmark class a family's arms are generated into (phase 5, P5.3). The class is a public partial class in
// the benchmarks project holding the family's workload and one method marked ArmTemplateAttribute: the arm every
// configuration runs, written once over the configuration. DSAExperimentation.Experiments.Generators writes into the
// class one [Benchmark] arm per configuration the family declares benchmarked, named as declared, its body the
// template's with the configuration's closed type and its factory's call in place of the template's type parameter and
// parameter; the configuration declared the baseline is the arm marked so. A factory parameter is the value of the
// class's member of the same name, capitalized: a property or constant is read, a method is called.
/// <summary>Marks the benchmark class a family's arms are generated into.</summary>
/// <param name="family">The family's declaration class.</param>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class ArmConfigurationsAttribute(Type family) : Attribute
{
    /// <summary>Gets the family's declaration class.</summary>
    public Type Family { get; } = family;
}
