namespace DSAExperimentation.Products.Sequences.Selection;

/// <summary>The value that fills more than half of a sequence, found by letting unequal values cancel in pairs (Boyer and Moore, 1981).</summary>
public static class MajorityVote
{
    /// <summary>Returns the strict majority element, or null when none exists.</summary>
    /// <param name="values">The sequence.</param>
    /// <returns>The majority value, or null.</returns>
    public static int? Majority(IReadOnlyList<int> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        var candidate = 0;
        var balance = 0;

        foreach (var value in values)
        {
            if (balance == 0)
            {
                candidate = value;
                balance = 1;
            }
            else if (value == candidate)
            {
                balance++;
            }
            else
            {
                balance--;
            }
        }

        if (values.Count == 0)
        {
            return null;
        }

        var count = values.Count(value => value == candidate);
        return count * 2 > values.Count ? candidate : null;
    }
}
