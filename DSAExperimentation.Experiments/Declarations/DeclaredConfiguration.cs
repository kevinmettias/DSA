using System.Reflection;

namespace DSAExperimentation.Experiments.Declarations;

// One declared configuration as the declaration readers see it (phase 5, P5.1): the attribute's facts beside the closed
// type and the factory that constructs it.
/// <summary>One declared configuration: its facts, its closed type and its factory.</summary>
/// <param name="Name">The configuration's name.</param>
/// <param name="ClosedType">The closed type the factory returns.</param>
/// <param name="Facts">The attribute's facts: rung, role, status and its part in the benchmark.</param>
/// <param name="Factory">The static factory method that constructs it.</param>
public sealed record DeclaredConfiguration(string Name, Type ClosedType, ConfigurationAttribute Facts, MethodInfo Factory);
