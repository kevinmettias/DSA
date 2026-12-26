using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Tests.Operations.Semirings;

// The rule against the sum it stands for, with every power written out, in two algebras: whole numbers, where the order of
// the coefficients shows, and the tropical numbers, where Add chooses and Multiply adds.
public sealed class HornerRuleTests
{
    private const int MostCoefficients = 4;

    private static readonly int[] Numbers = [-2, 0, 1, 3];

    [Fact]
    public void Evaluate_WithoutCoefficients_IsZero() =>
        Assert.Equal(MinPlus<int>.Zero, HornerRule.Evaluate<MinPlus<int>, int>([], point: 3));

    [Fact]
    public void Evaluate_OverWholeNumbers_IsTheSumOfTheTerms() => AssertIsTheSumOfTheTerms<PlusTimes<int>>(Numbers);

    [Fact]
    public void Evaluate_OverTropicalNumbers_IsTheLeastTerm() =>
        AssertIsTheSumOfTheTerms<MinPlus<int>>([.. Numbers, MinPlus<int>.Zero]);

    private static void AssertIsTheSumOfTheTerms<TSemiring>(int[] values)
        where TSemiring : struct, ISemiringOperations<int>
    {
        foreach (var coefficients in ListsOf(values))
        {
            foreach (var point in Numbers)
            {
                var sum = TSemiring.Zero;
                var power = TSemiring.One;

                foreach (var coefficient in coefficients)
                {
                    sum = TSemiring.Add(sum, TSemiring.Multiply(coefficient, power));
                    power = TSemiring.Multiply(power, point);
                }

                Assert.Equal(sum, HornerRule.Evaluate<TSemiring, int>(coefficients, point));
            }
        }
    }

    // Every list of the values that is not empty and not too long.
    private static IEnumerable<int[]> ListsOf(int[] values)
    {
        List<int[]> longest = [[]];

        for (var length = 1; length <= MostCoefficients; length++)
        {
            longest = [.. longest.SelectMany(list => values.Select(value => (int[])[.. list, value]))];

            foreach (var list in longest)
            {
                yield return list;
            }
        }
    }
}
