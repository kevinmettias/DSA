namespace DSAExperimentation.Domain.Games.CodeBreaking;

// Reading and listing a code space's codes, numbered as ICodeSpace says: the symbols are the digits of
// the code's number in base Symbols, the first position the most significant.
/// <summary>A code space's codes: their symbols, whether a number is a code, and every code in order.</summary>
/// <typeparam name="TSpace">The code space, such as <see cref="ClassicMastermind"/>.</typeparam>
public static class CodeSpace<TSpace>
    where TSpace : struct, ICodeSpace
{
    /// <summary>Symbols^Positions: how many numbers spell a code, repeats or not.</summary>
    public static int Spellings
    {
        get
        {
            var count = 1;

            for (var position = 0; position < TSpace.Positions; position++)
            {
                count = checked(count * TSpace.Symbols);
            }

            return count;
        }
    }

    /// <summary>Finds the symbol a code holds at a position.</summary>
    /// <param name="code">The code's number.</param>
    /// <param name="position">The position, from 0 for the first.</param>
    /// <returns>The symbol, from 0 below <see cref="ICodeSpace.Symbols"/>.</returns>
    public static int SymbolAt(int code, int position)
    {
        for (var later = position + 1; later < TSpace.Positions; later++)
        {
            code /= TSpace.Symbols;
        }

        return code % TSpace.Symbols;
    }

    /// <summary>Finds whether a number is one of the space's codes.</summary>
    /// <param name="code">The number.</param>
    /// <returns>Whether it is below <see cref="Spellings"/> and, when repeats are not allowed, holds no symbol twice.</returns>
    public static bool IsCode(int code)
    {
        if ((uint)code >= (uint)Spellings)
        {
            return false;
        }

        if (TSpace.RepeatsAllowed)
        {
            return true;
        }

        var seen = 0L;

        for (var position = 0; position < TSpace.Positions; position++)
        {
            var bit = 1L << SymbolAt(code, position);

            if ((seen & bit) != 0)
            {
                return false;
            }

            seen |= bit;
        }

        return true;
    }

    /// <summary>Lists every code, smallest number first.</summary>
    /// <returns>A new list of the codes, which the caller owns.</returns>
    public static List<int> All()
    {
        var codes = new List<int>();

        for (var code = 0; code < Spellings; code++)
        {
            if (IsCode(code))
            {
                codes.Add(code);
            }
        }

        return codes;
    }
}
