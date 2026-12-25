namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Bounded;

// How many child positions each vertex of a bounded tree has (program S): the arity dimension as a static
// witness, so a bounded tree's position arithmetic is a constant the compiler sees. BinaryArity is the one the
// library ships; a caller's own witness gives a ternary or wider tree over the same code.
/// <summary>The number of child positions each vertex of a bounded tree has.</summary>
public interface IArity
{
    /// <summary>The number of child positions per vertex, at least 1.</summary>
    static abstract int Degree { get; }
}
