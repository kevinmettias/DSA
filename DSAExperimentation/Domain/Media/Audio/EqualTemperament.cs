namespace DSAExperimentation.Domain.Media.Audio;

// The equal-tempered scale: each semitone multiplies frequency by 2^(1/12), anchored at A4 = 440 Hz,
// so twelve semitones double the frequency and n semitones give 440 * 2^(n/12).
/// <summary>The equal-tempered scale anchored at A4 = 440 Hz.</summary>
public static class EqualTemperament
{
    /// <summary>The reference frequency of A4 in hertz.</summary>
    public const double ReferenceFrequency = 440.0;

    /// <summary>The number of equal semitones in an octave.</summary>
    public static int SemitonesPerOctave => 12;

    /// <summary>The frequency of a pitch a number of semitones from A4.</summary>
    /// <param name="semitonesFromReference">Semitones offset from A4, positive upward.</param>
    /// <returns>The frequency in hertz.</returns>
    public static double Frequency(int semitonesFromReference) =>
        ReferenceFrequency * Math.Pow(2.0, semitonesFromReference / (double)SemitonesPerOctave);

    /// <summary>The semitone offset from A4 nearest a frequency.</summary>
    /// <param name="frequency">A positive frequency in hertz.</param>
    /// <returns>The continuous semitone offset.</returns>
    public static double SemitonesFromReference(double frequency) =>
        SemitonesPerOctave * Math.Log2(frequency / ReferenceFrequency);
}
