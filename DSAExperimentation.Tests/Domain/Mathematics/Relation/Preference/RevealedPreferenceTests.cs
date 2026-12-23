using DSAExperimentation.Domain.Mathematics.Relation.Preference;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Preference;

public sealed class RevealedPreferenceTests
{
    [Fact]
    public void RevealedPreference_SeparatesWarpFromSarp()
    {
        Assert.False(RevealedPreference.SatisfiesWarp(
        [
            new RevealedPreference.Observation(new HashSet<int> { 0, 1 }, 0),
            new RevealedPreference.Observation(new HashSet<int> { 0, 1 }, 1),
        ]));
        Assert.True(RevealedPreference.SatisfiesWarp(
        [
            new RevealedPreference.Observation(new HashSet<int> { 0, 1 }, 0),
            new RevealedPreference.Observation(new HashSet<int> { 1, 2 }, 1),
        ]));
        Assert.False(RevealedPreference.SatisfiesSarp(
        [
            new RevealedPreference.Observation(new HashSet<int> { 0, 1 }, 0),
            new RevealedPreference.Observation(new HashSet<int> { 1, 2 }, 1),
            new RevealedPreference.Observation(new HashSet<int> { 0, 2 }, 2),
        ]));
        Assert.True(RevealedPreference.SatisfiesSarp(
        [
            new RevealedPreference.Observation(new HashSet<int> { 0, 1 }, 0),
            new RevealedPreference.Observation(new HashSet<int> { 1, 2 }, 1),
        ]));
    }
}
