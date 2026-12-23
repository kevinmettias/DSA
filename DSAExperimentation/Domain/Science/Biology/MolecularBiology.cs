namespace DSAExperimentation.Domain.Science.Biology;

/// <summary>The central dogma: DNA complement, transcription and translation by the standard code.</summary>
public static class MolecularBiology
{
    private static readonly IReadOnlyDictionary<string, char> GeneticCode = new Dictionary<string, char>(StringComparer.Ordinal)
    {
        ["UUU"] = 'F', ["UUC"] = 'F', ["UUA"] = 'L', ["UUG"] = 'L', ["CUU"] = 'L', ["CUC"] = 'L', ["CUA"] = 'L', ["CUG"] = 'L',
        ["AUU"] = 'I', ["AUC"] = 'I', ["AUA"] = 'I', ["AUG"] = 'M', ["GUU"] = 'V', ["GUC"] = 'V', ["GUA"] = 'V', ["GUG"] = 'V',
        ["UCU"] = 'S', ["UCC"] = 'S', ["UCA"] = 'S', ["UCG"] = 'S', ["CCU"] = 'P', ["CCC"] = 'P', ["CCA"] = 'P', ["CCG"] = 'P',
        ["ACU"] = 'T', ["ACC"] = 'T', ["ACA"] = 'T', ["ACG"] = 'T', ["GCU"] = 'A', ["GCC"] = 'A', ["GCA"] = 'A', ["GCG"] = 'A',
        ["UAU"] = 'Y', ["UAC"] = 'Y', ["CAU"] = 'H', ["CAC"] = 'H', ["CAA"] = 'Q', ["CAG"] = 'Q', ["AAU"] = 'N', ["AAC"] = 'N',
        ["AAA"] = 'K', ["AAG"] = 'K', ["GAU"] = 'D', ["GAC"] = 'D', ["GAA"] = 'E', ["GAG"] = 'E', ["UGU"] = 'C', ["UGC"] = 'C',
        ["UGG"] = 'W', ["CGU"] = 'R', ["CGC"] = 'R', ["CGA"] = 'R', ["CGG"] = 'R', ["AGU"] = 'S', ["AGC"] = 'S', ["AGA"] = 'R',
        ["AGG"] = 'R', ["GGU"] = 'G', ["GGC"] = 'G', ["GGA"] = 'G', ["GGG"] = 'G',
    };

    /// <summary>The reverse-complement DNA strand.</summary>
    /// <param name="dna">The DNA strand.</param>
    /// <returns>The complementary strand in reverse order.</returns>
    public static string ReverseComplement(string dna)
    {
        ArgumentNullException.ThrowIfNull(dna);
        var complement = new char[dna.Length];
        for (var index = 0; index < dna.Length; index++)
        {
            complement[dna.Length - 1 - index] = dna[index] switch
            {
                'A' => 'T', 'T' => 'A', 'C' => 'G', 'G' => 'C',
                _ => throw new ArgumentException($"Unknown DNA base '{dna[index]}'.", nameof(dna)),
            };
        }

        return new string(complement);
    }

    /// <summary>Transcribes a DNA strand to RNA (T becomes U).</summary>
    /// <param name="dna">The DNA strand.</param>
    /// <returns>The RNA strand.</returns>
    public static string Transcribe(string dna)
    {
        ArgumentNullException.ThrowIfNull(dna);
        if (dna.Any(symbol => symbol is not ('A' or 'C' or 'G' or 'T')))
        {
            throw new ArgumentException("DNA contains only A, C, G and T.", nameof(dna));
        }

        return dna.Replace('T', 'U');
    }

    /// <summary>Translates an RNA codon sequence into amino-acid letters, stopping at a stop codon.</summary>
    /// <param name="rna">The RNA strand.</param>
    /// <returns>The peptide letters.</returns>
    public static string Translate(string rna)
    {
        ArgumentNullException.ThrowIfNull(rna);
        if (rna.Length % 3 != 0)
        {
            throw new ArgumentException("An RNA coding sequence needs complete codons.", nameof(rna));
        }

        var peptide = new System.Text.StringBuilder();
        for (var index = 0; index < rna.Length; index += 3)
        {
            var codon = rna.Substring(index, 3);
            if (codon is "UAA" or "UAG" or "UGA")
            {
                break;
            }

            if (!GeneticCode.TryGetValue(codon, out var aminoAcid))
            {
                throw new ArgumentException($"Unknown codon '{codon}'.", nameof(rna));
            }

            peptide.Append(aminoAcid);
        }

        return peptide.ToString();
    }
}

/// <summary>Hardy-Weinberg genotype frequencies and allele counts.</summary>
public static class PopulationGenetics
{
    /// <summary>The Hardy-Weinberg frequencies (AA, Aa, aa) for allele frequency p.</summary>
    /// <param name="dominantAlleleFrequency">The A allele frequency p in [0, 1].</param>
    /// <returns>The three genotype frequencies.</returns>
    public static (double HomozygousDominant, double Heterozygous, double HomozygousRecessive) HardyWeinberg(double dominantAlleleFrequency)
    {
        if (dominantAlleleFrequency < 0.0 || dominantAlleleFrequency > 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(dominantAlleleFrequency));
        }

        var q = 1.0 - dominantAlleleFrequency;
        return (dominantAlleleFrequency * dominantAlleleFrequency, 2.0 * dominantAlleleFrequency * q, q * q);
    }
}
