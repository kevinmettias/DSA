using DSAExperimentation.Domain.Computing.Paths;

namespace DSAExperimentation.Tests.Domain.Computing.Paths;

public sealed partial class FolderPathsTests
{
    [Fact]
    public void Separator_IsTheSlash() => Assert.Equal('/', FolderPaths.Separator);

    [Fact]
    public void IsRootFirst_IsTrue() => Assert.True(FolderPaths.IsRootFirst);
}
