namespace DSAExperimentation.Relations.Equivalences;

// An array's own equality is that it is the same array. A search over arrays, of a permutation's images, a root's
// coefficients or a path's vertices, has to know one it has met by what it holds.
/// <summary>Arrays as equal when they hold equal elements in the same order.</summary>
/// <typeparam name="Element">The element type.</typeparam>
public sealed class SequenceEquality<Element> : IEqualityComparer<Element[]>
{
    /// <summary>The one comparer, which holds nothing.</summary>
    public static SequenceEquality<Element> Instance { get; } = new();

    /// <inheritdoc/>
    public bool Equals(Element[]? x, Element[]? y) => x is null || y is null ? ReferenceEquals(x, y) : x.AsSpan().SequenceEqual(y);

    /// <inheritdoc/>
    public int GetHashCode(Element[] obj)
    {
        ArgumentNullException.ThrowIfNull(obj);

        var hash = new HashCode();

        foreach (var element in obj)
        {
            hash.Add(element);
        }

        return hash.ToHashCode();
    }
}
