namespace DSAExperimentation.Domain.Language.English.Inflection;

/// <summary>A verb's principal parts, from which its other forms follow: "go", "went", "gone".</summary>
/// <param name="Plain">The plain form, by which a dictionary lists it.</param>
/// <param name="Past">The past.</param>
/// <param name="PastParticiple">The past participle.</param>
public readonly record struct VerbParts(string Plain, string Past, string PastParticiple);
