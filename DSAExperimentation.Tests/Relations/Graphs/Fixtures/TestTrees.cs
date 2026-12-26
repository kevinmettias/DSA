namespace DSAExperimentation.Tests.Relations.Graphs.Fixtures;

internal static class TestTrees
{
    // A -> [B, C, D], B -> [E, F], D -> [G]
    public static TestNode NArySample()
    {
        var e = new TestNode("E");
        var f = new TestNode("F");
        var g = new TestNode("G");
        var b = new TestNode("B") { Children = { e, f } };
        var c = new TestNode("C");
        var d = new TestNode("D") { Children = { g } };
        var a = new TestNode("A") { Children = { b, c, d } };
        return a;
    }

    public static TestNode SingleNode() => new("A");

    /// <summary>A vertex with its children, for writing a small tree down in one expression.</summary>
    public static TestNode Of(string name, params ReadOnlySpan<TestNode> children)
    {
        var node = new TestNode(name);
        node.Children.AddRange(children);

        return node;
    }

    /// <summary>A line of vertices, each the only child of the one before.</summary>
    public static TestNode Line(int length)
    {
        var top = new TestNode($"{length - 1}");

        for (var place = length - 2; place >= 0; place--)
        {
            top = Of($"{place}", top);
        }

        return top;
    }

    /// <summary>A tree where each vertex goes below one that was made before it, so that every shape from a line to a star can come up.</summary>
    public static TestNode Random(int vertexCount, Random random)
    {
        var made = new List<TestNode> { new("0") };

        while (made.Count < vertexCount)
        {
            var next = new TestNode($"{made.Count}");
            made[random.Next(made.Count)].Children.Add(next);
            made.Add(next);
        }

        return made[0];
    }
}
