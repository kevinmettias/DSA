namespace DSAExperimentation.Algorithms.Sequences.Text;

/// <summary>The paragraph base direction for bidirectional text.</summary>
public enum BidiBaseDirection
{
    /// <summary>Left-to-right paragraph base.</summary>
    LeftToRight,

    /// <summary>Right-to-left paragraph base.</summary>
    RightToLeft,
}

/// <summary>The directional class of a character for the simplified bidi reordering.</summary>
public enum BidiCharacterClass
{
    /// <summary>A left-to-right letter or other strongly LTR character.</summary>
    LeftToRight,

    /// <summary>A right-to-left letter such as Hebrew.</summary>
    RightToLeft,

    /// <summary>An Arabic letter treated as right-to-left.</summary>
    ArabicLetter,

    /// <summary>A European decimal digit.</summary>
    EuropeanNumber,

    /// <summary>An Arabic-Indic digit.</summary>
    ArabicNumber,

    /// <summary>Whitespace, punctuation or other neutral character.</summary>
    Neutral,
}

// The Unicode bidirectional algorithm's core for plain text: classify strong, number and neutral
// runs, resolve neutrals by their surrounding strong directions (falling back to the paragraph
// direction), assign embedding levels, and apply rule L2's reversal from the highest level down.
/// <summary>Reorders bidirectional text for display in storage order.</summary>
public static class BidirectionalText
{
    private const int MaxLevel = 2;
    private const char HebrewFirst = '\u0590';
    private const char HebrewLast = '\u05FF';
    private const char ArabicFirst = '\u0600';
    private const char ArabicLast = '\u06FF';
    private const char ArabicIndicZero = '\u0660';
    private const char ArabicIndicNine = '\u0669';

    /// <summary>Classifies a character by its bidi role.</summary>
    /// <param name="character">The character.</param>
    /// <returns>Its simplified bidi class.</returns>
    public static BidiCharacterClass Classify(char character)
    {
        if (character is >= HebrewFirst and <= HebrewLast)
        {
            return BidiCharacterClass.RightToLeft;
        }

        if (character is >= ArabicIndicZero and <= ArabicIndicNine)
        {
            return BidiCharacterClass.ArabicNumber;
        }

        if (character is >= ArabicFirst and <= ArabicLast)
        {
            return BidiCharacterClass.ArabicLetter;
        }

        if (character is >= '0' and <= '9')
        {
            return BidiCharacterClass.EuropeanNumber;
        }

        return char.IsLetterOrDigit(character) ? BidiCharacterClass.LeftToRight : BidiCharacterClass.Neutral;
    }

    /// <summary>Reorders a single paragraph for display, returning the visual-order characters.</summary>
    /// <param name="text">The logical-order paragraph.</param>
    /// <param name="baseDirection">The paragraph base direction.</param>
    /// <returns>The visual-order text as a string.</returns>
    public static string Reorder(string text, BidiBaseDirection baseDirection = BidiBaseDirection.LeftToRight)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (text.Length == 0)
        {
            return text;
        }

        var classes = new BidiCharacterClass[text.Length];
        for (var index = 0; index < text.Length; index++)
        {
            classes[index] = Classify(text[index]);
        }

        ResolveNeutrals(classes, baseDirection);
        var levels = AssignLevels(classes, baseDirection);
        var characters = text.ToCharArray();
        var highest = baseDirection == BidiBaseDirection.LeftToRight ? 1 : MaxLevel;

        for (var level = highest; level >= 1; level--)
        {
            ReverseRunsAtLeast(characters, levels, level);
        }

        return new string(characters);
    }

    private static void ResolveNeutrals(BidiCharacterClass[] classes, BidiBaseDirection baseDirection)
    {
        var fallback = baseDirection == BidiBaseDirection.RightToLeft
            ? BidiCharacterClass.RightToLeft
            : BidiCharacterClass.LeftToRight;

        for (var index = 0; index < classes.Length; index++)
        {
            if (classes[index] != BidiCharacterClass.Neutral)
            {
                continue;
            }

            var left = NearestStrong(classes, index, -1, fallback);
            var right = NearestStrong(classes, index, 1, fallback);
            classes[index] = Direction(left) == Direction(right) ? left : fallback;
        }
    }

    private static BidiCharacterClass NearestStrong(
        BidiCharacterClass[] classes, int index, int step, BidiCharacterClass fallback)
    {
        for (var cursor = index + step; cursor >= 0 && cursor < classes.Length; cursor += step)
        {
            if (classes[cursor] is not BidiCharacterClass.Neutral
                && classes[cursor] is not BidiCharacterClass.EuropeanNumber
                && classes[cursor] is not BidiCharacterClass.ArabicNumber)
            {
                return classes[cursor];
            }
        }

        return fallback;
    }

    private static BidiCharacterClass Direction(BidiCharacterClass value) =>
        value is BidiCharacterClass.RightToLeft or BidiCharacterClass.ArabicLetter
            ? BidiCharacterClass.RightToLeft
            : BidiCharacterClass.LeftToRight;

    private static int[] AssignLevels(BidiCharacterClass[] classes, BidiBaseDirection baseDirection)
    {
        var levels = new int[classes.Length];

        for (var index = 0; index < classes.Length; index++)
        {
            var rtl = classes[index] is BidiCharacterClass.RightToLeft or BidiCharacterClass.ArabicLetter;
            levels[index] = baseDirection == BidiBaseDirection.LeftToRight
                ? (rtl ? 1 : 0)
                : (rtl ? 1 : MaxLevel);
        }

        return levels;
    }

    private static void ReverseRunsAtLeast(char[] characters, int[] levels, int level)
    {
        var start = 0;

        while (start < levels.Length)
        {
            while (start < levels.Length && levels[start] < level)
            {
                start++;
            }

            var end = start;
            while (end < levels.Length && levels[end] >= level)
            {
                end++;
            }

            if (end - start > 1)
            {
                Array.Reverse(characters, start, end - start);
            }

            start = end;
        }
    }
}
