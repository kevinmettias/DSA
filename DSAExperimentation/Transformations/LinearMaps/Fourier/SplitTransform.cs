using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Transformations.LinearMaps.Fourier;

// Cooley and Tukey (1965), as a transform made from two others. A line of p · m values is p lines of m: the values whose
// places leave the same rest by p. Each of those is transformed as this one is, and then the results at place k of all p
// lines, each turned by its power of the root, are one short transform of length p.
//
// The two parts are free of each other. TOuter is the short transform, and TInner transforms what is left when the line
// has been split as often as it goes. With TwoPointTransform for both this is the usual transform in halves, and with
// FourierByDefinition inside it takes every length: 12 is split into 2 · 2 · 3, and the three by definition.
/// <summary>Splits a line into shorter ones, transforms each, and joins their results by a short transform.</summary>
/// <typeparam name="TArithmetic">The operations on the values.</typeparam>
/// <typeparam name="TValue">The type of the values.</typeparam>
/// <typeparam name="TOuter">The short transform. Its length is the number of lines that a line is split into.</typeparam>
/// <typeparam name="TInner">Transforms a line that is not split any further.</typeparam>
public readonly struct SplitTransform<TArithmetic, TValue, TOuter, TInner> : IFourierTransform<TValue>
    where TArithmetic : struct, IArithmetic<TValue>
    where TOuter : struct, IFixedFourierTransform<TValue>
    where TInner : struct, IFourierTransform<TValue>
{
    /// <inheritdoc/>
    public static bool Takes(int length) => SplitsOf(length) >= 0;

    /// <inheritdoc/>
    public static void Transform(ReadOnlySpan<TValue> input, int inputStep, ReadOnlySpan<TValue> roots, int rootStep, Span<TValue> output)
    {
        var splits = SplitsOf(output.Length);

        if (splits < 0)
        {
            throw new ArgumentException($"A line of {output.Length} values cannot be split into lines that are taken.", nameof(output));
        }

        Split(input, inputStep, roots, rootStep, output, splits, new TValue[2 * TOuter.Length]);
    }

    // How often a line of this length is split: as often as a line comes out that TInner takes, and -1 where none does. Each
    // split has to leave a shorter line, or there would be no last one. An outer transform of length 1 gives the line back as
    // it was, so with one nothing is split.
    private static int SplitsOf(int length)
    {
        if (TOuter.Length <= 1)
        {
            return TInner.Takes(length) ? 0 : -1;
        }

        var most = -1;

        for (var (splits, rest) = (0, length); rest > 0; splits++, rest /= TOuter.Length)
        {
            most = TInner.Takes(rest) ? splits : most;

            if (rest % TOuter.Length != 0)
            {
                break;
            }
        }

        return most;
    }

    private static void Split(
        ReadOnlySpan<TValue> input, int inputStep, ReadOnlySpan<TValue> roots, int rootStep, Span<TValue> output, int splits, Span<TValue> workspace)
    {
        if (splits == 0)
        {
            TInner.Transform(input, inputStep, roots, rootStep, output);
            return;
        }

        var lines = TOuter.Length;
        var length = output.Length / lines;

        for (var line = 0; line < lines; line++)
        {
            Split(input[(line * inputStep)..], lines * inputStep, roots, lines * rootStep, output.Slice(line * length, length), splits - 1, workspace);
        }

        var turned = workspace[..lines];
        var joined = workspace[lines..];

        for (var place = 0; place < length; place++)
        {
            turned[0] = output[place];

            for (var line = 1; line < lines; line++)
            {
                turned[line] = TArithmetic.Multiply(output[(line * length) + place], roots[line * place * rootStep]);
            }

            TOuter.Transform(turned, 1, roots, length * rootStep, joined);

            for (var line = 0; line < lines; line++)
            {
                output[(line * length) + place] = joined[line];
            }
        }
    }
}
