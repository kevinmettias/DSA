namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

/// <summary>The parts of one node of a term, read in place.</summary>
/// <typeparam name="TTerm">The family of terms.</typeparam>
/// <param name="node">The node.</param>
public readonly struct TermParts<TTerm>(TTerm node) : IChildren<TTerm>
    where TTerm : class, ITerm<TTerm>
{
    /// <inheritdoc/>
    public int Count => node.PartCount;

    /// <inheritdoc/>
    public TTerm Get(int index) => node.Part(index);
}
