namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

// Solovay and Kitaev's recursion, as Dawson and Nielsen wrote it down (2006). A word that misses the target leaves a small turn over.
// Any small turn is V·W·V⁻¹·W⁻¹ for two turns V and W whose angles are only as small as the root of its own. Words for V and W with an
// error e change that product by about e times their angles, which is far less than e, because the first-order errors cancel. So each
// level takes the error to its power 3/2 and makes the word five times as long: the length grows only as a power of the logarithm of
// the error, where searching among all words would take a time that grows as a power of the error itself.
/// <summary>Writes any unitary of one qubit as a word over the gates H, S and T, as exactly as wanted.</summary>
/// <param name="most">The greatest number of gates T in the words the recursion starts from. Their number doubles with each, and a level only gains when they lie close enough: 8 is enough.</param>
public sealed class SolovayKitaevCompiler(int most)
{
    private readonly (string Word, QubitRotation Turn)[] _start = [.. CliffordTWords.NormalForms(most)];

    /// <summary>Finds a word for a turn.</summary>
    /// <param name="target">The turn.</param>
    /// <param name="depth">The number of levels. With 0 levels the nearest starting word is taken.</param>
    /// <returns>The word and the angle by which it misses the target.</returns>
    public (string Word, double Angle) Compile(QubitRotation target, int depth)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(depth);
        var (word, turn) = Approximate(target, depth);
        return (word, (turn.Inverse * target).Angle);
    }

    private (string Word, QubitRotation Turn) Approximate(QubitRotation target, int depth)
    {
        if (depth == 0)
        {
            return _start.MaxBy(entry => Math.Abs(
                (entry.Turn.W * target.W) + (entry.Turn.X * target.X) + (entry.Turn.Y * target.Y) + (entry.Turn.Z * target.Z)));
        }

        var near = Approximate(target, depth - 1);
        var (first, second) = AsCommutator(target * near.Turn.Inverse);
        var (v, w) = (Approximate(first, depth - 1), Approximate(second, depth - 1));

        return (
            near.Word + CliffordTWords.Invert(w.Word) + CliffordTWords.Invert(v.Word) + w.Word + v.Word,
            v.Turn * w.Turn * v.Turn.Inverse * w.Turn.Inverse * near.Turn);
    }

    // Turns by φ about two axes at a right angle leave a turn by θ with sin(θ/2) = 2 sin²(φ/2) √(1 - sin⁴(φ/2)), so sin²(φ/2) = sin(θ/4).
    // It goes about some axis, and turning everything takes that axis to the one that is wanted.
    private static (QubitRotation First, QubitRotation Second) AsCommutator(QubitRotation turn)
    {
        var square = Math.Sin(turn.Angle / 4);
        var (cosine, sine) = (Math.Sqrt(1 - square), Math.Sqrt(square));
        var (v, w) = (new QubitRotation(cosine, sine, 0, 0), new QubitRotation(cosine, 0, sine, 0));
        var change = Between(v * w * v.Inverse * w.Inverse, turn);

        return (change * v * change.Inverse, change * w * change.Inverse);
    }

    // The turn that takes the axis of one to the axis of the other: twice the turn halfway would overshoot, so it goes to the middle.
    private static QubitRotation Between(QubitRotation from, QubitRotation to)
    {
        var (x, y, z) = Axis(from);
        var (toX, toY, toZ) = Axis(to);
        var turn = new QubitRotation(
            1 + (x * toX) + (y * toY) + (z * toZ), (y * toZ) - (z * toY), (z * toX) - (x * toZ), (x * toY) - (y * toX));
        var length = Math.Sqrt((turn.W * turn.W) + (turn.X * turn.X) + (turn.Y * turn.Y) + (turn.Z * turn.Z));

        // Opposite axes: half a turn about any axis at a right angle to them.
        return length > 1e-9
            ? new(turn.W / length, turn.X / length, turn.Y / length, turn.Z / length)
            : Math.Abs(x) < 0.5 ? QubitRotation.About(0, -z, y, Math.PI) : QubitRotation.About(z, 0, -x, Math.PI);
    }

    private static (double X, double Y, double Z) Axis(QubitRotation turn)
    {
        var length = Math.Sqrt((turn.X * turn.X) + (turn.Y * turn.Y) + (turn.Z * turn.Z)) * (turn.W < 0 ? -1 : 1);
        return length == 0 ? (0, 0, 1) : (turn.X / length, turn.Y / length, turn.Z / length);
    }
}
