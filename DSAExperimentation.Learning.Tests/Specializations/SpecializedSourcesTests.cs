using DSAExperimentation.Learning.Specializations;

namespace DSAExperimentation.Learning.Tests.Specializations;

public sealed class SpecializedSourcesTests
{
    [Fact]
    public void WrittenFiles_AreWhatTheGeneralAlgorithmsDo()
    {
        var stale = SpecializedSources.Render()
            .Where(source => File.ReadAllText(Path.Combine(TestRepository.Root(), source.RelativePath)).ReplaceLineEndings("\n") != source.Content.ReplaceLineEndings("\n"))
            .Select(source => source.RelativePath);

        Assert.True(!stale.Any(), $"Stale: {string.Join(", ", stale)}. Refresh them with `{SpecializedSources.RefreshCommand}`.");
    }
}
