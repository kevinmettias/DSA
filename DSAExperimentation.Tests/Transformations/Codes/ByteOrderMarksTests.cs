using System.Text;
using DSAExperimentation.Domain.Computing.TextEncodings;
using DSAExperimentation.Transformations.Codes;

namespace DSAExperimentation.Tests.Transformations.Codes;

// Each mark is the preamble .NET writes for the encoding, told apart even where one begins another.
public sealed partial class ByteOrderMarksTests
{
    public static TheoryData<EncodingForm, byte[]> Preambles => new()
    {
        { EncodingForm.Utf8, new UTF8Encoding(true).GetPreamble() },
        { EncodingForm.Utf16LittleEndian, new UnicodeEncoding(false, true).GetPreamble() },
        { EncodingForm.Utf16BigEndian, new UnicodeEncoding(true, true).GetPreamble() },
        { EncodingForm.Utf32LittleEndian, new UTF32Encoding(false, true).GetPreamble() },
        { EncodingForm.Utf32BigEndian, new UTF32Encoding(true, true).GetPreamble() },
        { EncodingForm.Unmarked, [] },
    };

    [Theory]
    [MemberData(nameof(Preambles))]
    public void Read_APreambleAndAText_IsItsEncoding(EncodingForm form, byte[] preamble)
    {
        Assert.Equal(form, ByteOrderMarks.Read([.. preamble, 0x41, 0x00], out var length));
        Assert.Equal(preamble.Length, length);
    }
}
