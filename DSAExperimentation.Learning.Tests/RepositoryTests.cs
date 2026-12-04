namespace DSAExperimentation.Learning.Tests;

// The learning program's repository root (P1.2): the nearest ancestor of its output folder holding
// ARCHITECTURE.md, which is where the authored Markdown, the baseline table and the generated index
// are read and written.
public sealed partial class RepositoryTests
{
    [Fact]
    public void Root_HoldsTheArchitectureRecord() =>
        Assert.True(File.Exists(Path.Combine(Repository.Root(), "ARCHITECTURE.md")));

    [Fact]
    public void ProjectPath_JoinsTheProjectNameUnderTheRoot() =>
        Assert.Equal(
            Path.Combine(Repository.Root(), "DSAExperimentation.Learning"),
            Repository.ProjectPath("DSAExperimentation.Learning"));
}
