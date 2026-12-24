using DSAExperimentation.Domain.Computing.Hashing;

namespace DSAExperimentation.Tests.Domain.Computing.Hashing;

public sealed partial class ProcessIndependentPairComparerTests
{
    // Computed by Microsoft's System.IO.Hashing 10.0.0, XxHash32.HashToUInt32 with its default seed of
    // zero, over the two numbers written little-endian. The platform's own pair hash is seeded per
    // process and cannot reproduce them, which is the property the type exists for.
    public static TheoryData<int, int, int> PinnedHashes =>
        new()
        {
            { 0, 0, -558656237 },
            { 1, 2, 1762362331 },
            { 2, 1, 779240499 },
            { -1, 5_000, -1265472869 },
            { int.MinValue, int.MaxValue, 1669717700 },
        };

    [Theory]
    [MemberData(nameof(PinnedHashes))]
    public void GetHashCode_IsThePinnedValue_SoThePlatformHashCannotSatisfyIt(int first, int second, int expected) =>
        Assert.Equal(expected, ProcessIndependentPairComparer.Instance.GetHashCode((first, second)));

    [Fact]
    public void Instance_IsOneSharedComparer() =>
        Assert.Same(ProcessIndependentPairComparer.Instance, ProcessIndependentPairComparer.Instance);

    [Theory]
    [InlineData(1, 2, true)]
    [InlineData(1, 3, false)]
    [InlineData(3, 2, false)]
    [InlineData(2, 1, false)]
    public void Equals_AgreesWithTheDefaultEquality(int first, int second, bool expected)
    {
        var pair = (First: 1, Second: 2);
        var other = (First: first, Second: second);

        Assert.Equal(expected, ProcessIndependentPairComparer.Instance.Equals(pair, other));
        Assert.Equal(expected, EqualityComparer<(int First, int Second)>.Default.Equals(pair, other));
    }
}
