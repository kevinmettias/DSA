using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

// The pumping property and formal-language decidability facts.
public sealed class FormalLanguageFactsTests
{
    [Fact]
    public void PumpingLemma_HoldsForRegularAndFailsForBalancedPowerLanguage()
    {
        static bool ContainsA(string input) => input.Contains('a');

        static bool EqualAsAndBs(string input)
        {
            if (input.Length % 2 != 0)
            {
                return false;
            }

            var half = input.Length / 2;
            return input[..half].All(symbol => symbol == 'a')
                && input[half..].All(symbol => symbol == 'b');
        }

        Assert.True(FormalLanguageFacts.IsPumpable(ContainsA, "aa", 2));
        Assert.False(FormalLanguageFacts.IsPumpable(EqualAsAndBs, "aabb", 2));
        Assert.NotEmpty(FormalLanguageFacts.Decidability.RegularEquivalence);
        Assert.NotEmpty(FormalLanguageFacts.Decidability.ContextFreeEquivalence);
    }
}
