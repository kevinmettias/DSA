namespace DSAExperimentation.Products.Sequences;

/// <summary>Every choice of items from a short list.</summary>
public static class Subsequences
{
    // The number that chooses the items is at most 2³¹ - 1.
    private const int MostItems = 30;

    /// <summary>Lists every subsequence, that of no items first and the whole list last.</summary>
    /// <typeparam name="Element">The items.</typeparam>
    /// <param name="items">The list; different items make different sets.</param>
    /// <returns>2ⁿ lists of items in their old order, item i chosen where bit i of the list's place is set.</returns>
    /// <exception cref="ArgumentException">There are more than 30 items.</exception>
    public static IReadOnlyList<IReadOnlyList<Element>> Of<Element>(IReadOnlyList<Element> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        return items.Count <= MostItems
            ? [.. Enumerable.Range(0, 1 << items.Count).Select(chosen => (Element[])[.. items.Where((_, index) => (chosen >> index & 1) != 0)])]
            : throw new ArgumentException($"More than {MostItems} items have too many subsequences to list.", nameof(items));
    }
}
