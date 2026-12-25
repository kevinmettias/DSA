using System.Text;
using DSAExperimentation.Domain.Computing.Binary;
using DSAExperimentation.Domain.Computing.TextEncodings;
using DSAExperimentation.Transformations.Codes;
using Ascii = DSAExperimentation.Domain.Computing.TextEncodings.Ascii;

namespace DSAExperimentation.Tests.Transformations.Codes;

// The codec against .NET's encodings: every scalar value written by each, and texts read from random
// bytes, most of them ill-formed, where the two must put U+FFFD in the same places. The random bytes are
// drawn mostly from those with a part in multi-byte forms, so nearly right sequences are common.
public sealed partial class TextCodecTests
{
    private const int Seed = 1992;

    [Fact]
    public void Encode_EveryScalarValue_IsWhatDotNetWrites()
    {
        var text = string.Concat(Enumerable.Range(0, UnicodeScalars.Largest + 1).Where(UnicodeScalars.Has).Select(scalar => new Rune(scalar).ToString()));

        Assert.Equal(1_112_064, text.EnumerateRunes().Count());
        AssertWritesAndReads<Utf8>(text, new UTF8Encoding(false));
        AssertWritesAndReads<Utf16<LittleEndian>>(text, new UnicodeEncoding(bigEndian: false, byteOrderMark: false));
        AssertWritesAndReads<Utf16<BigEndian>>(text, new UnicodeEncoding(bigEndian: true, byteOrderMark: false));
        AssertWritesAndReads<Utf32<LittleEndian>>(text, new UTF32Encoding(bigEndian: false, byteOrderMark: false));
        AssertWritesAndReads<Utf32<BigEndian>>(text, new UTF32Encoding(bigEndian: true, byteOrderMark: false));
    }

    [Fact]
    public void Decode_RandomBytes_ReplacesWhatDotNetReplaces()
    {
        byte[] telling = [0x41, 0x7F, 0x80, 0x8F, 0x90, 0x9F, 0xA0, 0xBF, 0xC0, 0xC2, 0xDF, 0xE0, 0xE1, 0xED, 0xEF, 0xF0, 0xF1, 0xF4, 0xF5, 0xFF, 0xD8, 0xDB, 0xDC, 0x00, 0x10];
        var random = new Random(Seed);

        for (var trial = 0; trial < 20_000; trial++)
        {
            var bytes = random.GetItems(telling, random.Next(1, 9));

            Assert.Equal(new UTF8Encoding(false).GetString(bytes), TextCodec<Utf8>.Decode(bytes));
            Assert.Equal(new UnicodeEncoding(false, false).GetString(bytes), TextCodec<Utf16<LittleEndian>>.Decode(bytes));
            Assert.Equal(new UnicodeEncoding(true, false).GetString(bytes), TextCodec<Utf16<BigEndian>>.Decode(bytes));
        }
    }

    [Fact]
    public void Encode_ACodePagesCharacters_IsWhatDotNetWrites()
    {
        var latin1 = string.Concat(Enumerable.Range(0, 256).Select(value => (char)value));
        AssertWritesAndReads<SingleByte<Latin1>>(latin1, Encoding.Latin1);
        AssertWritesAndReads<SingleByte<Ascii>>(latin1[..128], Encoding.ASCII);

        // .NET fills the page's five undefined bytes with control characters, so they are left out.
        var windows = CodePagesEncodingProvider.Instance.GetEncoding(1252)!;
        byte[] defined = [.. Enumerable.Range(0, 256).Select(value => (byte)value).Where(value => Windows1252.ScalarOf(value) >= 0)];
        Assert.Equal(251, defined.Length);
        AssertWritesAndReads<SingleByte<Windows1252>>(windows.GetString(defined), windows);
    }

    [Fact]
    public void Encode_ACharacterThePageLacks_Throws()
    {
        Assert.Throws<ArgumentException>(() => TextCodec<SingleByte<Ascii>>.Encode("é"));
        Assert.Throws<ArgumentException>(() => TextCodec<SingleByte<Latin1>>.Encode("€"));
        Assert.Equal([0x80], TextCodec<SingleByte<Windows1252>>.Encode("€"));
        Assert.Equal("\uFFFD", TextCodec<SingleByte<Windows1252>>.Decode([0x81]));
    }

    [Fact]
    public void FirstError_IsTheFirstByteOfNoCharacter()
    {
        Assert.Equal(-1, TextCodec<Utf8>.FirstError("añ€😀"u8));
        Assert.Equal(1, TextCodec<Utf8>.FirstError([0x61, 0xC3]));
        Assert.Equal(3, TextCodec<Utf8>.FirstError([0x61, 0xC3, 0xB1, 0x80, 0x61]));
        Assert.Equal(0, TextCodec<SingleByte<Ascii>>.FirstError([0xE9]));
    }

    private static void AssertWritesAndReads<TEncoding>(string text, Encoding expected)
        where TEncoding : struct, ITextEncoding
    {
        var bytes = TextCodec<TEncoding>.Encode(text);

        Assert.True(expected.GetBytes(text).AsSpan().SequenceEqual(bytes));
        Assert.Equal(text, TextCodec<TEncoding>.Decode(bytes));
    }
}
