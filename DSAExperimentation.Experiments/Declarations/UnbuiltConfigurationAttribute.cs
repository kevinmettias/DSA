namespace DSAExperimentation.Experiments.Declarations;

// Names a configuration its family has not built (phase 5, P5.4): possible, compatible or excluded, with the reason. A
// built configuration declares itself on its factory method; one not built has no factory, so it is declared on the
// family's class, and the index and the coverage page show it beside the built ones. The generators read only factory
// methods, so an unbuilt configuration gets no law configuration and no benchmark arm.
/// <summary>Names a configuration the family has not built, on the family's declaring class.</summary>
/// <param name="name">The configuration's name, distinct from every built configuration of the family.</param>
/// <param name="rung">The rung of the specialization frontier it would stand on.</param>
/// <param name="role">The part it would play in its family's comparisons.</param>
/// <param name="status">Possible, Compatible or Excluded.</param>
/// <param name="reason">Why it is not built; for an excluded one, why it will not be.</param>
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = true)]
public sealed class UnbuiltConfigurationAttribute(
    string name, Rung rung, ConfigurationRole role, ConfigurationStatus status, string reason) : Attribute
{
    /// <summary>Gets the configuration's name.</summary>
    public string Name { get; } = name;

    /// <summary>Gets the rung it would stand on.</summary>
    public Rung Rung { get; } = rung;

    /// <summary>Gets the part it would play.</summary>
    public ConfigurationRole Role { get; } = role;

    /// <summary>Gets its status: Possible, Compatible or Excluded.</summary>
    public ConfigurationStatus Status { get; } = status;

    /// <summary>Gets why it is not built.</summary>
    public string Reason { get; } = reason;
}
