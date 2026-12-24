using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>The concrete Boolean algebra of subsets of a three-element universe, as masks 0..7.</summary>
public readonly struct PowerSetBooleanAlgebra3 : IBooleanAlgebra<int>
{
    /// <inheritdoc/>
    public static int Top => 0b111;

    /// <inheritdoc/>
    public static int Bottom => 0;

    /// <inheritdoc/>
    public static int Meet(int left, int right) => left & right;

    /// <inheritdoc/>
    public static int Join(int left, int right) => left | right;

    /// <inheritdoc/>
    public static int Complement(int value) => (~value) & Top;
}

/// <summary>A finitely-additive finite measure on a field of sets.</summary>
/// <typeparam name="TElement">The measurable-set element type.</typeparam>
public interface IFiniteMeasure<in TElement>
{
    /// <summary>The measure of a measurable set.</summary>
    /// <param name="set">The measurable set.</param>
    /// <returns>The nonnegative finite measure.</returns>
    double Measure(TElement set);
}

/// <summary>The counting measure on subsets of a three-element universe.</summary>
public readonly struct CountingMeasure3 : IFiniteMeasure<int>
{
    /// <inheritdoc/>
    public double Measure(int set) => System.Numerics.BitOperations.PopCount((uint)set);
}

/// <summary>Checkable finite-additivity law for measures over U2 Boolean algebras.</summary>
public static class FiniteMeasureLaw
{
    private const double Tolerance = 1e-9;

    /// <summary>
    /// Checks normalization, nonnegativity and additivity over disjoint pairs, up to a billionth of the largest measure.
    /// </summary>
    /// <typeparam name="TAlgebra">The Boolean algebra witness.</typeparam>
    /// <typeparam name="TElement">The measurable element type.</typeparam>
    /// <param name="measure">The candidate measure.</param>
    /// <param name="sets">The finite field elements.</param>
    /// <returns>True when the finite-additivity laws hold on all supplied sets.</returns>
    public static bool IsFinitelyAdditive<TAlgebra, TElement>(
        IFiniteMeasure<TElement> measure,
        IReadOnlyList<TElement> sets)
        where TAlgebra : IBooleanAlgebra<TElement>
    {
        ArgumentNullException.ThrowIfNull(measure);
        ArgumentNullException.ThrowIfNull(sets);

        var tolerance = Tolerance * sets.Select(measure.Measure).Append(0.0).Max(Math.Abs);

        // Written so that a measure that is not a number fails.
        if (!(Math.Abs(measure.Measure(TAlgebra.Bottom)) <= tolerance))
        {
            return false;
        }

        foreach (var set in sets)
        {
            if (!(measure.Measure(set) >= -tolerance))
            {
                return false;
            }

            foreach (var other in sets)
            {
                var intersection = TAlgebra.Meet(set, other);
                if (EqualityComparer<TElement>.Default.Equals(intersection, TAlgebra.Bottom))
                {
                    var unionMeasure = measure.Measure(TAlgebra.Join(set, other));
                    var sum = measure.Measure(set) + measure.Measure(other);

                    if (!(Math.Abs(unionMeasure - sum) <= tolerance))
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }
}

/// <summary>Finite integration by expectation, reusing U6's IDistribution expectation.</summary>
public static class FiniteMeasureIntegral
{
    /// <summary>The integral of a function against a finite distribution.</summary>
    /// <typeparam name="TOutcome">The outcome type.</typeparam>
    /// <param name="distribution">The probability distribution / normalized finite measure.</param>
    /// <param name="integrand">The real-valued integrand.</param>
    /// <returns>The expectation of the integrand.</returns>
    public static double Expectation<TOutcome>(IDistribution<TOutcome> distribution, Func<TOutcome, double> integrand)
    {
        ArgumentNullException.ThrowIfNull(distribution);
        ArgumentNullException.ThrowIfNull(integrand);
        return distribution.Expectation(integrand);
    }
}
