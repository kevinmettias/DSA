namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

// Every product of the gates H, S and T is, up to its phase, exactly one product of the form (T or nothing) · (HT or SHT)… · C, where
// C is one of the 24 turns that H and S make (Matsumoto and Amano, 2008). So the products with at most n gates T can be listed one by
// one, without meeting any twice, and there are 24·(3·2ⁿ - 2) of them.
/// <summary>Words over the gates H, S and T, written in the order in which the gates act, with s and t for the inverses of S and T.</summary>
public static class CliffordTWords
{
    /// <summary>The turn that a word makes.</summary>
    /// <param name="word">The word.</param>
    /// <returns>The turn.</returns>
    /// <exception cref="ArgumentException">The word has another letter.</exception>
    public static QubitRotation Apply(string word)
    {
        ArgumentNullException.ThrowIfNull(word);
        return word.Aggregate(QubitRotation.Identity, (turn, gate) => Gate(gate) * turn);
    }

    /// <summary>The word that undoes another.</summary>
    /// <param name="word">The word.</param>
    /// <returns>The inverse gates in the opposite order.</returns>
    public static string Invert(string word)
    {
        ArgumentNullException.ThrowIfNull(word);
        return string.Concat(word.Reverse().Select(gate => gate == 'H' ? gate : char.IsUpper(gate) ? char.ToLowerInvariant(gate) : char.ToUpperInvariant(gate)));
    }

    /// <summary>Lists every turn that words with few gates T make, each once.</summary>
    /// <param name="most">The greatest number of gates T.</param>
    /// <returns>The turns with a word for each, those with fewer gates T first.</returns>
    public static IReadOnlyList<(string Word, QubitRotation Turn)> NormalForms(int most)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(most);
        var clifford = CliffordTurns();

        // The matrix on the right acts first, so a factor added on the right goes to the front of the word.
        string[] middles = [""];
        List<string> outer = [""];

        for (var count = 1; count <= most; count++)
        {
            outer.AddRange(middles.Select(middle => middle + "T"));
            middles = [.. middles.SelectMany(middle => new[] { "TH" + middle, "THS" + middle })];
            outer.AddRange(middles);
        }

        return [.. outer.Select(word => (Word: word, Turn: Apply(word))).SelectMany(last => clifford.Select(first => (first.Word + last.Word, last.Turn * first.Turn)))];
    }

    private static List<(string Word, QubitRotation Turn)> CliffordTurns()
    {
        const double SmallestAngle = Math.PI / 2;
        List<(string Word, QubitRotation Turn)> found = [("", QubitRotation.Identity)];

        // Two different ones are at least a quarter turn apart.
        for (var next = 0; next < found.Count; next++)
        {
            foreach (var word in new[] { found[next].Word + "H", found[next].Word + "S" })
            {
                var turn = Apply(word);

                if (found.TrueForAll(other => (other.Turn.Inverse * turn).Angle > SmallestAngle / 2))
                {
                    found.Add((word, turn));
                }
            }
        }

        return found;
    }

    private static QubitRotation Gate(char gate) => gate switch
    {
        'H' => QubitRotation.About(1, 0, 1, Math.PI),
        'S' => QubitRotation.About(0, 0, 1, Math.PI / 2),
        's' => QubitRotation.About(0, 0, 1, -Math.PI / 2),
        'T' => QubitRotation.About(0, 0, 1, Math.PI / 4),
        't' => QubitRotation.About(0, 0, 1, -Math.PI / 4),
        _ => throw new ArgumentException($"'{gate}' is no gate."),
    };
}
