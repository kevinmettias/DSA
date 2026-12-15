namespace DSAExperimentation.Experiments.Declarations;

// Marks the class a family's law configurations are generated into (phase 5, P5.2). The class is a static partial class
// in a test project; DSAExperimentation.Experiments.Generators writes into it one nested class per configuration the
// family declares Verified, named as declared, deriving the family's law suite closed over the configuration's type,
// its Create calling the configuration's factory. A factory parameter the suite's Create also takes is passed through;
// any other is the value of the class's member of the same name, capitalized - a seed, a fixed capacity, a scope - so
// what a test chooses stays in the test and what the configuration is stays in its declaration.
/// <summary>Marks the class a family's law configurations are generated into.</summary>
/// <param name="family">The family's declaration class.</param>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class LawConfigurationsAttribute(Type family) : Attribute
{
    /// <summary>Gets the family's declaration class.</summary>
    public Type Family { get; } = family;
}
