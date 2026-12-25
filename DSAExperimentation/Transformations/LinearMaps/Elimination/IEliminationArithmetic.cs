namespace DSAExperimentation.Transformations.LinearMaps.Elimination;

// What clearing a column asks of the numbers in it. Dividing takes two steps: where numbers are exact, the pivot's inverse
// is found once and every entry multiplied by it, and where they round, that would round twice, so each entry is divided
// by the pivot itself. Taking away a multiple is one step, because residues then need to be reduced only once.
/// <summary>The arithmetic that clears a column of a matrix.</summary>
/// <typeparam name="Element">The numbers.</typeparam>
public interface IEliminationArithmetic<Element>
{
    /// <summary>The number 0.</summary>
    static abstract Element Zero { get; }

    /// <summary>The number 1.</summary>
    static abstract Element One { get; }

    /// <summary>Says whether a number is 0.</summary>
    /// <param name="value">The number.</param>
    /// <returns>Whether it is 0.</returns>
    static abstract bool IsZero(Element value);

    /// <summary>Prepares for dividing by a pivot many times.</summary>
    /// <param name="pivot">The pivot, which is not 0.</param>
    /// <returns>What Divide takes for it.</returns>
    static abstract Element DivisorFrom(Element pivot);

    /// <summary>Divides by a pivot.</summary>
    /// <param name="value">The number divided.</param>
    /// <param name="divisor">What DivisorFrom made of the pivot.</param>
    /// <returns>The quotient.</returns>
    static abstract Element Divide(Element value, Element divisor);

    /// <summary>Takes a multiple of one number away from another.</summary>
    /// <param name="value">The number that is made smaller.</param>
    /// <param name="times">How many times the other number is taken away.</param>
    /// <param name="other">The other number.</param>
    /// <returns>value - times · other.</returns>
    static abstract Element TakeAway(Element value, Element times, Element other);
}
