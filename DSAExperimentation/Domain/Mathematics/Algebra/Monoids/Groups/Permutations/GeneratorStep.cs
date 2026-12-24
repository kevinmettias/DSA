namespace DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

/// <summary>One letter of a word in a group's generators: a generator or its inverse.</summary>
/// <param name="Generator">The generator's place in the list the group was given by.</param>
/// <param name="IsInverse">Whether the letter is the generator's inverse.</param>
public readonly record struct GeneratorStep(int Generator, bool IsInverse);
