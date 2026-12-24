namespace DSAExperimentation.Domain.Science.Biochemistry;

/// <summary>An amino acid by its three names: the word, and the short ones sequences are written in.</summary>
/// <param name="Name">The name, such as "tryptophan".</param>
/// <param name="Abbreviation">The three-letter code, such as "Trp".</param>
/// <param name="Letter">The one-letter code, such as 'W'.</param>
public readonly record struct AminoAcid(string Name, string Abbreviation, char Letter);
