using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Bounded;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Bounded;

// A binary arity has two child positions.
public sealed partial class BinaryArityTests
{
    [Fact]
    public void Degree_IsTwo() => Assert.Equal(2, BinaryArity.Degree);
}
