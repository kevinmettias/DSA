namespace DSAExperimentation.Learning.Practice;

/// <summary>One checked-in invariant of a concrete finite mathematical object.</summary>
/// <param name="Object">The concrete object, such as S3 or a triangle complex.</param>
/// <param name="Invariant">The invariant name.</param>
/// <param name="Value">The known invariant value.</param>
public sealed record InvariantRecord(string Object, string Invariant, string Value);

/// <summary>
/// The math problem corpus: known finite objects and their invariants, written down from the literature.
/// InvariantCatalogTests computes every value again with the library's engines.
/// </summary>
public static class InvariantCatalog
{
    /// <summary>The checked-in snapshot of known invariants.</summary>
    public static IReadOnlyList<InvariantRecord> Entries { get; } =
    [
        new("S3", "class sizes by cycle type", "1,1,1: 1; 1,2: 3; 3: 2"),
        new("S3", "character table", "[1, 1, 1], [1, -1, 1], [2, 0, -1]"),
        new("F5 curve y^2 = x^3 - x", "point count", "8 including infinity"),
        new("2-simplex", "rational Betti numbers", "[1, 0, 0]"),
        new("triangle boundary", "rational Betti numbers", "[1, 1]"),
        new("7-vertex torus", "rational Betti numbers", "[1, 2, 1]"),
        new("C3", "character table", "[1, 1, 1], [1, w, w^2], [1, w^2, w]"),
    ];

    /// <summary>Looks up the records for one concrete object.</summary>
    /// <param name="objectName">The object name.</param>
    /// <returns>The matching records.</returns>
    public static IReadOnlyList<InvariantRecord> ForObject(string objectName)
    {
        ArgumentNullException.ThrowIfNull(objectName);
        return [.. Entries.Where(entry => string.Equals(entry.Object, objectName, StringComparison.Ordinal))];
    }
}
