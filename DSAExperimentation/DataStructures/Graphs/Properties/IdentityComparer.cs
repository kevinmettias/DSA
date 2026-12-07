namespace DSAExperimentation.DataStructures.Graphs.Properties;

// An identity witness as the comparer the BCL's hash collections take: one shared instance per witness,
// since the witness's members are static and the comparer holds nothing.
internal sealed class IdentityComparer<TVertex, TIdentity> : IEqualityComparer<TVertex>
    where TVertex : notnull
    where TIdentity : struct, IVertexIdentity<TVertex>
{
    public static readonly IdentityComparer<TVertex, TIdentity> Instance = new();

    private IdentityComparer()
    {
    }

    public bool Equals(TVertex? x, TVertex? y) => x is null ? y is null : y is not null && TIdentity.Same(x, y);

    public int GetHashCode(TVertex obj) => TIdentity.HashOf(obj);
}
