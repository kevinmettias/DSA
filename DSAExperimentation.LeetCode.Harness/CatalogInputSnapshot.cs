namespace DSAExperimentation.LeetCode.Harness;

// What one input looked like when a strategy was handed it, so a later reading can be compared with it
// (ARCHITECTURE 17.13): the text CatalogInputText writes, and the nodes a node-shaped input reaches, in
// the order a walk first meets them. The text catches a changed value or a changed link; the nodes catch
// a link replaced by a different node that holds the same value and shape, which the text renders alike.
internal sealed record CatalogInputSnapshot(string Text, IReadOnlyList<object> Nodes)
{
    public static CatalogInputSnapshot Of(object? input) => new(CatalogInputText.Of(input), CatalogInputNodes.Of(input));

    // Whether the input, read again now, differs from the snapshot.
    public static bool IsDifferentFrom(CatalogInputSnapshot before, object? input) =>
        CatalogInputText.Of(input) != before.Text || HasNodesDifferingFrom(before.Nodes, input);

    private static bool HasNodesDifferingFrom(IReadOnlyList<object> nodes, object? input)
    {
        var now = CatalogInputNodes.Of(input);

        return now.Count != nodes.Count || now.Where((node, index) => !ReferenceEquals(node, nodes[index])).Any();
    }
}
