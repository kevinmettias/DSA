namespace DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

internal sealed class TestNode(string name)
{
    public string Name { get; } = name;

    public List<TestNode> Children { get; } = [];

    public override string ToString() => Name;
}
