using DSAExperimentation.Domain.Games.TakeAndBreak;

namespace DSAExperimentation.Tests.Domain.Games.TakeAndBreak;

// Grundy's game allows only taking nothing to leave two heaps; a heap of 7 splits as 1 and 6, 2 and 5,
// or 3 and 4, and one of 6 as 1 and 5 or 2 and 4 but not 3 and 3. Under 0.8, taking one counter to
// leave exactly three heaps, a heap of 7 leaves 1, 1, 4 or 1, 2, 3 or 2, 2, 2. A code that is not a
// hexadecimal digit, one point and hexadecimal digits, or that lets a take of nothing leave no heap or
// one, is refused.
public sealed partial class TakeAndBreakTests
{
    [Theory]
    [InlineData(0, 2, true)]
    [InlineData(0, 1, false)]
    [InlineData(1, 2, false)]
    [InlineData(0, 3, false)]
    public void Allows_GrundysGame_OnlyTakingNothingToLeaveTwoHeaps(int take, int heapsLeft, bool allowed) =>
        Assert.Equal(allowed, TakeAndBreak<GrundysGame>.Allows(take, heapsLeft));

    [Theory]
    [InlineData(7, new[] { "0:1,6", "0:2,5", "0:3,4" })]
    [InlineData(6, new[] { "0:1,5", "0:2,4" })]
    [InlineData(2, new string[0])]
    public void Options_GrundysGame_SplitIntoUnequalHeaps(int heap, string[] options) =>
        Assert.Equal(options, Written(TakeAndBreak<GrundysGame>.Options(heap)));

    [Fact]
    public void Options_ThreeHeapsLeft_AreEverySplitIntoThree() =>
        Assert.Equal(["1:1,1,4", "1:1,2,3", "1:2,2,2"], Written(TakeAndBreak<TakeOneLeaveThree>.Options(7)));

    [Fact]
    public void Options_AMalformedCode_AreRefused()
    {
        AssertRefused<TakingNothingLeavesNothing>();
        AssertRefused<TakingNothingLeavesOne>();
        AssertRefused<NoPoint>();
        AssertRefused<TwoPoints>();
        AssertRefused<NotHexadecimal>();
    }

    private static void AssertRefused<TRule>()
        where TRule : struct, ITakeAndBreakRule
    {
        var refusal = Assert.Throws<TypeInitializationException>(() => TakeAndBreak<TRule>.Options(3));

        Assert.IsType<InvalidOperationException>(refusal.InnerException);
    }

    // Each option as "take:heaps", the heaps comma separated.
    private static string[] Written(List<TakeAndBreakOption> options) =>
        [.. options.Select(option => $"{option.Take}:{string.Join(',', option.HeapsLeft)}")];

    private readonly struct TakeOneLeaveThree : ITakeAndBreakRule
    {
        public static string Code => "0.8";

        public static bool HeapsLeftDiffer => false;
    }

    private readonly struct TakingNothingLeavesNothing : ITakeAndBreakRule
    {
        public static string Code => "1.0";

        public static bool HeapsLeftDiffer => false;
    }

    private readonly struct TakingNothingLeavesOne : ITakeAndBreakRule
    {
        public static string Code => "2.3";

        public static bool HeapsLeftDiffer => false;
    }

    private readonly struct NoPoint : ITakeAndBreakRule
    {
        public static string Code => "077";

        public static bool HeapsLeftDiffer => false;
    }

    private readonly struct TwoPoints : ITakeAndBreakRule
    {
        public static string Code => "0.7.7";

        public static bool HeapsLeftDiffer => false;
    }

    private readonly struct NotHexadecimal : ITakeAndBreakRule
    {
        public static string Code => "0.7G";

        public static bool HeapsLeftDiffer => false;
    }
}
