using System.Globalization;

namespace DSAExperimentation.Algorithms.Sequences.Text;

/// <summary>The paragraph base direction for bidirectional text.</summary>
public enum BidiBaseDirection
{
    /// <summary>Left-to-right paragraph base.</summary>
    LeftToRight,

    /// <summary>Right-to-left paragraph base.</summary>
    RightToLeft,
}

/// <summary>The bidirectional class of a character, with every neutral class merged into one.</summary>
public enum BidiCharacterClass
{
    /// <summary>A left-to-right letter or other strongly LTR character (L).</summary>
    LeftToRight,

    /// <summary>A right-to-left letter such as Hebrew (R).</summary>
    RightToLeft,

    /// <summary>An Arabic letter (AL): right-to-left, and it turns the digits after it into Arabic numbers.</summary>
    ArabicLetter,

    /// <summary>A European decimal digit (EN).</summary>
    EuropeanNumber,

    /// <summary>An Arabic-Indic digit (AN).</summary>
    ArabicNumber,

    /// <summary>Whitespace, punctuation or other neutral character.</summary>
    Neutral,

    /// <summary>A plus or minus sign (ES), part of a number between two European digits.</summary>
    EuropeanSeparator,

    /// <summary>A currency, percent or degree sign (ET), part of a European number it touches.</summary>
    EuropeanTerminator,

    /// <summary>A comma, full stop, slash or colon (CS), part of a number between two digits of one kind.</summary>
    CommonSeparator,

    /// <summary>A combining mark (NSM), which takes the class of the character before it.</summary>
    NonspacingMark,
}

// The Unicode Bidirectional Algorithm (UAX #9) for one paragraph whose base direction is given. Without
// embedding, override and isolate controls the paragraph is a single run sequence with the base direction on
// both sides, so the weak rules W1 to W7, the neutral rules N1 and N2, the implicit levels I1 and I2 and the
// line rules L1 and L2 each run once over it. Not implemented: those controls, the bracket-pair rule N0, and the
// removal of invisible characters such as the soft hyphen (X9), which are neutral here like every character
// outside the basic plane.
/// <summary>Reorders a paragraph of bidirectional text from logical to display order.</summary>
public static class BidirectionalText
{
    private const int HighestLevel = 2;

    /// <summary>Classifies a character by its bidi role.</summary>
    /// <param name="character">The character.</param>
    /// <returns>Its bidi class.</returns>
    public static BidiCharacterClass Classify(char character) => character switch
    {
        '+' or '-' => BidiCharacterClass.EuropeanSeparator,
        ',' or '.' or '/' or ':' or '\u00A0' or '\u060C' => BidiCharacterClass.CommonSeparator,
        '#' or '%' or '\u00B0' or '\u00B1' or '\u0609' or '\u060A' or '\u066A' =>
            BidiCharacterClass.EuropeanTerminator,
        (>= '0' and <= '9') or '\u00B2' or '\u00B3' or '\u00B9' or (>= '\u06F0' and <= '\u06F9') =>
            BidiCharacterClass.EuropeanNumber,
        (>= '\u0600' and <= '\u0605') or (>= '\u0660' and <= '\u0669') or '\u066B' or '\u066C' or '\u06DD' =>
            BidiCharacterClass.ArabicNumber,
        '\u0606' or '\u0607' or '\u060E' or '\u060F' or '\u06DE' or '\u06E9' => BidiCharacterClass.Neutral,
        '\u060B' => BidiCharacterClass.ArabicLetter,
        _ => ClassifyByCategory(character),
    };

    /// <summary>Reorders a single paragraph for display, returning the visual-order characters.</summary>
    /// <param name="text">The logical-order paragraph.</param>
    /// <param name="baseDirection">The paragraph base direction.</param>
    /// <returns>The visual-order text as a string.</returns>
    public static string Reorder(string text, BidiBaseDirection baseDirection = BidiBaseDirection.LeftToRight)
    {
        ArgumentNullException.ThrowIfNull(text);
        var (baseClass, baseLevel) = baseDirection == BidiBaseDirection.RightToLeft
            ? (BidiCharacterClass.RightToLeft, 1)
            : (BidiCharacterClass.LeftToRight, 0);
        var classes = text.Select(Classify).ToArray();

        ResolveMarksAndArabic(classes, baseClass);
        ResolveNumberPunctuation(classes);
        ResolveNumbersAfterLatin(classes, baseClass);
        ResolveNeutrals(classes, baseClass);

        var levels = classes.Select(value => ImplicitLevel(value, baseLevel)).ToArray();
        ResetSeparatorsAndTrailingSpace(text, levels, baseLevel);

        var characters = text.ToCharArray();
        for (var level = HighestLevel; level >= 1; level--)
        {
            ReverseRunsAtLeast(characters, levels, level);
        }

        RestoreSurrogatePairs(characters);
        return new string(characters);
    }

    private static BidiCharacterClass ClassifyByCategory(char character)
    {
        switch (char.GetUnicodeCategory(character))
        {
            case UnicodeCategory.NonSpacingMark or UnicodeCategory.EnclosingMark:
                return BidiCharacterClass.NonspacingMark;
            case UnicodeCategory.CurrencySymbol:
                return BidiCharacterClass.EuropeanTerminator;
            case UnicodeCategory.Surrogate:
                return BidiCharacterClass.Neutral;
        }

        switch (character)
        {
            case >= '\u0590' and <= '\u05FF':
                return BidiCharacterClass.RightToLeft;
            case >= '\u0600' and <= '\u06FF':
                return BidiCharacterClass.ArabicLetter;
        }

        if (!char.IsLetterOrDigit(character)
            && char.GetUnicodeCategory(character) is not (UnicodeCategory.SpacingCombiningMark
                or UnicodeCategory.LetterNumber))
        {
            return BidiCharacterClass.Neutral;
        }

        return character switch
        {
            (>= '\u07C0' and <= '\u085F') or (>= '\uFB1D' and <= '\uFB4F') => BidiCharacterClass.RightToLeft,
            (>= '\u0700' and <= '\u07BF') or (>= '\u0860' and <= '\u08FF') or (>= '\uFB50' and <= '\uFDFF')
                or (>= '\uFE70' and <= '\uFEFF') => BidiCharacterClass.ArabicLetter,
            _ => BidiCharacterClass.LeftToRight,
        };
    }

    // W1: a mark takes the class before it. W2: a European digit whose last strong character is an Arabic
    // letter is an Arabic number. W3: Arabic letters are then plain right-to-left.
    private static void ResolveMarksAndArabic(BidiCharacterClass[] classes, BidiCharacterClass baseClass)
    {
        var previous = baseClass;
        var afterArabicLetter = false;

        for (var index = 0; index < classes.Length; index++)
        {
            if (classes[index] == BidiCharacterClass.NonspacingMark)
            {
                classes[index] = previous;
            }

            previous = classes[index];
            switch (previous)
            {
                case BidiCharacterClass.LeftToRight or BidiCharacterClass.RightToLeft:
                    afterArabicLetter = false;
                    break;
                case BidiCharacterClass.ArabicLetter:
                    afterArabicLetter = true;
                    classes[index] = BidiCharacterClass.RightToLeft;
                    break;
                case BidiCharacterClass.EuropeanNumber when afterArabicLetter:
                    classes[index] = BidiCharacterClass.ArabicNumber;
                    break;
            }
        }
    }

    // W4: one separator between two numbers of the same kind joins them (a sign only joins European ones).
    // W5: terminators touching a European number join it. W6: whatever is left over is neutral.
    private static void ResolveNumberPunctuation(BidiCharacterClass[] classes)
    {
        for (var index = 1; index < classes.Length - 1; index++)
        {
            var before = classes[index - 1];
            var joins = classes[index] switch
            {
                BidiCharacterClass.EuropeanSeparator => before == BidiCharacterClass.EuropeanNumber,
                BidiCharacterClass.CommonSeparator =>
                    before is BidiCharacterClass.EuropeanNumber or BidiCharacterClass.ArabicNumber,
                _ => false,
            };

            if (joins && classes[index + 1] == before)
            {
                classes[index] = before;
            }
        }

        ReplaceRuns(classes, BidiCharacterClass.EuropeanTerminator, (before, after) =>
            before == BidiCharacterClass.EuropeanNumber || after == BidiCharacterClass.EuropeanNumber
                ? BidiCharacterClass.EuropeanNumber
                : BidiCharacterClass.Neutral);

        for (var index = 0; index < classes.Length; index++)
        {
            if (classes[index] is BidiCharacterClass.EuropeanSeparator or BidiCharacterClass.CommonSeparator)
            {
                classes[index] = BidiCharacterClass.Neutral;
            }
        }
    }

    // W7: a European number whose last strong character is left-to-right reads as part of that text.
    private static void ResolveNumbersAfterLatin(BidiCharacterClass[] classes, BidiCharacterClass baseClass)
    {
        var strong = baseClass;

        for (var index = 0; index < classes.Length; index++)
        {
            if (classes[index] is BidiCharacterClass.LeftToRight or BidiCharacterClass.RightToLeft)
            {
                strong = classes[index];
            }
            else if (classes[index] == BidiCharacterClass.EuropeanNumber
                && strong == BidiCharacterClass.LeftToRight)
            {
                classes[index] = BidiCharacterClass.LeftToRight;
            }
        }
    }

    // N1: neutrals between two sides of one direction take it, and a number counts as right-to-left.
    // N2: any other neutral takes the base direction.
    private static void ResolveNeutrals(BidiCharacterClass[] classes, BidiCharacterClass baseClass)
    {
        ReplaceRuns(classes, BidiCharacterClass.Neutral, (before, after) =>
            Side(before) == Side(after) ? Side(before) : baseClass);

        BidiCharacterClass Side(BidiCharacterClass? neighbour) => neighbour switch
        {
            null => baseClass,
            BidiCharacterClass.LeftToRight => BidiCharacterClass.LeftToRight,
            _ => BidiCharacterClass.RightToLeft,
        };
    }

    // Replaces each maximal run of one class by a class chosen from its neighbours, null at a paragraph end.
    private static void ReplaceRuns(
        BidiCharacterClass[] classes,
        BidiCharacterClass target,
        Func<BidiCharacterClass?, BidiCharacterClass?, BidiCharacterClass> replacement)
    {
        for (var start = 0; start < classes.Length; start++)
        {
            if (classes[start] != target)
            {
                continue;
            }

            var end = start;
            while (end < classes.Length && classes[end] == target)
            {
                end++;
            }

            BidiCharacterClass? before = start == 0 ? null : classes[start - 1];
            BidiCharacterClass? after = end == classes.Length ? null : classes[end];
            Array.Fill(classes, replacement(before, after), start, end - start);
            start = end - 1;
        }
    }

    // I1 and I2: even levels are left-to-right, so a number inside right-to-left text sits one level deeper.
    private static int ImplicitLevel(BidiCharacterClass value, int baseLevel) => value switch
    {
        BidiCharacterClass.LeftToRight => 2 * baseLevel,
        BidiCharacterClass.RightToLeft => 1,
        _ => 2,
    };

    // L1: a separator, and the whitespace before it or at the end of the line, stays at the base level.
    private static void ResetSeparatorsAndTrailingSpace(string text, int[] levels, int baseLevel)
    {
        var trailing = true;

        for (var index = text.Length - 1; index >= 0; index--)
        {
            var separator = text[index] is '\t' or '\n' or '\v' or '\r' or (>= '\u001C' and <= '\u001F')
                or '\u0085' or '\u2029';
            var space = char.IsWhiteSpace(text[index]) && text[index] is not ('\u00A0' or '\u202F');
            trailing = separator || (trailing && space);

            if (trailing)
            {
                levels[index] = baseLevel;
            }
        }
    }

    // L2: from the highest level down, reverse every maximal run at that level or above.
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

            Array.Reverse(characters, start, end - start);
            start = end;
        }
    }

    // The reversal works on UTF-16 units, so it leaves each surrogate pair in a reversed run back to front.
    private static void RestoreSurrogatePairs(char[] characters)
    {
        for (var index = 0; index < characters.Length - 1; index++)
        {
            if (char.IsLowSurrogate(characters[index]) && char.IsHighSurrogate(characters[index + 1]))
            {
                (characters[index], characters[index + 1]) = (characters[index + 1], characters[index]);
                index++;
            }
            else if (char.IsSurrogatePair(characters[index], characters[index + 1]))
            {
                index++;
            }
        }
    }
}
