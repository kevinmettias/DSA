namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

// The mark is the whole description of a family without names: the parts of a case are its parameters of the family's own
// type, alone or in an ImmutableArray, in the order in which they are declared. DSAExperimentation.Generators reads the
// cases and writes ITerm, INamedTerm when a case is an Occurrence, one fold with a method for each case, and a
// constructor that keeps the family closed. It refuses a case it cannot read, so no case can be left out.
/// <summary>Marks an abstract record whose sealed cases are the nodes of one family of terms.</summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class TermFamilyAttribute : Attribute;
