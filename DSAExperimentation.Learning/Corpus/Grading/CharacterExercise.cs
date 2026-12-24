using System.Numerics;

namespace DSAExperimentation.Learning.Corpus.Grading;

// The squares of an irreducible character's values, over all elements of the group, add up to the order of the group.
internal static class CharacterExercise
{
    private const string Irreducible = "irreducible";
    private const string Order = "g";
    private const string Squares = "s";
    private const string Asked = "24.12.3a";
    private const char Plus = '+';

    internal static CorpusExercise SumOfSquares()
    {
        var asked = InvariantCatalog.GroupCharacters.Records.Single(record => record.Label == Asked);

        return new(
            "squares-of-a-character",
            "Find the sum of the squared sizes of this character's values over all elements of the group, not only over its classes.",
            $"a character of the group {asked.Group}, the permutations of four things, with the values {string.Join(", ", asked.Values.Select(value => value.Sum(term => term.Coefficient)))} on its classes, the first being the identity",
            [(Order, "the order of the group"), (Squares, "the sum of the squared sizes over all elements")],
            Squares,
            [(Irreducible, "the character belongs to a representation without a smaller one inside")],
            "a sum of characters of one group, by their labels in the corpus: `3.1.1a + 3.1.1b1`",
            Asked,
            [.. InvariantCatalog.GroupCharacters.Records.Select(record => Of(record.Label, [record]))],
            StatedLaw.Parse("s = g"),
            Read);
    }

    private static Specimen Read(string text)
    {
        var parts = text.Split(Plus).Select(label => label.Trim())
            .Select(label => InvariantCatalog.GroupCharacters.Records.FirstOrDefault(record => record.Label == label)
                ?? throw new FormatException($"'{label}' is no character of the corpus."))
            .ToArray();

        return parts.Select(part => part.Group).Distinct(StringComparer.Ordinal).Count() == 1
            ? Of(text, parts)
            : throw new FormatException($"'{text}' adds characters of different groups.");
    }

    // The corpus holds all irreducible characters of each group, so a class has the size that the squares in
    // its column give: the order of the group over their sum.
    private static Specimen Of(string name, GroupCharacter[] parts)
    {
        var order = parts[0].GroupOrder;
        var table = InvariantCatalog.GroupCharacters.Records.Where(record => record.Group == parts[0].Group).ToArray();
        var squares = Enumerable.Range(0, parts[0].Values.Count).Sum(column =>
            order / table.Sum(row => Square(ValueOf(row, column)))
            * Square(parts.Aggregate(Complex.Zero, (sum, part) => sum + ValueOf(part, column))));

        return new(
            name,
            new Dictionary<string, long>(StringComparer.Ordinal) { [Order] = order, [Squares] = (long)Math.Round(squares) },
            parts.Length == 1 ? new HashSet<string>(StringComparer.Ordinal) { Irreducible } : new HashSet<string>(StringComparer.Ordinal));
    }

    private static double Square(Complex value) => (value.Real * value.Real) + (value.Imaginary * value.Imaginary);

    private static Complex ValueOf(GroupCharacter character, int column) => character.Values[column].Aggregate(
        Complex.Zero,
        (sum, term) => sum + (term.Coefficient * Complex.FromPolarCoordinates(1, 2 * Math.PI * term.Power / character.RootOrder)));
}
