using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

// The power set of a three-element universe is closed under Boolean operations and satisfies
// complement/absorption laws; the counting measure is finitely additive on all disjoint subset
// pairs; and finite integration reuses U6's expectation, giving 5/4 for weights [1,1,2] on 0,1,2.
public sealed class FiniteMeasureTests
{
    [Fact]
    public void FieldOfSets_IsClosedUnderBooleanOperations()
    {
        var sets = Enumerable.Range(0, 8).ToArray();

        foreach (var left in sets)
        {
            Assert.InRange(PowerSetBooleanAlgebra3.Complement(left), 0, 7);
            Assert.Equal(PowerSetBooleanAlgebra3.Top, PowerSetBooleanAlgebra3.Join(left, PowerSetBooleanAlgebra3.Complement(left)));
            Assert.Equal(PowerSetBooleanAlgebra3.Bottom, PowerSetBooleanAlgebra3.Meet(left, PowerSetBooleanAlgebra3.Complement(left)));
            Assert.Equal(left, PowerSetBooleanAlgebra3.Meet(left, PowerSetBooleanAlgebra3.Join(left, 0b011)));

            foreach (var right in sets)
            {
                Assert.InRange(PowerSetBooleanAlgebra3.Meet(left, right), 0, 7);
                Assert.InRange(PowerSetBooleanAlgebra3.Join(left, right), 0, 7);
            }
        }
    }

    [Fact]
    public void CountingMeasure_IsFinitelyAdditive_AndBadMeasureIsNot()
    {
        var sets = Enumerable.Range(0, 8).ToArray();

        Assert.True(FiniteMeasureLaw.IsFinitelyAdditive<PowerSetBooleanAlgebra3, int>(
            new CountingMeasure3(),
            sets));
        Assert.False(FiniteMeasureLaw.IsFinitelyAdditive<PowerSetBooleanAlgebra3, int>(
            new BadMeasure(),
            sets));
    }

    [Fact]
    public void FiniteIntegral_ReusesDistributionExpectation()
    {
        var distribution = new WeightedDistribution<int>([0, 1, 2], [1, 1, 2]);
        Assert.Equal(1.25, FiniteMeasureIntegral.Expectation(distribution, value => value), 12);
    }

    private readonly struct BadMeasure : IFiniteMeasure<int>
    {
        public double Measure(int set) => set == 1 ? 2.0 : 1.0;
    }

    [Fact]
    public void FiniteAdditivity_RefusesWhatIsNotANumberAndKeepsToTheScaleOfTheMeasure()
    {
        var sets = Enumerable.Range(0, 8).ToArray();

        Assert.False(FiniteMeasureLaw.IsFinitelyAdditive<PowerSetBooleanAlgebra3, int>(new Scaled(double.NaN), sets));
        Assert.True(FiniteMeasureLaw.IsFinitelyAdditive<PowerSetBooleanAlgebra3, int>(new Scaled(0.1e15), sets));
        Assert.False(FiniteMeasureLaw.IsFinitelyAdditive<PowerSetBooleanAlgebra3, int>(new Squared(1e-12), sets));
    }

    private readonly struct Scaled(double unit) : IFiniteMeasure<int>
    {
        public double Measure(int set) =>
            (0.7 * unit * (set & 1)) + (1.7 * unit * (set >> 1 & 1)) + (2.7 * unit * (set >> 2 & 1));
    }

    private readonly struct Squared(double unit) : IFiniteMeasure<int>
    {
        public double Measure(int set) => unit * Math.Pow(System.Numerics.BitOperations.PopCount((uint)set), 2);
    }
}
