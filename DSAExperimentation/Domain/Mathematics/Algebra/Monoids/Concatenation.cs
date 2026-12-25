namespace DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

// Joining strings in order: associative, with the empty string as the identity, and nothing more. It is the
// chain's witness for exactly IMonoid - the position a range structure must reach for when its arithmetic needs
// only that two adjacent ranges can be merged (program Y, proof C).
//
// What it is not is the point of it. Joining does not commute: "ab" is not "ba", so no range can be read as a
// difference of prefixes and no value can be accumulated into a position out of order. Nothing undoes an append,
// so there is no inverse. Joining a value with itself doubles it, so it is not idempotent and overlapping
// windows cannot be combined. A structure demanding IAbelianGroup, IGroup or IIdempotentMonoid therefore cannot
// be named over it at all - the compiler refuses the type, which is the strongest form the refusal can take.
//
// Numeric domain: none. Strings are exact, and the only bound is length: a join whose result would exceed
// String's maximum length throws, as any string concatenation does.
/// <summary>Combines strings by joining them in order, with the empty string as the identity.</summary>
public readonly struct Concatenation : IMonoid<string>
{
    /// <summary>The empty string, which joining leaves either side unchanged.</summary>
    public static string Identity => string.Empty;

    /// <summary>Joins the left string and the right one, in that order.</summary>
    /// <param name="left">The string that comes first.</param>
    /// <param name="right">The string that follows it.</param>
    /// <returns>The two joined.</returns>
    public static string Combine(string left, string right) => left + right;
}
