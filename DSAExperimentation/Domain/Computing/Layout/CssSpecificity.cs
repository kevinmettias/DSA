using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Domain.Computing.Layout;

// CSS specificity as a lexicographic tuple: inline styles, then id selectors, then class/attribute/
// pseudo-class selectors, then type/pseudo-element selectors. It is a witness of the total order
// contract (U8), where the comparison is the lexicographic order of the four counts.
/// <summary>A CSS selector's specificity tuple, ordered lexicographically.</summary>
/// <param name="Inline">Inline-style declarations.</param>
/// <param name="Ids">ID selectors.</param>
/// <param name="Classes">Class, attribute and pseudo-class selectors.</param>
/// <param name="Types">Type and pseudo-element selectors.</param>
public readonly record struct CssSpecificity(int Inline, int Ids, int Classes, int Types)
    : ITotalOrder<CssSpecificity>
{
    /// <summary>Says whether one specificity is below or equal to another lexicographically.</summary>
    /// <param name="left">The first specificity.</param>
    /// <param name="right">The second specificity.</param>
    /// <returns>True when left ≤ right.</returns>
    public static bool LessThanOrEqual(CssSpecificity left, CssSpecificity right) =>
        left.Inline != right.Inline ? left.Inline < right.Inline
        : left.Ids != right.Ids ? left.Ids < right.Ids
        : left.Classes != right.Classes ? left.Classes < right.Classes
        : left.Types <= right.Types;

    /// <summary>The selector specificity for one id, no classes and no types.</summary>
    public static CssSpecificity Id => new(0, 1, 0, 0);

    /// <summary>The selector specificity for one class selector.</summary>
    public static CssSpecificity Class => new(0, 0, 1, 0);

    /// <summary>The selector specificity for one type selector.</summary>
    public static CssSpecificity Type => new(0, 0, 0, 1);

    /// <summary>The specificity of an inline style.</summary>
    public static CssSpecificity InlineStyle => new(1, 0, 0, 0);
}
