namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

// A real character of a finite group, written out as its value at each element, every character of one group in the same
// order of elements. The pairing (1/|G|) sum over g of a(g) b(g) is the number of ways to match an irreducible part of one
// representation with an equivalent part of the other, because distinct irreducibles are orthogonal. It is 0 exactly when
// the two have no irreducible part in common.
/// <summary>The arithmetic of a finite group's real characters.</summary>
public static class RealCharacter
{
    private const string DifferentGroups = "The characters list different numbers of elements, or none.";

    /// <summary>Counts the matches between the irreducible parts of two representations.</summary>
    /// <param name="left">One character, its value at each element.</param>
    /// <param name="right">The other, over the same elements in the same order.</param>
    /// <returns>The dimension of the space of equivariant maps between them.</returns>
    /// <exception cref="ArgumentException">The lengths differ, or there are no elements.</exception>
    public static double Pairing(IReadOnlyList<double> left, IReadOnlyList<double> right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (left.Count == 0 || left.Count != right.Count)
        {
            throw new ArgumentException(DifferentGroups, nameof(right));
        }

        return left.Zip(right, (first, second) => first * second).Sum() / left.Count;
    }

    // The eigenvalues of g on the symmetric square are the products of pairs of its eigenvalues, each unordered pair once,
    // and their sum is half of the square of the sum plus the sum of the squares.
    /// <summary>Computes the character of a representation's symmetric square.</summary>
    /// <param name="character">The representation's character, its value at each element.</param>
    /// <param name="squareOf">For each element, the index of its square.</param>
    /// <returns>The character of the symmetric part of the representation times itself.</returns>
    /// <exception cref="ArgumentException">The lengths differ, or there are no elements.</exception>
    public static double[] SymmetricSquare(IReadOnlyList<double> character, IReadOnlyList<int> squareOf)
    {
        ArgumentNullException.ThrowIfNull(character);
        ArgumentNullException.ThrowIfNull(squareOf);

        if (character.Count == 0 || character.Count != squareOf.Count)
        {
            throw new ArgumentException(DifferentGroups, nameof(squareOf));
        }

        return [.. character.Zip(squareOf, (value, square) => ((value * value) + character[square]) / 2)];
    }
}
