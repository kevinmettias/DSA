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
}
