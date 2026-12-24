using System.Collections.Immutable;
using DSAExperimentation.DataStructures.Associative.Alphabets;

namespace DSAExperimentation.Domain.Science.Biochemistry;

// The twenty amino acids the standard genetic code spells proteins with, by the names and codes of the
// IUPAC-IUB nomenclature (1983). The letters are the initials where they could be, so they have gaps, B,
// J, O, U, X and Z, and take their slots from a LetterTable as DNA's bases do. How an amino acid behaves,
// its charge or its weight, is chemistry and not its name, so it is not here.
/// <summary>The twenty amino acids of the genetic code, as named values and as the alphabet of proteins.</summary>
public readonly struct AminoAcids : IAlphabet
{
    /// <summary>The twenty, in alphabetical order of their letters.</summary>
    public static ImmutableArray<AminoAcid> All { get; } =
    [
        new("alanine", "Ala", 'A'),
        new("cysteine", "Cys", 'C'),
        new("aspartic acid", "Asp", 'D'),
        new("glutamic acid", "Glu", 'E'),
        new("phenylalanine", "Phe", 'F'),
        new("glycine", "Gly", 'G'),
        new("histidine", "His", 'H'),
        new("isoleucine", "Ile", 'I'),
        new("lysine", "Lys", 'K'),
        new("leucine", "Leu", 'L'),
        new("methionine", "Met", 'M'),
        new("asparagine", "Asn", 'N'),
        new("proline", "Pro", 'P'),
        new("glutamine", "Gln", 'Q'),
        new("arginine", "Arg", 'R'),
        new("serine", "Ser", 'S'),
        new("threonine", "Thr", 'T'),
        new("valine", "Val", 'V'),
        new("tryptophan", "Trp", 'W'),
        new("tyrosine", "Tyr", 'Y'),
    ];

    // Static initializers run in the order they are written, so the table comes after the list it reads.
    private static readonly LetterTable Table = new([.. All.Select(acid => acid.Letter)]);

    /// <summary>The number of amino acids, twenty.</summary>
    public static int Size => Table.Size;

    /// <summary>Finds the slot an amino acid's letter takes.</summary>
    /// <param name="letter">Its one-letter code, a capital.</param>
    /// <returns>Its place in <see cref="All"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="letter"/> is no amino acid's.</exception>
    public static int IndexOf(char letter) => Table.IndexOf(letter);

    /// <summary>Finds the slot a character takes, if it is an amino acid's letter.</summary>
    /// <param name="letter">The character to look up.</param>
    /// <param name="index">The slot; meaningful only when this returns true.</param>
    /// <returns>Whether it is one.</returns>
    public static bool TryIndexOf(char letter, out int index) => Table.TryIndexOf(letter, out index);

    /// <summary>Finds the letter a slot holds.</summary>
    /// <param name="index">A slot, 0 through 19.</param>
    /// <returns>The amino acid's letter.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is outside [0, 20).</exception>
    public static char LetterAt(int index) => Table.LetterAt(index);

    /// <summary>Finds an amino acid by its three-letter code, in any case.</summary>
    /// <param name="abbreviation">The code, such as "Trp".</param>
    /// <param name="acid">The amino acid; meaningful only when this returns true.</param>
    /// <returns>Whether one has that code.</returns>
    public static bool TryFind(string abbreviation, out AminoAcid acid)
    {
        acid = All.FirstOrDefault(candidate => candidate.Abbreviation.Equals(abbreviation, StringComparison.OrdinalIgnoreCase));

        return acid.Name is not null;
    }
}
