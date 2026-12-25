namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

// In a family with names, a parameter that has the type of a name has to say what it is. A constant with a string for a
// name would otherwise pass for a variable that somebody forgot to mark.
/// <summary>Marks a parameter that has the type of a name but neither stands for one nor binds one.</summary>
[AttributeUsage(AttributeTargets.Parameter)]
public sealed class LabelAttribute : Attribute;
