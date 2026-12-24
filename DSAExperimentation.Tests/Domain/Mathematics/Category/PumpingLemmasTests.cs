using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class PumpingLemmasTests
{
    [Fact]
    public void ContextFreePumpingLemma_AcceptsBalancedPowerAndRejectsSingleton()
    {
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

        Assert.True(ContextFreePumpingLemma.IsPumpable(EqualAsAndBs, "aabb", 2));
        Assert.False(ContextFreePumpingLemma.IsPumpable(input => input == "aabb", "aabb", 2));
    }

    // Pumping a word of 11 letters by t letters gives length 11(1 + t) at the twelfth repetition, which is never
    // prime; a finite language has no longer word to pump to. Both survive the first few repetitions. One letter
    // of four pumped five times gives eight letters, so refuting a language of up to eight takes a sixth.
    [Fact]
    public void IsPumpable_ALanguageThatFailsOnlyAtALaterRepetition_IsNotPumpable()
    {
        static bool HasPrimeLength(string word) =>
            word.Length > 1 && Enumerable.Range(2, word.Length - 2).All(divisor => word.Length % divisor != 0);

        Assert.False(ContextFreePumpingLemma.IsPumpable(HasPrimeLength, new string('a', 11), 6));
        Assert.False(FormalLanguageFacts.IsPumpable(HasPrimeLength, new string('a', 11), 6));
        Assert.False(ContextFreePumpingLemma.IsPumpable(word => word.Length <= 6, "aaaa", 4));
        Assert.False(FormalLanguageFacts.IsPumpable(word => word.Length <= 7, "aaaa", 4));
        Assert.True(FormalLanguageFacts.IsPumpable(word => word.Length <= 8, "aaaa", 4));
        Assert.False(FormalLanguageFacts.IsPumpable(word => word.Length <= 8, "aaaa", 4, 6));
    }
}
