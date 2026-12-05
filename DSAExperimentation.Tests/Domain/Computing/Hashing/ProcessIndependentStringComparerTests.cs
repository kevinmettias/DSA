using DSAExperimentation.Domain.Computing.Hashing;

namespace DSAExperimentation.Tests.Domain.Computing.Hashing;

public sealed partial class ProcessIndependentStringComparerTests
{
    // Fixed outputs of 32-bit FNV-1a over the UTF-16 code units: the empty string is the offset
    // basis, and each further string folds one more unit in. A comparer that delegated to the
    // platform's string hash cannot reproduce them, which is the property the type exists for.
    public static TheoryData<string, int> PinnedHashes =>
        new()
        {
            { string.Empty, -2128831035 },
            { "a", -468965076 },
            { "abc", 440920331 },
        };

    [Theory]
    [MemberData(nameof(PinnedHashes))]
    public void GetHashCode_IsThePinnedValue_SoThePlatformHashCannotSatisfyIt(string text, int expected) =>
        Assert.Equal(expected, ProcessIndependentStringComparer.Instance.GetHashCode(text));

    [Fact]
    public void Instance_IsOneSharedComparer() =>
        Assert.Same(ProcessIndependentStringComparer.Instance, ProcessIndependentStringComparer.Instance);

    [Fact]
    public void Equals_AgreesWithOrdinalEquality()
    {
        var comparer = ProcessIndependentStringComparer.Instance;

        var sameText = comparer.Equals("abc", "abc");
        var differentText = comparer.Equals("abc", "abd");
        var differentCase = comparer.Equals("abc", "ABC");
        var bothNull = comparer.Equals(null, null);
        var textAndNull = comparer.Equals("abc", null);
        var nullAndText = comparer.Equals(null, "abc");

        Assert.True(sameText);
        Assert.False(differentText);
        Assert.False(differentCase);
        Assert.True(bothNull);
        Assert.False(textAndNull);
        Assert.False(nullAndText);
    }

    // presumption: allow -- null is the case the contract names: StringComparer.Ordinal throws for
    // it, and a non-nullable parameter can only be handed one through the null-forgiving operator.
    // The value is never dereferenced; the test's own contract is the whole invariant.
    [Fact]
    public void GetHashCode_Null_Throws() =>
        Assert.Throws<ArgumentNullException>(() => ProcessIndependentStringComparer.Instance.GetHashCode(null!));
}
