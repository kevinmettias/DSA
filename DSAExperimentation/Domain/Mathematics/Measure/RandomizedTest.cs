using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>A test of one law of the outcomes against another, which may leave some outcomes to chance.</summary>
/// <param name="Rejections">For each outcome, the chance with which the test then rejects the first law.</param>
/// <param name="Size">The chance of rejecting the first law when it holds.</param>
/// <param name="Power">The chance of rejecting the first law when the second one holds.</param>
public sealed record RandomizedTest(IReadOnlyList<Rational> Rejections, Rational Size, Rational Power);
