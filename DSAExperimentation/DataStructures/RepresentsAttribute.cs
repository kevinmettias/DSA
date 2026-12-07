namespace DSAExperimentation.DataStructures;

// A witness's claim that it presents a structure through a particular model or contract (ARCHITECTURE.md
// §21.4, "represents"; owner, 2026-12-06): the Fenwick tree's query forest presents the tree as a forest
// over its positions without the tree holding one. Nothing else in the code states that claim - an
// interface says which contract a witness provides, not whose structure it presents - so the witness
// declares it, and the concept index reads the declaration as Declared evidence.
//
// Descriptive metadata only: nothing reads it at run time, it takes no part in dispatch or strategy
// selection, and it claims the relationship, not its correctness, which the witness's contract tests
// establish. A witness may present several structures, or one structure in several interpretations, so
// the attribute repeats; the interpretation names the view each declaration presents, which is what
// tells two witnesses of one structure apart.
/// <summary>Declares that the attributed witness presents a structure through a named interpretation.</summary>
/// <param name="structure">The structure presented; a generic one as its generic type definition.</param>
/// <param name="interpretation">The model or view the witness presents it through, such as "query forest".</param>
[AttributeUsage(AttributeTargets.Struct | AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public sealed class RepresentsAttribute(Type structure, string interpretation) : Attribute
{
    /// <summary>The structure the witness presents.</summary>
    public Type Structure { get; } = structure;

    /// <summary>The model or view the witness presents the structure through.</summary>
    public string Interpretation { get; } = interpretation;
}
