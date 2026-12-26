namespace DSAExperimentation.Transformations.LinearMaps.Elimination;

/// <summary>Moves of whole columns in a matrix that is kept row by row.</summary>
internal static class Columns
{
    /// <summary>Exchanges two columns.</summary>
    /// <typeparam name="Element">The entries.</typeparam>
    /// <param name="rows">The matrix, changed in place.</param>
    /// <param name="one">A column.</param>
    /// <param name="other">Another.</param>
    public static void Exchange<Element>(Element[][] rows, int one, int other)
    {
        foreach (var row in rows)
        {
            (row[one], row[other]) = (row[other], row[one]);
        }
    }
}
