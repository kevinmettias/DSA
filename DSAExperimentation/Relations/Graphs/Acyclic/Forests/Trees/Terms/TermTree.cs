namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

// The unique ancestry a tree promises is by position and by construction: a term is immutable, so its parts are older
// than it is. One object may stand at two positions, and a walk then meets it twice, as two terms would be met.
/// <summary>A term as a tree whose vertices are its nodes.</summary>
/// <typeparam name="TTerm">The family of terms.</typeparam>
public readonly struct TermTree<TTerm> : ITreeSuccessors<TTerm, TermParts<TTerm>>
    where TTerm : class, ITerm<TTerm>
{
    /// <inheritdoc/>
    public TermParts<TTerm> Successors(TTerm vertex) => new(vertex);
}
