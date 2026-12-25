namespace DSAExperimentation.Values.Numbers.Integers.Words;

// As many words as a result needs, in an array of their own. An integer kept here has no largest value.
/// <summary>Words in an array of just the length they need.</summary>
public readonly struct ArrayWords : IWordSequence<ArrayWords>
{
    private readonly uint[]? _words;

    private ArrayWords(uint[] words) => _words = words;

    /// <inheritdoc/>
    public int Length => _words?.Length ?? 0;

    /// <inheritdoc/>
    public uint Get(int index) => _words![index];

    /// <inheritdoc/>
    public static ArrayWords Of(ReadOnlySpan<uint> words) => words.IsEmpty ? default : new(words.ToArray());
}
