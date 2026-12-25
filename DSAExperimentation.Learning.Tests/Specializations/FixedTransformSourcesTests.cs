using DSAExperimentation.Learning.Specializations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

namespace DSAExperimentation.Learning.Tests.Specializations;

public sealed class FixedTransformSourcesTests
{
    [Fact]
    public void WrittenTransforms_AreWhatTheGeneralOneDoes()
    {
        var stale = FixedTransformSources.Render()
            .Where(source => File.ReadAllText(Path.Combine(TestRepository.Root(), source.RelativePath)).ReplaceLineEndings("\n") != source.Content.ReplaceLineEndings("\n"))
            .Select(source => source.RelativePath);

        Assert.True(!stale.Any(), $"Stale: {string.Join(", ", stale)}. Refresh them with `{FixedTransformSources.RefreshCommand}`.");
    }

    // n · log n sums and differences. Of the n/2 · log n products, those by 1 are gone: one for each line that is joined.
    [Theory]
    [InlineData(2, 2, 0)]
    [InlineData(4, 8, 1)]
    [InlineData(8, 24, 5)]
    [InlineData(16, 64, 17)]
    public void ProgramOf_ALength_TakesNoProductByOne(int length, int sums, int products)
    {
        var steps = FixedTransformSources.ProgramOf(length).Steps;

        Assert.Equal(sums, steps.Count(step => step.Operation is ArithmeticOperation.Add or ArithmeticOperation.Subtract));
        Assert.Equal(products, steps.Count(step => step.Operation == ArithmeticOperation.Multiply));
        Assert.DoesNotContain(steps, step => step.Operation is ArithmeticOperation.Constant or ArithmeticOperation.Divide);
    }
}
